using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerceBL.ViewModels
{
    public class PaginatedList<T> : List<T>
    {
        public int pageIndex { get; private set; }
        public int totalPages { get; private set; }
        public PaginatedList(List<T> Items, int count, int PageIndex, int pageSize)
        {
            pageIndex = PageIndex;
            totalPages = (int)Math.Ceiling(count / (double)pageSize);
            AddRange(Items);
        }

        public bool HasPreviousPage => pageIndex > 1;
        public bool HasNextPage => pageIndex < totalPages;

        public static async Task<PaginatedList<T>> CreateAsync(IQueryable<T> source, int pageIndex, int pageSize)
        {
            var count = await source.CountAsync();
            var items = await source.Skip((pageIndex - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return new PaginatedList<T>(items, count, pageIndex, pageSize);
        }
    }
}
