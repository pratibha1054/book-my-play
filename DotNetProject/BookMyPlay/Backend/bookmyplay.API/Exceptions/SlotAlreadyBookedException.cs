using System;

namespace bookmyplay.API.Exceptions
{
    public class SlotAlreadyBookedException : Exception
    {
        public SlotAlreadyBookedException(string message) : base(message)
        {
        }
    }
}
