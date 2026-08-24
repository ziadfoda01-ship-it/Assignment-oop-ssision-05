//using System;
//using System.Collections.Generic;
//using System.Text;

//namespace Assignmint_oop_05
//{
//    internal abstract partial class Shipment
//    {
//        public abstract decimal EstimatedCost { get; }
//        public abstract void APrintShipment();
//        public string TrackingCode { get; set; }
//        public string Description { get; set; }
//        public decimal Weight { get; set; }
//        public decimal DeliveryFee { get; set; }
//        public DeliveryAddress Destination { get; set; }

//        public Shipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination)
//        {
//            TrackingCode = trackingCode;
//            Description = description;
//            Weight = weight;
//            DeliveryFee = deliveryFee;
//            Destination = destination;
//            TotalShipmentsCreated++;


//        }
//        public void updatWeight(decimal newWeight)
//        {
//            Weight = newWeight;
//        }
//        public void updatWeight(decimal newWeight, decimal packingWeigh)
//        {
//            Weight = newWeight + packingWeigh;
//        }
//        public virtual void UpdateDeliveryFee()
//        {

//        }
//        public virtual void PrintShipment()
//        {
//            Console.WriteLine($"Tracking Code : {TrackingCode}");
//            Console.WriteLine($"Description   : {Description}");
//            Console.WriteLine($"Weight        : {Weight} KG");
//            Console.WriteLine($"Delivery Fee  : {DeliveryFee} EGP");

//        }
//        public static int TotalShipmentsCreated;
//        public static int GetTotalShipmentCreated()
//        { return TotalShipmentsCreated; }
//        static Shipment()

//        {
//            Console.WriteLine("Shipment System Initialized");
//        }
//        public Shipment ShallowCaping()
//        {
//            return (Shipment)MemberwiseClone();

//        }
//        public Shipment DeepCaping()
//        {
//            Shipment copy = ShallowCaping();
//            copy.Destination = new DeliveryAddress
//            {
//                City = this.Destination.City,
//                Strreet = this.Destination.Strreet,
//                Building = this.Destination.Building,

//            };
//            return copy;
//        }
//        partial void onTrackingStatusChanged(string newStatus);
//    }
//}
