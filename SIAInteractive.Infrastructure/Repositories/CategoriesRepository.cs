using Microsoft.EntityFrameworkCore;
using SIAInteractive.Application.Products.Repositories;
using SIAInteractive.Domain.Entities;
using SIAInteractive.Infrastructure.Persistence;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SIAInteractive.Infrastructure.Repositories
{
    public class CategoryRepository : ICategoryRepository
    {
        private readonly ApplicationDbContext _context;

        public CategoryRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Category>> GetAllAsync(CancellationToken cancellationToken)
        {
            return await _context.Categories
                .AsNoTracking()
                .ToListAsync(cancellationToken);
        }

        public async Task<List<Category>> GetByIdsAsync(int[] ids, CancellationToken cancellationToken)
        {
            if (ids == null || ids.Length == 0)
                return [];

            return await _context.Categories
                .AsNoTracking()
                .Where(c => ids.Contains(c.CategoryID))
                .ToListAsync(cancellationToken);
        }
    }
}
