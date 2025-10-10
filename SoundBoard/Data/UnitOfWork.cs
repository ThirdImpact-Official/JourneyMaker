using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Threading.Tasks;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using SoundBoard.Repository.Cycle;
using SoundBoard.Repository.Favorite;
using SoundBoard.Repository.Session;
using SoundBoard.Repository.Tag;

namespace SoundBoard.Data
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly DataContext _dataContext;
        private IDbContextTransaction? transaction;

        #region FAVORITE
        private readonly IFavoriteMusicRepository? favoriteMusicRepository;
        private readonly IFavoriteSoundEffectRepository? favoriteSoundEffectRepository;
        #endregion

        #region MUSIC
        private readonly IMusicLibraryRepository? musicLibraryRepository;
        private readonly IMusicRepository? musicRepository;
        #endregion

        #region SOUNDEFFECT
        private readonly ISoundEffectLibraryRepository? soundEffectLibraryRepository;
        private readonly ISoundEffectRepository? soundEffectRepository;
        #endregion

        #region TAG

        private readonly ITagRepository? tagRepository;
        private readonly IMusicTagRepository? musicTagRepository;
        private readonly ISoundTagRepository? soundTagRepository;
        #endregion

        #region CYCLE
        private readonly IMusicCycleRepository? musicCycleRepository;
        private readonly IMusicCycleTransitionRepository? musicCycleTransitionRepository;
        private readonly IMusicCycleItemRepository? musicCycleItemRepository;
        #endregion

        #region PLAYLIST
        private readonly IPlaylistItemRepository? playlistItemRepository;
        private readonly IPlaylistRepository? playlistRepository;
        #endregion

        #region SESSIONGAME
        private readonly ISessionRepository? sessionRepository;
        #endregion
        
        #region USERSETTING
        private readonly IUserSettingsRepository? userSettingsRepository;
        #endregion
        public UnitOfWork(DataContext dataContext)
        {
            _dataContext = dataContext;
        }
        /// <summary>
        /// Allow to perform action Favorite music 
        /// </summary>
        public IFavoriteMusicRepository FavoriteMusicRepository =>
            favoriteMusicRepository ?? new FavoriteMusicRepository(_dataContext);
        /// <summary>
        /// Allow to perform action Favorite Sound
        /// </summary>
        public IFavoriteSoundEffectRepository FavoriteSoundEffectRepository =>
            favoriteSoundEffectRepository ?? new FavoriteSoundEffectRepository(_dataContext);
        /// <summary>
        /// Allow to perform action Musiclibrary 
        /// </summary>
        public IMusicLibraryRepository MusicLibraryRepository =>
            musicLibraryRepository ?? new MusicLibraryRepository(_dataContext);
        /// <summary>
        /// Music Repository
        /// </summary>
        public IMusicRepository MusicRepository =>
            musicRepository ?? new MusicRepository(_dataContext);
        /// <summary>
        /// Allow to perform action Soud Effect Library 
        /// </summary>
        public ISoundEffectLibraryRepository SoundEffectLibraryRepository =>
            soundEffectLibraryRepository ?? new SoundEffectLibraryRepository(_dataContext);
        /// <summary>
        /// Allow to perform action Sound effect Repository
        /// </summary>
        public ISoundEffectRepository SoundEffectRepository =>
            soundEffectRepository ?? new SoundEffectRepository(_dataContext);
        /// <summary>
        /// Allow to perform action userTag Repository 
        /// </summary>
        public ITagRepository TagRepository => tagRepository ?? new TagRepository(_dataContext);
       
        /// <summary>
        /// Allow to perform action Music Cycles 
        /// </summary>
        public IMusicCycleRepository MusicCycleRepository =>
            musicCycleRepository ?? new MusicCycleRepository(_dataContext);
       
        /// <summary>
        /// Allow to perform action Music Cycle repository 
        /// </summary>
        public IMusicCycleTransitionRepository MusicCycleTransitionRepository =>
            musicCycleTransitionRepository ?? new MusicCycleTransitionRepository(_dataContext);
        
        /// <summary>
        /// Allow to perform action Music Cycle repository
        /// </summary>
        public IMusicCycleItemRepository MusicCycleItemRepository =>
            musicCycleItemRepository ?? new MusicCycleItemRepository(_dataContext);
        
        /// <summary>
        /// Allow to perform action playlist repository
        /// </summary>
        public IPlaylistRepository PlaylistRepository => 
            playlistRepository ?? new PlaylistRepository(_dataContext);
        
        /// <summary>
        /// Allow to perform action playlist item repository
        /// </summary>
        public IPlaylistItemRepository PlaylistItemRepository => 
            playlistItemRepository ?? new PlaylistItemRepository(_dataContext);
        
        /// <summary>
        /// Allow to perform action SessionGame
        /// </summary>
        public ISessionRepository SessionRepository =>
            SessionRepository ?? new SessionRepository(_dataContext);

        /// <summary>
        /// Allow to perform action usersettings
        /// </summary>
        public IUserSettingsRepository UserSettingsRepository => 
            userSettingsRepository ?? new UserSettingsRepository(_dataContext);
        /// <summary>
        /// Allow to Begin a transaction
        /// </summary>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public void BegintransactionAsync()
        {
            try
            {
                transaction = _dataContext.Database.BeginTransaction();
            }
            catch (System.Exception)
            {
                throw new InvalidOperationException("Unable to begin a new transaction");
            }
        }

        /// <summary>
        ///  Allow to Commit a transaction
        /// </summary>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public async Task Commit()
        {
            try
            {
                await _dataContext.Database.CommitTransactionAsync();
            }
            catch (System.Exception)
            {
                throw new InvalidOperationException("Unable to commit transaction");
            }
        }

        /// <summary>
        /// Allow to dispose of the unit of work
        /// </summary>
        /// <exception cref="NotImplementedException"></exception>
        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        private bool _disposed = false;
        /// <summary>
        /// 
        /// </summary>
        /// <param name="disposing"></param>
        public virtual void Dispose(bool disposing)
        {
            if (!_disposed)
            {
                if (disposing)
                {
                    _dataContext.Dispose();
                }
                _disposed = true;
            }
        }

        /// <summary>
        /// Execute operations within a transaction using execution strategy with return value
        /// </summary>
        /// <typeparam name="T">Return type</typeparam>
        /// <param name="operation">The operation to execute within a transaction</param>
        /// <returns>The result of the operation</returns>
        public async Task<T> ExecuteInTransactionAsync<T>(Func<Task<T>> operation)
            where T : BaseEntity
        {
            IExecutionStrategy strategy = _dataContext.Database.CreateExecutionStrategy();

            return await strategy.ExecuteAsync<T>(async () =>
            {
                using IDbContextTransaction transaction =
                    await _dataContext.Database.BeginTransactionAsync();
                try
                {
                    T result = await operation();
                    await _dataContext.SaveChangesAsync();
                    await transaction.CommitAsync();
                    return result;
                }
                catch
                {
                    await transaction.RollbackAsync();
                    throw;
                }
            });
        }

        /// <summary>
        /// Execute operations within a transaction using execution strategy
        /// </summary>
        /// <param name="operation">The operation to execute within a transaction</param>
        /// <returns></returns>
        public async Task ExecuteInTransactionAsync(Func<Task> operation)
        {
            IExecutionStrategy strategy = _dataContext.Database.CreateExecutionStrategy();
            await strategy.ExecuteAsync(async () =>
            {
                await using IDbContextTransaction transaction =
                    await _dataContext.Database.BeginTransactionAsync();
                try
                {
                    await operation();
                    await _dataContext.SaveChangesAsync();
                    await transaction.CommitAsync();
                }
                catch
                {
                    await transaction.RollbackAsync();
                    throw;
                }
            });
        }

        /// <summary>
        /// Rollback From a transaction
        /// </summary>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public async Task RollbackAsync()
        {
            try
            {
                await _dataContext.Database.RollbackTransactionAsync();
            }
            catch (System.Exception)
            {
                throw new InvalidOperationException("Unable to rollback transaction");
            }
        }

        /// <summary>
        /// Get Repository by Entity
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <returns></returns>
        public IRepository<T> GetRepository<T>()
            where T : BaseEntity
        {
            return new Repository<T>(_dataContext);
        }
    }
}
