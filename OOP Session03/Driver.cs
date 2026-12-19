using System;
using System.Collections.Generic;
using System.Text;

namespace OOP_Session03
{
    public class Driver
    {
        private int _driverId;
        public int DriverId
        {
            get { return _driverId; }
            set
            {
                if (value > 0)
                {
                    _driverId = value;
                }
            }
        }

        private string _fullName;
        public string FullName
        {
            get { return _fullName; }
            set {
                _fullName = string.IsNullOrWhiteSpace(value) ? throw new ArgumentException("Name cannot be empty") : value;
            }
        }

        private int _phoneNumber;
        public int PhoneNumber
        {
            get { return _phoneNumber; }
             set
            {
                _phoneNumber = value > 0 ? value : throw new ArgumentException("Phone number must be greater than 0");
            }
        }


    }
}
