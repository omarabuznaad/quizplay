using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using quizplay3.Data;
using quizplay3.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using Newtonsoft.Json;


namespace quizplay3.Controllers
{
    public class GamesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public GamesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // ===== الصفحة الرئيسية لاختيار الألعاب =====
        [Authorize(Roles = "User,Admin")]
        public IActionResult StartGame()
        {
            return View();
        }

        // ===== لعبة اكتشاف الأخطاء (Debugging Game) =====
        [Authorize(Roles = "User,Admin")]
        public IActionResult DebuggingGame()
        {
            // جلب 10 تحديات عشوائية وتحويلها إلى قائمة
            var challenges = _context.DebuggingChallenges
                                     .OrderBy(q => Guid.NewGuid())
                                     .Take(10)
                                     .ToList(); // هذه هي الكلمة السحرية التي تحل المشكلة

            if (challenges == null || !challenges.Any())
            {
                return Content("لا توجد تحديات في قاعدة البيانات حالياً.");
            }

            return View(challenges); // إرسال القائمة كاملة للصفحة
        }


        [Authorize(Roles = "User,Admin")]
        [HttpPost]
        public IActionResult SubmitDebuggingGame(Dictionary<int, string> userAnswers)
        {
            int score = 0;
            var reviewList = new List<UserAnswer>();

            if (userAnswers != null)
            {
                foreach (var entry in userAnswers)
                {
                    var challenge = _context.DebuggingChallenges.Find(entry.Key);
                    if (challenge != null)
                    {
                        string correctFix = challenge.CorrectedCode?.Trim().Replace("\r", "") ?? "";
                        string userFix = entry.Value?.Trim().Replace("\r", "") ?? "";

                        if (correctFix == userFix)
                        {
                            score++;
                        }

                        bool isCorrect = correctFix == userFix;

                        reviewList.Add(new UserAnswer
                        {
                            QuestionText = challenge.CorrectedCode,
                            SelectedOption = userFix,
                            CorrectOption = correctFix,
                            IsCorrect = isCorrect
                        });

                    }
                }
            }

            // خزّن الإجابات في TempData
            TempData["UserAnswers"] = Newtonsoft.Json.JsonConvert.SerializeObject(reviewList);

            ViewBag.FinalScore = score;
            return View("QuizResult");
        }



        // ===== لعبة ترتيب الكود (Code Ordering Game) =====
        [Authorize(Roles = "User,Admin")]
        public IActionResult CodeOrderingGame()
        {
            // الخطأ عندك غالباً هنا، تأكد أنها ToList() وتجلب مجموعة أسئلة
            var snippets = _context.CodeOrderingSnippets
                                   .OrderBy(q => Guid.NewGuid()) // ترتيب عشوائي
                                   .Take(10)                     // اختيار 10
                                   .ToList();                    // تحويل لقائمة

            return View(snippets); // الآن سنرسل قائمة (List) وليس عنصراً واحداً
        }

        [Authorize(Roles = "User,Admin")]
        [HttpPost]
        public IActionResult SubmitOrderingGame(Dictionary<int, List<string>> userAnswers)
        {
            int score = 0;
            var reviewList = new List<UserAnswer>();

            if (userAnswers != null)
            {
                foreach (var entry in userAnswers)
                {
                    var snippet = _context.CodeOrderingSnippets.Find(entry.Key);
                    if (snippet != null)
                    {
                        // الترتيب الصحيح المخزن في قاعدة البيانات
                        var correctOrder = snippet.Lines ?? new List<string>();
                        // الترتيب الذي أرسله المستخدم
                        var userOrder = entry.Value ?? new List<string>();

                        // نطهر كل سطر ونقارن القوائم بعد التنظيف
                        var normalizedCorrect = correctOrder.Select(s => (s ?? "").Trim()).ToList();
                        var normalizedUser = userOrder.Select(s => (s ?? "").Trim()).ToList();

                        if (normalizedCorrect.SequenceEqual(normalizedUser))
                        {
                            score++;
                        }

                        // نحضر نص السؤال والإجابات للعرض في صفحة المراجعة
                        string questionText = snippet.Title ?? $"Ordering snippet #{snippet.Id}";
                        string correctJoined = string.Join("\n", normalizedCorrect);
                        string userJoined = string.Join("\n", normalizedUser);

                        bool isCorrect = normalizedCorrect.SequenceEqual(normalizedUser);

                        reviewList.Add(new UserAnswer
                        {
                            QuestionText = questionText,
                            SelectedOption = userJoined,
                            CorrectOption = correctJoined,
                            IsCorrect = isCorrect
                        });

                    }
                }
            }

            // خزّن الإجابات في TempData بنفس طريقة SubmitDebuggingGame
            TempData["UserAnswers"] = Newtonsoft.Json.JsonConvert.SerializeObject(reviewList);

            ViewBag.FinalScore = score;
            return View("QuizResult");
        }




        // ميثود إرسال حل ترتيب الكود والتحقق منه
        [Authorize(Roles = "User,Admin")]
        [HttpPost]
        public IActionResult SubmitCodeOrdering(int id, List<string> userOrder)
        {
            var snippet = _context.CodeOrderingSnippets.FirstOrDefault(x => x.Id == id);
            if (snippet == null) return NotFound();

            bool isCorrect = snippet.Lines.SequenceEqual(userOrder);
            ViewBag.IsCorrect = isCorrect;
            ViewBag.UserOrder = userOrder;

            return View("CodeOrderingGame", snippet);
        }

        // 1. الأكشن المسؤول عن تشغيل اللعبة
        [Authorize(Roles = "User,Admin")]
        public IActionResult TraceOutputGame()
        {
            var questions = _context.TraceOutputChallenges
                                    .OrderBy(q => Guid.NewGuid()) // عشوائي
                                    .Take(10)                     // 10 أسئلة
                                    .ToList();

            return View(questions); // سيبحث عن ملف اسمه TraceOutputGame.cshtml
        }

        // 2. الأكشن المسؤول عن استلام الإجابات
        [Authorize(Roles = "User,Admin")]
        [HttpPost]
        public IActionResult SubmitTraceGame(Dictionary<int, string> userAnswers)
        {
            int score = 0;
            var reviewList = new List<UserAnswer>();

            if (userAnswers != null)
            {
                foreach (var entry in userAnswers)
                {
                    var question = _context.TraceOutputChallenges.Find(entry.Key);
                    if (question == null) continue;

                    // توحيد نهاية السطر وإزالة الفراغات الزائدة للمقارنة
                    string expected = (question.ExpectedOutput ?? "").Replace("\r\n", "\n").Trim();
                    string userAns = (entry.Value ?? "").Replace("\r\n", "\n").Trim();

                    // مقارنة غير حساسة لحالة الأحرف
                    bool isCorrect = string.Equals(expected, userAns, StringComparison.OrdinalIgnoreCase);

                    if (isCorrect)
                    {
                        score++;
                    }

                    // انشئ كائن المراجعة
                   
                    reviewList.Add(new UserAnswer
                    {
                        QuestionText = question.Title ?? $"Trace question #{question.Id}",
                        SelectedOption = userAns,
                        CorrectOption = expected,
                        IsCorrect = isCorrect
                    });




                }
            }

            // خزّن المراجعة في TempData بنفس طريقة الباقي (سيريالايز إلى JSON)
            TempData["UserAnswers"] = Newtonsoft.Json.JsonConvert.SerializeObject(reviewList);

            ViewBag.FinalScore = score;
            return View("QuizResult");
        }



        public IActionResult ReviewAnswers()
        {
            if (TempData["UserAnswers"] != null)
            {
                var userAnswers = Newtonsoft.Json.JsonConvert
                    .DeserializeObject<List<UserAnswer>>(TempData["UserAnswers"].ToString());

                return View(userAnswers);
            }

            return View(new List<UserAnswer>()); // لو ما في بيانات، رجع قائمة فاضية
        }



    }

}