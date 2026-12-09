using System;
using System.Collections.Generic;
using System.Text;
using BL.Dtos.Base;

namespace BL.Dtos
{
    public class UserSebderDto : BaseDto
    {
        public Guid UserId { get; set; }

        public string SenderName { get; set; } = null!;

        public string? ContactName { get; set; }

        public string Email { get; set; } = null!;

        public string Phone { get; set; } = null!;

        public Guid CityId { get; set; }
        public Guid CountryId { get; set; }

        public string Address { get; set; } = null!;

        public string? AddressLine2 { get; set; }

        public string? PostalCode { get; set; }

        public string? StateProvince { get; set; }

        public string? PhoneExtension { get; set; }

        public bool IsDefaultAddress { get; set; }
    }
}
