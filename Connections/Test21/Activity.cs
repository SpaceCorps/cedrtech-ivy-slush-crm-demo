using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Test21.Connections.Test21;

[Table("activity")]
[Index("ActivityTypeId", Name = "IX_activity_activity_type_id")]
[Index("AgentId", Name = "IX_activity_agent_id")]
[Index("CommunicationSourceId", Name = "IX_activity_communication_source_id")]
[Index("DealId", Name = "IX_activity_deal_id")]
public partial class Activity
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("deal_id")]
    public int DealId { get; set; }

    [Column("agent_id")]
    public int AgentId { get; set; }

    [Column("activity_type_id")]
    public int ActivityTypeId { get; set; }

    [Column("communication_source_id")]
    public int CommunicationSourceId { get; set; }

    [Column("notes")]
    public string? Notes { get; set; }

    [Column("activity_date")]
    public DateTime ActivityDate { get; set; }

    [Column("created_at")]
    public DateTime CreatedAt { get; set; }

    [Column("updated_at")]
    public DateTime UpdatedAt { get; set; }

    [ForeignKey("ActivityTypeId")]
    [InverseProperty("Activities")]
    public virtual ActivityType ActivityType { get; set; } = null!;

    [ForeignKey("AgentId")]
    [InverseProperty("Activities")]
    public virtual Agent Agent { get; set; } = null!;

    [ForeignKey("CommunicationSourceId")]
    [InverseProperty("Activities")]
    public virtual CommunicationSource CommunicationSource { get; set; } = null!;

    [ForeignKey("DealId")]
    [InverseProperty("Activities")]
    public virtual Deal Deal { get; set; } = null!;
}
