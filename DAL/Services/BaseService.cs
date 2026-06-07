using System;
using System.Collections.Generic;
using System.Text;

namespace DAL.Services;

public abstract class BaseService
{
    protected readonly AppDbContext _context;

    public BaseService(AppDbContext context)
    {
        _context = context;
    }
}
