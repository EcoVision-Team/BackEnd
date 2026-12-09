namespace EcoVision.BLL.Exceptions;

// Same generic message for "unknown email" and "wrong password" so we don't leak which emails exist.
public class InvalidCredentialsException : Exception
{
    public InvalidCredentialsException() : base("Invalid email or password.") { }
}