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
                ValueValidator.AssertStringOnLenght(vakue, , );
            }
        }
    }
}