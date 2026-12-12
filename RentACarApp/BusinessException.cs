using System;

namespace RentACarApp
{
    public class BusinessException : Exception
    {
        public BusinessException(string message) : base(message) { }
    }
}
