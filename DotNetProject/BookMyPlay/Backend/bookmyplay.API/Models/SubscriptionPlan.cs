using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace bookmyplay.API.Models
{
    [Table("subscription_plans")]
    public class SubscriptionPlan
    {
        [Key]
        public long Id { get; set; }

        public string? PlanName { get; set; }
        public int? Duration { get; set; } // In months
        public double? Price { get; set; }
        public string? Description { get; set; }
        public string? Status { get; set; } // ACTIVE or INACTIVE
    }
}
