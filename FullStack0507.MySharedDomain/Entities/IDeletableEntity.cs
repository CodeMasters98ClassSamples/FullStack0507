using System;
using System.Collections.Generic;
using System.Text;

namespace FullStack0507.MySharedDomain.Entities;

public interface IDeletableEntity
{
    public DateTime? DeletedAt { get; set; }
    public bool IsDeleted { get; set; }
}
