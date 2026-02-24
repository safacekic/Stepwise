namespace Stepwise.Service.Exceptions;

public class BusinessException : Exception
{
    public BusinessException(string message) : base(message) { }
}