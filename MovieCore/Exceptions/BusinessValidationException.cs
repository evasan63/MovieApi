namespace MovieCore.Exceptions
{
    public class BusinessValidationException
        : BusinessRuleException
    {
        public BusinessValidationException(
            string errorCode,
            string message)
            : base(errorCode, message)
        {
        }
    }
}
