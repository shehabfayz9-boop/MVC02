namespace MVC02.Entities
{
    public class Session :BaseEntity

    {
        public string Description { get; set; } = default!;
        public int Capacity { get; set; } = default!;
        public DateTime StartDate { get; set; } = default!;
        public DateTime EndDate { get; set; } = default!;
        public int TrainerId { get; set; } = default!; //FK
        public Trainer Trainer { get; set; } = default!;


    }
}
