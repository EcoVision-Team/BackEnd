namespace EcoVision.BLL.Exceptions;

// Thrown when the request clashes with existing data (e.g. email already registered). Maps to 409.
public class ConflictException : Exception
{
    public ConflictException(string message) : base(message) { }
}