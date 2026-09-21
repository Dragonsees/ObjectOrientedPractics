using System;
using System.Collections.Generic;
using System.Text;

namespace ObjectOrientedPractics.Services
{
    public static class IdGenerator
    {
        private static int _idCounter = 0;
        private static int _customerIdCounter = 0;
        public static int GetNextCustomerId()
        {
            return ++_customerIdCounter;
        }
        public static int GetNexItemtId()
        {

            return ++_idCounter;
        }
    }
}
