using Microsoft.AspNetCore.Identity;

namespace quizplay3.Models
{
    public class ApplicationUser : IdentityUser
    {
        // اجعلها nullable إذا ممكن تكون فارغة عند الإنشاء
        public string? FullName { get; set; }
    }
}
