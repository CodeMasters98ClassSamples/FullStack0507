using System;
using System.Collections.Generic;
using System.Text;

namespace FullStack0507.MySharedDomain.Entities;

public interface IUpdatableEntity
{
    public DateTime? UpdatedAt { get; set; }
    public int UpdatedByUserId { get; set; }
}
