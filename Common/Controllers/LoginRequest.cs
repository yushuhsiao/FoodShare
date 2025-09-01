namespace FoodShare.Models
{
    public class LoginRequest
    {
        public string SessionId { get; set; }

        //public string UserName { get; set; }
        //public string Password { get; set; }
    }
    public class LoginResponse
    {
        public bool Success { get; set; }
    }
}
