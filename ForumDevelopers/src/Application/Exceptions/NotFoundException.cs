using System.Text.Json;
using Shared;

namespace Application.Exceptions;

public class NotFoundException : Exception
{
    public NotFoundException(Error[] errors)
        : base(JsonSerializer.Serialize(errors))
    {
    }
}