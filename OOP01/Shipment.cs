using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace OOP01
{
//TrackingCode
//● Description
//● Weight
//● DeliveryFee
    internal class Shipment
    {
        private string trackingCode;
        private string description;
        private double weight;
        private double deliveryFee;



        //getters and setters
        public string TrackingCode
        {
            get { return trackingCode; }
            private set
            { 
                if(!string.IsNullOrEmpty(value))
                     trackingCode = value; }
        }
        public string Description
        {
            get { return description; }
            set {
                if (!string.IsNullOrWhiteSpace(value))
                    description = value; }
        }
        public double Weight
        {
            get { return weight; }
            set { 
                if (value > 0)
                 weight = value; }
        }
        public double DeliveryFee
        {
            get { return deliveryFee; }
            private set
            { 
                if (value >= 0)
                deliveryFee = value; }
        }
        
    }
}
