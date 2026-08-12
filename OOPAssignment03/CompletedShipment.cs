using System;
using System.Collections.Generic;
using System.Text;

namespace OOPAssignment03
{
    /// <summary>
    ///  sealed class: No class can inherit from CompletedShipment.
    /// </summary>
    sealed internal class CompletedShipment : Shipment
    {
        public CompletedShipment(string trackingCode, string description, double weight, decimal deliveryFee, DeliveryAddress destination)
        : base ( trackingCode, description, weight, deliveryFee, destination) 
        {
        }

    }
}
