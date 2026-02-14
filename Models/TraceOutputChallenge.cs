using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace quizplay3.Models
{
    public class TraceOutputChallenge
    {
        public int Id { get; set; }

        [Required]
        [StringLength(200)]
        public string Title { get; set; }   // عنوان التحدي

        [Required]
        public string Code { get; set; }    // الكود المطلوب تتبعه

        [Required]
        public string ExpectedOutput { get; set; } // المخرجات الصحيحة


    }
}