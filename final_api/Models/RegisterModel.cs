namespace final_api.Models
{
    public class RegisterModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string Password { get; set; } = null!;
        public string Phone { get; set; } = null!;
        public string Username { get; set; } = null!;
    }
}
