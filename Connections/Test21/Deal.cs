using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Test21.Connections.Test21;

[Table("deal")]
[Index("AgentId", Name = "IX_deal_agent_id")]
[Index("CustomerId", Name = "IX_deal_customer_id")]
[Index("DealStatusId", Name = "IX_deal_deal_status_id")]
public partial class Deal
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("customer_id")]
    public int CustomerId { get; set; }

    [Column("agent_id")]
    public int? AgentId { get; set; }

    [Column("deal_status_id")]
    public int DealStatusId { get; set; }

    [Column("title")]
    public string Title { get; set; } = null!;

    [Column("amount")]
    public decimal? Amount { get; set; }

    [Column("close_date")]
    public DateTime? CloseDate { get; set; }

    [Column("created_at")]
    public DateTime CreatedAt { get; set; }

    [Column("updated_at")]
    public DateTime UpdatedAt { get; set; }

    [InverseProperty("Deal")]
    public virtual ICollection<Activity> Activities { get; set; } = new List<Activity>();

    [ForeignKey("AgentId")]
    [InverseProperty("Deals")]
    public virtual Agent? Agent { get; set; }

    [ForeignKey("CustomerId")]
    [InverseProperty("Deals")]
    public virtual Customer Customer { get; set; } = null!;

    [ForeignKey("DealStatusId")]
    [InverseProperty("Deals")]
    public virtual DealStatus DealStatus { get; set; } = null!;
}
