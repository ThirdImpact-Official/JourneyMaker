using SoundBoard.BussinessObject.DataType;
using SoundBoard.Dto;


namespace SoundBoard.Models.Datatype;

public class AuthResponse: TGetDto
{
    // token 
    public string Token { get; set; } = string.Empty;
    //refresh token
    public string Refresh { get; set; }= string.Empty;
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
    public ErrorType Errortype { get; set; }
}