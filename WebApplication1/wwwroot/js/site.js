function __setActivePage(pageHref) {

    let elem = `a[href="${pageHref}"]`;
    let foo = document.querySelector(elem);
    foo.classList.add('active')
}
