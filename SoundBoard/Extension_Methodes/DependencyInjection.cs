using System.Runtime.CompilerServices;
using Microsoft.EntityFrameworkCore;
using SoundBoard.Repository;
using SoundBoard.Repository.Cycle;
using SoundBoard.Repository.Favorite;
using SoundBoard.Repository.Interface;
using SoundBoard.Repository;
using SoundBoard.Repository.Tag;
using SoundBoard.Service.Business_Service;
using SoundBoard.Repository.Session;

namespace SoundBoard.Extension_Methodes
{
    public static class DependencyInjection
    {
        #region DATABASE
        public static IServiceCollection AddDatabase(
            this IServiceCollection services,
            IConfiguration configuration
        )
        {
            services.AddDbContext<DataContext>(options =>
                options.UseSqlServer(configuration.GetConnectionString("default"))
            );

            return services;
        }
        #endregion
        #region     REPOSITORY
        public static IServiceCollection AddRepository(this IServiceCollection services)
        {
            services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
            //cycle
            services.AddScoped<IMusicCycleRepository, MusicCycleRepository>();
            services.AddScoped<IMusicCycleItemRepository, MusicCycleItemRepository>();
            services.AddScoped<IMusicCycleTransitionRepository, MusicCycleTransitionRepository>();
            //Music
            services.AddScoped<IMusicRepository, MusicRepository>();
            services.AddScoped<IMusicLibraryRepository, MusicLibraryRepository>();
            //Playlist
            services.AddScoped<IPlaylistRepository, PlaylistRepository>();
            services.AddScoped<IPlaylistItemRepository, PlaylistItemRepository>();
            //soundeffect
            services.AddScoped<ISoundEffectRepository, SoundEffectRepository>();
            services.AddScoped<ISoundEffectLibraryRepository, SoundEffectLibraryRepository>();
            //tag
            services.AddScoped<ITagRepository, TagRepository>();
            services.AddScoped<ISoundTagRepository, SoundTagRepository>();
            services.AddScoped<IMusicTagRepository, MusicTagRepository>();
            //favorite
            services.AddScoped<IFavoriteMusicRepository, FavoriteMusicRepository>();
            services.AddScoped<IFavoriteSoundEffectRepository, FavoriteSoundEffectRepository>();
            //sessionGame
            services.AddScoped<ISessionRepository,SessionRepository>();
            //UnitOfWork
            services.AddScoped<IUnitOfWork, UnitOfWork>();
            
            return services;
        }
        #endregion
        #region SERVICE
        /// <summary>
        /// add services to the dependency injection
        /// </summary>
        /// <param name="services"></param>
        /// <returns></returns>
        public static IServiceCollection AddServices(this IServiceCollection services)
        {
            services.AddScoped<ISoundFileService, SoundFileService>();
            services.AddScoped<ISoundFileLibraryService, SoundFileLibraryService>();
            services.AddScoped<IPlaylistService, PlaylistService>();
            services.AddScoped<IMusicCycleService, MusicCycleService>();
            services.AddScoped<IMusicService, MusicService>();
            services.AddScoped<IUserTagService, UserTagService>();
            services.AddScoped<IMusicTagService, MusicTagService>();
            services.AddScoped<CryptoGraphy>();
            
            return services;
        }

        #endregion
    }
}
