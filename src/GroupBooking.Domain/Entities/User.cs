namespace GroupBooking.src.GroupBooking.Domain.Entities
{
    public class User
    {
        public Guid UserId { get; set; }

        public string Name { get; set; }
            
        public string Email { get; set; }

        public string Password { get; set; } //Hashed password

        public DateTime CreatedDate { get; set; } = DateTime.Now;

    }
}
