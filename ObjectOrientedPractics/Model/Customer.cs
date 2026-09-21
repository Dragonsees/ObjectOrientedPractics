using ObjectOrientedPractics.Services;
using System;
using System.Collections.Generic;
using System.Text;

namespace ObjectOrientedPractics.Model
{
    public class Customer
    {
        private readonly int _id;
        private string _fullname;
        private string _address;
        public int Id { get { return _id; } }
        public string FullName
        {
            get { return _fullname; }
            set
            {
                ValueValidator.AssertStringOnLenght(value, 200, nameof(FullName));
                _fullname = value;
            }
        }
        public string Address
        {
            get { return _address; }
            set
            {
                ValueValidator.AssertStringOnLenght(value, 500, nameof(Address));
                _address = value;
            }
        }

        public Customer(string fullname, string address)
        {
            _id = IdGenerator.GetNextCustomerId();
            FullName = fullname;
            Address = address;
        }
    }
}