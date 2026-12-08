using System;

namespace Service.Helpers
{
    public class NotFoundException : Exception
    {
        public NotFoundException(string message) : base(message)
        {
        }
    }

    public class ValidationException : Exception
    {
        public ValidationException(string message) : base(message)
        {
        }
    }

    public class DeleteNotAllowedException : Exception
    {
        public DeleteNotAllowedException(string message) : base(message)
        {
        }
    }
}