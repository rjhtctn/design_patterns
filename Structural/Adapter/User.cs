namespace Adapter
{
    public class User
    {
        public int Id { get; set; }
        public string? Email { get; set; }
        public string? Username { get; set; } 
        public string? Name { get; set; }
        public string? Lastname { get; set; } 
        public string? Location { get; set; }
        public bool IsActive { get; set; }

        public override string ToString()
        {
            return $"ID: {Id}\n" +
                   $"Email: {Email}\n" +
                   $"Username: {Username}\n" +
                   $"Full name: {Name} {Lastname}\n" +
                   $"Location: {Location}\n" +
                   $"Is active: {IsActive}";
        }
    }
}