using DAL.Entities;
using DAL.Services.Interfaces;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Moq;
using WebApplication1.Controllers;
using WebApplication1.ViewModels;

namespace ZBay.Tests;

public class ProductControllerTests
{
    private readonly Mock<IProductService> _productService;
    private readonly Mock<IProductCategoryService> _categoryService;
    private readonly Mock<IWebHostEnvironment> _environment;

    private readonly ProductController _controller;

    public ProductControllerTests()
    {
        _productService = new Mock<IProductService>();
        _categoryService = new Mock<IProductCategoryService>();
        _environment = new Mock<IWebHostEnvironment>();

        _categoryService
            .Setup(x => x.GetAll())
            .Returns(new List<ProductCategory>().AsQueryable());

        _controller = new ProductController(
            _productService.Object,
            _categoryService.Object,
            _environment.Object
        );
    }

    [Fact]
    public void Add_InvalidModel_ReturnsViewWithoutSaving()
    {
        // Arrange
        var model = new ProductViewModel
        {
            ProductName = ""
        };

        _controller.ModelState.AddModelError(
            "ProductName",
            "Product name is required."
        );

        // Act
        var result = _controller.Add(model);

        // Assert
        Assert.IsType<ViewResult>(result);

        _productService.Verify(
            x => x.Add(It.IsAny<Product>()),
            Times.Never
        );
    }


    [Fact]
    public void Add_DuplicateProduct_ReturnsViewWithoutSaving()
    {
        // Arrange

        var existingProducts = new List<Product>
    {
        new Product
        {
            ID = 6,
            ProductName = "Gaming Mouse"
        }
    };

        _productService
            .Setup(x => x.GetAll())
            .Returns(existingProducts.AsQueryable());

        var model = new ProductViewModel
        {
            ProductName = "Gaming Mouse"
        };

        // Act

        var result = _controller.Add(model);

        // Assert

        Assert.IsType<ViewResult>(result);

        Assert.Contains(
            _controller.ModelState["ProductName"]!.Errors,
            error => error.ErrorMessage == "Product already exists!"
        );

        _productService.Verify(
            x => x.Add(It.IsAny<Product>()),
            Times.Never
        );
    }


    [Fact]
    public void Add_FeaturedProductLimitReached_ReturnsViewWithoutSaving()
    {
        // Arrange

        var existingProducts = Enumerable.Range(1, 6)
            .Select(i => new Product
            {
                ID = i,
                ProductName = $"Product {i}",
                IsFeatured = true
            })
            .ToList();

        _productService
            .Setup(x => x.GetAll())
            .Returns(existingProducts.AsQueryable());

        var model = new ProductViewModel
        {
            ProductName = "New Featured Product",
            IsFeatured = true
        };

        // Act

        var result = _controller.Add(model);

        // Assert

        Assert.IsType<ViewResult>(result);

        Assert.Contains(
            _controller.ModelState["IsFeatured"]!.Errors,
            error => error.ErrorMessage ==
                "Only 6 featured products are allowed."
        );

        _productService.Verify(
            x => x.Add(It.IsAny<Product>()),
            Times.Never
        );
    }


    [Fact]
    public void Add_InvalidImageExtension_ReturnsViewWithoutSaving()
    {
        // Arrange

        _productService
            .Setup(x => x.GetAll())
            .Returns(new List<Product>().AsQueryable());

        var image = new Mock<IFormFile>();

        image.Setup(x => x.FileName)
            .Returns("malware.exe");

        image.Setup(x => x.Length)
            .Returns(1024);

        var model = new ProductViewModel
        {
            ProductName = "Gaming Mouse",
            ImageFile = image.Object
        };

        // Act

        var result = _controller.Add(model);

        // Assert

        Assert.IsType<ViewResult>(result);

        Assert.Contains(
            _controller.ModelState["ImageFile"]!.Errors,
            error => error.ErrorMessage ==
                "Only JPG, JPEG, PNG and WEBP images are allowed."
        );

        _productService.Verify(
            x => x.Add(It.IsAny<Product>()),
            Times.Never
        );
    }


    [Fact]
    public void Add_ImageExceeds5MB_ReturnsViewWithoutSaving()
    {
        // Arrange

        _productService
            .Setup(x => x.GetAll())
            .Returns(new List<Product>().AsQueryable());

        var image = new Mock<IFormFile>();

        image.Setup(x => x.FileName)
            .Returns("large.png");

        image.Setup(x => x.Length)
            .Returns(5 * 1024 * 1024 + 1);

        var model = new ProductViewModel
        {
            ProductName = "Gaming Mouse",
            ImageFile = image.Object
        };

        // Act

        var result = _controller.Add(model);

        // Assert

        Assert.IsType<ViewResult>(result);

        Assert.Contains(
            _controller.ModelState["ImageFile"]!.Errors,
            error => error.ErrorMessage ==
                "Image size cannot exceed 5 MB."
        );

        _productService.Verify(
            x => x.Add(It.IsAny<Product>()),
            Times.Never
        );
    }


    [Fact]
    public void Add_ValidProduct_SavesAndRedirectsToIndex()
    {
        // Arrange

        _productService
            .Setup(x => x.GetAll())
            .Returns(new List<Product>().AsQueryable());

        // Initialize TempData for the controller
        _controller.TempData = new TempDataDictionary(
            new DefaultHttpContext(),
            Mock.Of<ITempDataProvider>()
        );

        var model = new ProductViewModel
        {
            ProductName = "Gaming Mouse",
            IsFeatured = false
        };

        // Act

        var result = _controller.Add(model);

        // Assert

        var redirect = Assert.IsType<RedirectToActionResult>(result);

        Assert.Equal("Index", redirect.ActionName);

        _productService.Verify(
            x => x.Add(It.IsAny<Product>()),
            Times.Once
        );
    }


}
