namespace EcoVision.BLL.Exceptions;

public class InvalidResetTokenException : Exception
{
    public InvalidResetTokenException() : base("Reset link is invalid or has expired.") { }
}