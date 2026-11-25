namespace MVC02.Entities
{
    public class Plan : BaseEntity
            
    {
        public string Description { get; set; } = default!;
        public string Name { get; set; } = default!;
        public decimal Price { get; set; } = default!;
        public int DurationDays { get; set; } = default!;
        public bool IsActive { get; set; } = default!;

        public ICollection<Membership> plansubscription { get; set; } = default!;
    }
}
