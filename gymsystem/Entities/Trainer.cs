using gymsystem.Entities.Enums;

namespace gymsystem.Entities
{
    public class Trainer : GymUser
    {
        public DateTime HireDate { get; set; }
        public Specialty Specialty { get; set; }
    }
}
