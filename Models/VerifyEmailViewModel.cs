namespace quizplay3.Models
{
    public class VerifyEmailViewModel
    {
        public string UserId { get; set; }
        public string Token { get; set; }
        public bool IsVerified { get; set; }
    }

}
