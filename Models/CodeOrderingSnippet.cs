using System.Collections.Generic;

namespace quizplay3.Models
{
    // الموديل الأصلي لقاعدة البيانات
    public class CodeOrderingSnippet
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public List<string> Lines { get; set; }
    }

    // الكلاس الجديد لاستقبال الإجابة من المتصفح عبر AJAX
    public class OrderingSubmission
    {
        public int Id { get; set; }
        public List<string> UserOrder { get; set; }
    }
}