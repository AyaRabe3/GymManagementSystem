namespace GymManagementSystem.Entities
{
    public class Plan:BaseEntity
    {
        public string Name { get; set; } = default!;
        public string Description { get; set; } = default!;
        public decimal Price { get; set; }
        public int DurationDays { get; set; }
        public bool IsActive { get; set; }

        #region Relationships
        public ICollection<Membership> PlanSubscriptions { get; set; } = new HashSet<Membership>();

        #endregion


    }
}
