using SoundBoard.Dto;


namespace SoundBoard.BussinessObject.Dto.SessionGame
{
    public class GetSessionSummuryDto : TGetDto

    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public int UserId { get; set; }
        public int CyclesCount { get; set; }
    }
}
