using Microsoft.EntityFrameworkCore;
using SoundBoard.BussinessObject.DataType;

namespace SoundBoard.Data.Extension
{
    public static class PaginationExtension
    {

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="query"></param>
        /// <param name="page"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public static async Task<PaginationResponse<T>> ToPaginatedToListAsync<T>(
            IQueryable<T> query,
            int page, 
            int pageSize) where T : class
        {
            Math.Max(1, page);
            Math.Max(1, pageSize);

            int total = await query.CountAsync();

            List<T> items = await query.Skip((page-1)*pageSize)
                                   .Take(pageSize)
                                   .ToListAsync();
            return new PaginationResponse<T>
            {
                Total = total,
                Page = page,
                PageSize = pageSize,
                Data = items,
                Success = true,
                Item=items.Count,
                Errortype=ErrorType.Good
            };
        }
        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="query"></param>
        /// <param name="page"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public static PaginationResponse<T> ToPaginatedToList<T>(
            IQueryable<T> query, int page, int pageSize) where T : class
        {
            Math.Max(1, page);
            Math.Max(1, pageSize);

            int total = query.Count();

            List<T> items = query.Skip((page - 1) * pageSize)
                                   .Take(pageSize)
                                   .ToList();
            return new PaginationResponse<T>
            {
                Total = total,
                Page = page,
                PageSize = pageSize,
                Data = items,
                Success = true,
                Item = items.Count,
                Errortype = ErrorType.Good
            };
        }
        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="TSource"></typeparam>
        /// <typeparam name="TDestination"></typeparam>
        /// <param name="query"></param>
        /// <param name="page"></param>
        /// <param name="pageSize"></param>
        /// <param name="selector"></param>
        /// <returns></returns>
        public static async Task<PaginationResponse<TDestination>> ToPaginatedListAsync<TSource, TDestination>(
            this IQueryable<TSource> query,
            int page,
            int pageSize,
            Func<TSource, TDestination> selector)
            where TSource : class
            where TDestination : class
        {
            Math.Max(1, page);
            Math.Max(1, pageSize);

            int total = await query.CountAsync();
     
            List<TSource> sourceItem = await query
                                    .Skip((page - 1) * pageSize)
                                   .Take(pageSize)
                                   .ToListAsync();

            List <TDestination> items= sourceItem.Select(selector).ToList();
            return new PaginationResponse<TDestination>
            {
                Total = total,
                Page = page,
                PageSize = pageSize,
                Data = items,
                Success = true,
                Item = items.Count,
                Errortype = ErrorType.Good
            };
        }
        /// <summary>
        /// Calcule le nombre total de pages
        /// </summary>
        public static int GetTotalPages(int totalItems, int pageSize)
        {
            return (int)Math.Ceiling(totalItems / (double)pageSize);
        }

        /// <summary>
        /// Vérifie si une page existe
        /// </summary>
        public static bool HasPage(int totalItems, int pageSize, int page)
        {
            var totalPages = GetTotalPages(totalItems, pageSize);
            return page >= 1 && page <= totalPages;
        }
    }
}
