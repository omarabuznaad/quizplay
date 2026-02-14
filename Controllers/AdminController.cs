using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using quizplay3.Data;
using quizplay3.Models;
using System.Linq;

namespace quizplay3.Controllers
{
    // [Authorize(Roles = "Admin")] // يفضل تفعيلها لحماية لوحة التحكم
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AdminController(ApplicationDbContext context)
        {
            _context = context;
        }

        [Authorize(Roles = "Admin")]
        public IActionResult Index()
        {
            return View();
        }

        // ==========================================
        // 1. قسم ترتيب الكود (Code Ordering)
        // ==========================================

        [Authorize(Roles = "Admin")]
        public IActionResult ListCodeOrdering()
        {
            var snippets = _context.CodeOrderingSnippets.ToList();
            return View(snippets);
        }

        [Authorize(Roles = "Admin")]
        [HttpGet]
        public IActionResult AddCodeOrdering() => View();

        [Authorize(Roles = "Admin")]
        [HttpPost]
        public IActionResult AddCodeOrdering(string Title, string RawLines)
        {
            var lines = RawLines
                .Split(new[] { "\r\n", "\n" }, StringSplitOptions.RemoveEmptyEntries)
                .Select(s => s.Trim())
                .ToList();

            var snippet = new CodeOrderingSnippet { Title = Title, Lines = lines };
            _context.CodeOrderingSnippets.Add(snippet);
            _context.SaveChanges();
            return RedirectToAction(nameof(ListCodeOrdering));
        }

        [Authorize(Roles = "Admin")]
        [HttpGet]
        public IActionResult EditCodeOrdering(int id)
        {
            var snippet = _context.CodeOrderingSnippets.FirstOrDefault(x => x.Id == id);
            if (snippet == null) return NotFound();

            var model = new CodeOrderingInputModel
            {
                Title = snippet.Title,
                RawLines = string.Join("\n", snippet.Lines)
            };
            ViewBag.SnippetId = id;
            return View(model);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        public IActionResult EditCodeOrdering(int id, CodeOrderingInputModel input)
        {
            var snippet = _context.CodeOrderingSnippets.FirstOrDefault(x => x.Id == id);
            if (snippet == null) return NotFound();

            snippet.Title = input.Title;
            snippet.Lines = input.RawLines
                .Split(new[] { "\r\n", "\n" }, StringSplitOptions.RemoveEmptyEntries)
                .Select(s => s.Trim())
                .ToList();

            _context.Update(snippet);
            _context.SaveChanges();
            return RedirectToAction(nameof(ListCodeOrdering));
        }

        // 1. عرض صفحة الحذف (GET)
        [Authorize(Roles = "Admin")]
        [HttpGet]
        public IActionResult DeleteCodeOrdering(int id)
        {
            // تأكد أنك تجلب عنصراً واحداً فقط بناءً على الرقم التعريفي (id)
            var snippet = _context.CodeOrderingSnippets
                                  .FirstOrDefault(x => x.Id == id);

            // إذا لم يجد العنصر، يعرض صفحة 404 بدلاً من تعليق البرنامج
            if (snippet == null)
            {
                return NotFound();
            }

            // الخطأ كان هنا غالباً: تأكد أنك ترسل snippet (الكائن المنفرد) 
            // وليس _context.CodeOrderingSnippets.ToList()
            return View(snippet);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost, ActionName("DeleteCodeOrdering")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteOrderingConfirmed(int id)
        {
            var snippet = _context.CodeOrderingSnippets.Find(id);
            if (snippet != null)
            {
                _context.CodeOrderingSnippets.Remove(snippet);
                _context.SaveChanges();
            }
            return RedirectToAction(nameof(ListCodeOrdering));
        }

        // ==========================================
        // 2. قسم تصحيح الأخطاء (Debugging)
        // ==========================================

        [Authorize(Roles = "Admin")]
        public IActionResult ListDebugging()
        {
            return View(_context.DebuggingChallenges.ToList());
        }

        [Authorize(Roles = "Admin")]
        [HttpGet]
        public IActionResult AddDebugging() => View();

        [Authorize(Roles = "Admin")]
        [HttpPost]
        public IActionResult AddDebugging(DebuggingChallenge challenge)
        {
            if (ModelState.IsValid)
            {
                _context.DebuggingChallenges.Add(challenge);
                _context.SaveChanges();
                return RedirectToAction(nameof(ListDebugging));
            }
            return View(challenge);
        }

        [Authorize(Roles = "Admin")]
        [HttpGet]
        public IActionResult EditDebugging(int id)
        {
            var challenge = _context.DebuggingChallenges.Find(id);
            if (challenge == null) return NotFound();
            return View(challenge);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        public IActionResult EditDebugging(int id, DebuggingChallenge input)
        {
            var challenge = _context.DebuggingChallenges.Find(id);
            if (challenge == null) return NotFound();

            challenge.Title = input.Title;
            challenge.CodeWithErrors = input.CodeWithErrors;
            challenge.CorrectedCode = input.CorrectedCode;

            _context.Update(challenge);
            _context.SaveChanges();
            return RedirectToAction(nameof(ListDebugging));
        }

        [Authorize(Roles = "Admin")]
        [HttpGet]
        public IActionResult DeleteDebugging(int id)
        {
            var challenge = _context.DebuggingChallenges.Find(id);
            if (challenge == null) return NotFound();
            return View(challenge);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost, ActionName("DeleteDebugging")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteDebuggingConfirmed(int id)
        {
            var challenge = _context.DebuggingChallenges.Find(id);
            if (challenge != null)
            {
                _context.DebuggingChallenges.Remove(challenge);
                _context.SaveChanges();
            }
            return RedirectToAction(nameof(ListDebugging));
        }

        // ==========================================
        // 3. قسم تتبع المخرجات (Trace Output)
        // ==========================================
        [Authorize(Roles = "Admin")]
        public IActionResult ListTraceOutputChallenge()
        {
            return View(_context.TraceOutputChallenges.ToList());
        }

        [HttpGet]
        [Authorize(Roles = "Admin")]
        public IActionResult AddTraceOutputChallenge() => View();

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public IActionResult AddTraceOutputChallenge(TraceOutputChallenge challenge)
        {
            if (ModelState.IsValid)
            {
                _context.TraceOutputChallenges.Add(challenge);
                _context.SaveChanges();
                return RedirectToAction(nameof(ListTraceOutputChallenge));
            }
            return View(challenge);
        }

        [HttpGet]
        [Authorize(Roles = "Admin")]
        public IActionResult EditTraceOutputChallenge(int id)
        {
            var challenge = _context.TraceOutputChallenges.Find(id);
            if (challenge == null) return NotFound();
            return View(challenge);
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public IActionResult EditTraceOutputChallenge(int id, TraceOutputChallenge input)
        {
            if (ModelState.IsValid)
            {
                _context.Update(input);
                _context.SaveChanges();
                return RedirectToAction(nameof(ListTraceOutputChallenge));
            }
            return View(input);
        }

        [HttpGet]
        [Authorize(Roles = "Admin")]
        public IActionResult DeleteTraceOutputChallenge(int id)
        {
            var challenge = _context.TraceOutputChallenges.Find(id);
            if (challenge == null) return NotFound();
            return View(challenge);
        }

        [HttpPost, ActionName("DeleteTraceOutputChallenge")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public IActionResult DeleteTraceConfirmed(int id)
        {
            var challenge = _context.TraceOutputChallenges.Find(id);
            if (challenge != null)
            {
                _context.TraceOutputChallenges.Remove(challenge);
                _context.SaveChanges();
            }
            return RedirectToAction(nameof(ListTraceOutputChallenge));
        }


        [Authorize(Roles = "Admin")]
        public IActionResult ListUsers()
        {
            // استرجاع كل المستخدمين
            var users = _context.Users
                .OrderBy(u => u.Id) // ترتيب حسب Id
                .Skip(1)            // تخطي أول مستخدم (الأدمن الأساسي)
                .ToList();

            return View(users);
        }





        [Authorize(Roles = "Admin")]
        [HttpGet]
        public IActionResult EditUser(string id)
        {
            var user = _context.Users.FirstOrDefault(u => u.Id == id);
            if (user == null) return NotFound();
            return View(user);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        public IActionResult EditUser(ApplicationUser input)
        {
            var user = _context.Users.FirstOrDefault(u => u.Id == input.Id);
            if (user == null) return NotFound();

            user.UserName = input.UserName;
            user.Email = input.Email;
            user.PhoneNumber = input.PhoneNumber;

            _context.Update(user);
            _context.SaveChanges();
            return RedirectToAction(nameof(ListUsers));
        }



        [Authorize(Roles = "Admin")]
        [HttpGet]
        public IActionResult DeleteUser(string id)
        {
            var user = _context.Users.FirstOrDefault(u => u.Id == id);
            if (user == null) return NotFound();
            return View(user);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost, ActionName("DeleteUser")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteUserConfirmed(string id)
        {
            var user = _context.Users.FirstOrDefault(u => u.Id == id);
            if (user != null)
            {
                _context.Users.Remove(user);
                _context.SaveChanges();
            }
            return RedirectToAction(nameof(ListUsers));
        }



    }
}