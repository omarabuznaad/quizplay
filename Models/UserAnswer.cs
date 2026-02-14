using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;


namespace quizplay3.Models
{
    public class UserAnswer
    {
        public int Id { get; set; }                // مفتاح أساسي
        public string UserId { get; set; }         // ربط بالطالب (AspNetUsers)
        public string ExamName { get; set; }       // اسم الامتحان أو نوعه
        public string QuestionText { get; set; }
        public string SelectedOption { get; set; }
        public string CorrectOption { get; set; }


        public bool IsCorrect { get; set; }

        public DateTime SubmittedAt { get; set; }
    }

}



//public class UserAnswerRecord
//{
//    public int Id { get; set; }                // مفتاح أساسي
//    public string UserId { get; set; }         // ربط بالطالب (AspNetUsers)
//    public string ExamName { get; set; }       // اسم الامتحان أو نوعه
//    public string QuestionText { get; set; }
//    public string SelectedOption { get; set; }
//    public string CorrectOption { get; set; }
//    public bool IsCorrect { get; set; }
//    public DateTime SubmittedAt { get; set; }  // وقت الإرسال
//}
