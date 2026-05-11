using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Login.Models;

public partial class Booking
{
    public long Id { get; set; }

    public Guid Guid { get; set; }

    public long UserId { get; set; }

    public DateTime BookingDate { get; set; }

    public long? CouponId { get; set; }

    public long? TransactionId { get; set; }

    public decimal? AmountPaid { get; set; }
}