using pfr.poc.Common.DTOs;

namespace pfr.poc.webapi.Models.Validations
{
    public static class ValidatorViewHandler<T> where T : class 
    {
        public static bool IsValid(T item) {
            return true;

        }
    }
}
