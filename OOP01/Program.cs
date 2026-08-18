using System.Diagnostics;

namespace OOP01
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Q1 What happens when a DeliveryAddress variable is copied into another variable and the copy is modified?
            //when we copy DeliveryAddress to another variable, the old variable will not change (struct is a value type)
            #endregion

            #region Q1B
            //when we copy customer to another variable, the old variable will  modify (cass is a refrence type)


            #endregion


            #region Q2a
            //all access modifiers are public it vaulate encapsulation 
            //unable to add validation to the properties
            #endregion


            #region Q2b
            //adding private fields and public properties will allow us to add validation to the properties and encapsulate the data

            #endregion



            #region Q3
           // Smart_Delivery_Management_System s1 = new Smart_Delivery_Management_System("New York", "potatos", 123);
           // s1.Street = "Main Street";
           // Console.WriteLine($"before modification: {s1.GetFullAddress()}");
           //string fullAddress = s1.GetFullAddress();
           // fullAddress= "Changed Address";
           // Console.WriteLine($"new address: {fullAddress}");
           // Console.WriteLine($"after modification: {s1.GetFullAddress()}");

            #endregion



            #region Q4


            #endregion


            #region Q1

            #endregion


            #region Q1

            #endregion


        }
    }
}
