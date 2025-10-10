
namespace SoundBoard.Repository;

public class MusicCycleItemRepository : Repository<MusicCycleItem>, IMusicCycleItemRepository
{
    private readonly DataContext dataContext;

    public MusicCycleItemRepository(DataContext dataContext)
        : base(dataContext)
    {
        this.dataContext = dataContext;
    }
}
