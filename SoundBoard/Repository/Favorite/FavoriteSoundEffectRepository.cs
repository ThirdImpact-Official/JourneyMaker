
using SoundBoard.Models.Favorite;

namespace SoundBoard.Repository.Favorite;

public class FavoriteSoundEffectRepository
    : Repository<FavoriteSoundEffect>,
        IFavoriteSoundEffectRepository
{
    private readonly DataContext dataContext;

    public FavoriteSoundEffectRepository(DataContext dataContext)
        : base(dataContext) => this.dataContext = dataContext;
}
