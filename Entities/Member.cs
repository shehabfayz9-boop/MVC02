using MVC02.Entities.Enums;

namespace MVC02.Entities
{
    public class Member : GymUser
    {
       public string photo { get; set; } = default!;
       public ICollection<Membership> Membersubscription { get; set; } = default!;
    }
}
