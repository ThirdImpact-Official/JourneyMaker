using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.EntityFrameworkCore;
using SoundBoard.BussinessObject.DataType;
using System;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace SoundBoard.Data.Extensions
{
    public static class PaginationExtensions
    {
        /// <summary>
        /// Pagine une requête IQueryable de manière asynchrone
        /// </summary>
        /// <typeparam name="T">Type d'entité</typeparam>
        /// <param name="query">La requête IQueryable</param>
        /// <param name="page">Numéro de page (commence à 1)</param>
        /// <param name="pageSize">Nombre d'éléments par page</param>
        /// <returns>PaginationResponse contenant les données paginées</returns>
        public static async Task<PaginationResponse<T>> ToPaginatedListAsync<T>(
            this IQueryable<T> query,
            int page,
            int pageSize) where T : class
        {
            // Validation des paramètres
            page = Math.Max(1, page);
            pageSize = Math.Max(1, pageSize);

            // Comptage total
            var totalItems = await query.CountAsync();

            // Calcul du nombre total de pages
            var totalPages = (int)Math.Ceiling((double)totalItems / pageSize);

            // Récupération des items
            var items = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return new PaginationResponse<T>
            {
                Page = page,
                PageSize = pageSize,
                Total = totalPages,
                Item = items.Count,
                Data = items,
                Success = true,
                Message = "Éléments récupérés avec succès"
            };
        }

        /// <summary>
        /// Pagine une requête IQueryable de manière synchrone
        /// </summary>
        /// <typeparam name="T">Type d'entité</typeparam>
        /// <param name="query">La requête IQueryable</param>
        /// <param name="page">Numéro de page (commence à 1)</param>
        /// <param name="pageSize">Nombre d'éléments par page</param>
        /// <returns>PaginationResponse contenant les données paginées</returns>
        public static PaginationResponse<T> ToPaginatedList<T>(
            this IQueryable<T> query,
            int page,
            int pageSize) where T : class
        {
            // Validation des paramètres
            page = Math.Max(1, page);
            pageSize = Math.Max(1, pageSize);

            // Comptage total
            var totalItems = query.Count();

            // Calcul du nombre total de pages
            var totalPages = (int)Math.Ceiling((double)totalItems / pageSize);

            // Récupération des items
            var items = query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            return new PaginationResponse<T>
            {
                Page = page,
                PageSize = pageSize,
                Total = totalPages,
                Item = items.Count,
                Data = items,
                Success = true,
                Message = "Éléments récupérés avec succès"
            };
        }

        /// <summary>
        /// Pagine et projette les résultats vers un DTO avec AutoMapper
        /// </summary>
        /// <typeparam name="TSource">Type source (entité)</typeparam>
        /// <typeparam name="TDestination">Type destination (DTO)</typeparam>
        /// <param name="query">La requête IQueryable</param>
        /// <param name="page">Numéro de page</param>
        /// <param name="pageSize">Nombre d'éléments par page</param>
        /// <param name="mapper">Instance AutoMapper</param>
        /// <returns>PaginationResponse avec les DTOs</returns>
        public static async Task<PaginationResponse<TDestination>> ToPaginatedListAsync<TSource, TDestination>(
            this IQueryable<TSource> query,
            int page,
            int pageSize,
            IMapper mapper)
            where TSource : class
            where TDestination : class
        {
            // Validation des paramètres
            page = Math.Max(1, page);
            pageSize = Math.Max(1, pageSize);

            // Comptage total
            var totalItems = await query.CountAsync();

            // Calcul du nombre total de pages
            var totalPages = (int)Math.Ceiling((double)totalItems / pageSize);

            // Récupération et projection des items
            var items = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ProjectTo<TDestination>(mapper.ConfigurationProvider)
                .ToListAsync();

            return new PaginationResponse<TDestination>
            {
                Page = page,
                PageSize = pageSize,
                Total = totalPages,
                Item = items.Count,
                Data = items,
                Success = true,
                Message = "Éléments récupérés avec succès"
            };
        }

        /// <summary>
        /// Pagine avec un prédicat et projette vers un DTO
        /// </summary>
        /// <typeparam name="TSource">Type source (entité)</typeparam>
        /// <typeparam name="TDestination">Type destination (DTO)</typeparam>
        /// <param name="query">La requête IQueryable</param>
        /// <param name="page">Numéro de page</param>
        /// <param name="pageSize">Nombre d'éléments par page</param>
        /// <param name="predicate">Condition de filtrage (optionnelle)</param>
        /// <param name="mapper">Instance AutoMapper</param>
        /// <returns>PaginationResponse avec les DTOs filtrés</returns>
        public static async Task<PaginationResponse<TDestination>> ToPaginatedListAsync<TSource, TDestination>(
            this IQueryable<TSource> query,
            int page,
            int pageSize,
            Expression<Func<TSource, bool>>? predicate,
            IMapper mapper)
            where TSource : class
            where TDestination : class
        {
            // Application du prédicat si fourni
            if (predicate != null)
            {
                query = query.Where(predicate);
            }

            return await query.ToPaginatedListAsync<TSource, TDestination>(page, pageSize, mapper);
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