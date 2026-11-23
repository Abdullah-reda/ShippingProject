using System.Collections.Generic;

namespace Domains;

public class TbPackageType : BaseTable
{
    public string? PackageTypeAname { get; set; }

    public string? PackageTypeEname { get; set; }

    public virtual ICollection<TbShippment> TbShippments { get; set; } = new List<TbShippment>();
}
