using System;
using System.Collections.Generic;
using System.Text;

namespace OOP01
{
    internal struct Smart_Delivery_Management_System
    {
        private string city;
        
        private string street;
        private int houseNumber;


     public Smart_Delivery_Management_System(string city, string street, int houseNumber)
        { 
            this.city = city;
            this.street = street;
            this.houseNumber = houseNumber;
        }
       
        public string City
        { get { return city; }
          set { city = value; }
        }
        public string Street {
          get { return street; } 
          set { street = value; } }
        public int HouseNumber
        {
            get { return houseNumber; }
            set { houseNumber = value; }
        }
        public string GetFullAddress()
        {
            return $"City: {city}, Street: {street}, House Number: {houseNumber}";
        }
    }
        
}
