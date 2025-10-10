
namespace SoundBoard.Repository.Cycle;

public class MusicCycleRepository : Repository<MusicCycles>, IMusicCycleRepository
{
    private readonly DataContext _datacontext;

    public MusicCycleRepository(DataContext datacontext)
        : base(datacontext)
    {
        _datacontext = datacontext;
    }
}
