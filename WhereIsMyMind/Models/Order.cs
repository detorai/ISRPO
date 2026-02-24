using System;
using System.Collections.Generic;

namespace WhereIsMyMind.Models;

public partial class Order
{
    public int OrderId { get; set; }

    public string OrderNumber { get; set; } = null!;

    public DateOnly ProductDate { get; set; }

    public DateOnly DeliveryDate { get; set; }

    public int AddressId { get; set; }

    public int UserId { get; set; }

    public string PickupCode { get; set; } = null!;

    public int StatusId { get; set; }

    public virtual Address Address { get; set; } = null!;

    public virtual ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();

    public virtual OrderStatus Status { get; set; } = null!;

    public virtual User User { get; set; } = null!;
}
