using Microsoft.Extensions.Logging;

namespace DAL.Exceptions
{
    public class DataAccessException : Exception
    {
        public DataAccessException(Exception ex, string message, ILogger logger)
        {
            logger.LogError($"main Exception {ex.Message} developer custom Exception : {message}");
        }
    }
}
