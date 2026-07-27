namespace MOR.Application.Models.Identity;

public record AuthResult
{
    public bool IsSuccess { get; private set; }
    
    public string? Token { get; private set; }
    
    public IEnumerable<string> Errors { get; private set; } = [];
    
    public static AuthResult Success(string token)
    {
        return new AuthResult
        {
            IsSuccess = true,
            Token = token
        };
    }

    public static AuthResult Failed(params IEnumerable<string> errors)
    {
        return new AuthResult
        {
            IsSuccess = false,
            Errors = errors
        };
    }
}