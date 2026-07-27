using System.Text.Json;

namespace MOR.Web.Models.Errors;

public record ErrorResponse
{
    public int StatusCode { get; set; }
    public string? Message { get; set; }

    public override string ToString()
    {
        return JsonSerializer.Serialize(this);
    }
}