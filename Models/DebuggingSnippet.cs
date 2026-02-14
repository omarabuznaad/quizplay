namespace quizplay3.Models
{
    public class DebuggingSnippet
    {
        public int Id { get; set; }              // رقم التحدي
        public string Title { get; set; }        // عنوان التحدي
        public string CodeWithErrors { get; set; } // الكود فيه خطأ
        public string CorrectedCode { get; set; }   // الكود الصحيح
    }
}
