using System;
using System.Collections.Generic;

namespace Domains;

public partial class TbUserReceiver : BaseTable
{

    public Guid UserId { get; set; }

    public string ReceiverName { get; set; } = null!;

    public string? ContactName { get; set; }

    public string Email { get; set; } = null!;

    public string Phone { get; set; } = null!;

    public Guid CityId { get; set; }

    public string Address { get; set; } = null!;

    public string? AddressLine2 { get; set; }

    public string? PostalCode { get; set; }

    public string? StateProvince { get; set; }

    public string? PhoneExtension { get; set; }

    public bool IsDefaultAddress { get; set; }

    public virtual TbCity City { get; set; } = null!;

    public virtual ICollection<TbShippment> TbShippments { get; set; } = new List<TbShippment>();
}
