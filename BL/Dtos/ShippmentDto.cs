using System;
using System.Collections.Generic;
using System.Text;
using BL.Dtos.Base;

namespace BL.Dtos
{
    public class ShippmentDto : BaseDto
    {
        public DateTime ShippingDate { get; set; }
        public UserReceiverDto UserReceiver { get; set; }
        public UserSebderDto UserSender { get; set; }
        public Guid ReceiverId { get; set; }
        public Guid SenderId { get; set; }
        public Guid ShippingTypeId { get; set; }
        public Guid? PackageTypeId { get; set; }
        public Guid? CarrierId { get; set; }
        public DateTime? PickupDate { get; set; }
        public DateTime? DelivryDate { get; set; }
        public DateTime? DropoffDate { get; set; }

        public DateTime? ExpectedDeliveryDate { get; set; }

        public string? DeliveryInstructions { get; set; }

        public double Width { get; set; }
        public double Height { get; set; }
        public double Weight { get; set; }
        public double Length { get; set; }

        public decimal? PackageValue { get; set; }
        public decimal ShippingRate { get; set; }

        public Guid? PaymentMethodId { get; set; }
        public Guid? UserSubscriptionId { get; set; }

        public double? TrackingNumber { get; set; }
        public Guid? ReferenceId { get; set; }

    }
}
