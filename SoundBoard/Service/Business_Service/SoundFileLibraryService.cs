using SoundBoard.BussinessObject.Dto.SoundEffectLibrary;

namespace SoundBoard.Service.Business_Service;

public class SoundFileLibraryService : 
    BusinessService<Models.SoundEffectLibrary, 
        GetSoundEffectLibraryDto, 
        AddSoundEffectLibraryDto, 
        UpdateSoundEffectLibraryDto>, ISoundFileLibraryService
{
    private readonly IMapper _mapper;
    private readonly IUnitOfWork _unitOfWork;
    /// <summary>
    /// constructor 
    /// </summary>
    /// <param name="unitOfWork"></param>
    /// <param name="mapper"></param>
    public SoundFileLibraryService (IUnitOfWork unitOfWork, IMapper mapper) 
        : base(unitOfWork, mapper)
    {
        this._unitOfWork = unitOfWork;
        this._mapper = mapper;
    }
    /// <summary>
    /// Retrieve repository
    /// </summary>
    /// <returns></returns>
    protected override IRepository<SoundEffectLibrary> GetRepository()
    {
        return this._unitOfWork.GetRepository<SoundEffectLibrary>();
    }
}
