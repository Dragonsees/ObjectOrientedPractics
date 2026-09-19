using System;
using System.Collections.Generic;
using System.Text;

namespace ObjectOrientedPractics.Services
{
    public static class IdGenerator
    {
        private static int _idCounter = 0;
        public static int GetNextId()
        {
            return ++_idCounter;
        }
    }
}
