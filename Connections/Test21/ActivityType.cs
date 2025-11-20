using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Test21.Connections.Test21;

[Table("activity_type")]
[Index("Name", Name = "IX_activity_type_name", IsUnique = true)]
public partial class ActivityType
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("name")]
    public string Name { get; set; } = null!;

    [Column("created_at")]
    public DateTime CreatedAt { get; set; }

    [Column("updated_at")]
    public DateTime UpdatedAt { get; set; }

    [InverseProperty("ActivityType")]
    public virtual ICollection<Activity> Activities { get; set; } = new List<Activity>();
}
