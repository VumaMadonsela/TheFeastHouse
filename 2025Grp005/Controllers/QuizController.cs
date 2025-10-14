using _2025Grp005.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;

namespace _2025Grp005.Controllers
{
    public class QuizController : Controller
    {
        private Db db = new Db();

        // GET: Quiz/Start
        public ActionResult Start(int applicationId)
        {
            var app = db.JobApplications.Find(applicationId);
            if (app == null) return HttpNotFound();

            var quiz = new QuizViewModel
            {
                ApplicationId = applicationId,
                Questions = new List<QuizQuestionViewModel>
        {
            new QuizQuestionViewModel {
                Id = 1,
                Question = "A customer gives you R200 for a bill of R153.50. How much change should you give?",
                Options = new List<string> { "R46.50", "R56.50" },
                CorrectAnswer = "R46.50"
            },
            new QuizQuestionViewModel {
                Id = 2,
                Question = "A customer complains about slow service. What should you do first?",
                Options = new List<string> {
                    "Apologize and try to resolve the issue politely.",
                    "Ignore them because you are too busy."
                },
                CorrectAnswer = "Apologize and try to resolve the issue politely."
            },
            new QuizQuestionViewModel {
                Id = 3,
                Question = "If a burger costs R55 and a drink costs R25, what is the total for 2 burgers and 2 drinks?",
                Options = new List<string> { "R160", "R150" },
                CorrectAnswer = "R160"
            },
            new QuizQuestionViewModel {
                Id = 4,
                Question = "A customer drops their fork and asks for another. What should you do?",
                Options = new List<string> { "Quickly bring a clean fork.", "Tell them to use the same fork." },
                CorrectAnswer = "Quickly bring a clean fork."
            },
            new QuizQuestionViewModel {
                Id = 5,
                Question = "If a table’s total bill is R385 and they pay R400, what is the correct change?",
                Options = new List<string> { "R25", "R15" },
                CorrectAnswer = "R15"
            },
            new QuizQuestionViewModel {
                Id = 6,
                Question = "A customer asks for vegetarian options, but you are unsure. What should you do?",
                Options = new List<string> { "Check the menu or ask the kitchen before answering.", "Guess and suggest any meal." },
                CorrectAnswer = "Check the menu or ask the kitchen before answering."
            },
            new QuizQuestionViewModel {
                Id = 7,
                Question = "Which is the best way to welcome customers?",
                Options = new List<string> { "Greet them with a smile and show them to a table.", "Wait for them to find a table themselves." },
                CorrectAnswer = "Greet them with a smile and show them to a table."
            },
            new QuizQuestionViewModel {
                Id = 8,
                Question = "The bill is R120. A customer gives R200 and says 'keep R20 as a tip.' How much change do you return?",
                Options = new List<string> { "R60", "R80" },
                CorrectAnswer = "R60"
            },
            new QuizQuestionViewModel {
                Id = 9,
                Question = "If a customer spills a drink, what should you do?",
                Options = new List<string> { "Clean it up quickly and replace the drink if possible.", "Leave it until later because you are busy." },
                CorrectAnswer = "Clean it up quickly and replace the drink if possible."
            },
            new QuizQuestionViewModel {
                Id = 10,
                Question = "Which is more important for good service?",
                Options = new List<string> { "Being friendly, polite, and attentive to customers.", "Only focusing on bringing food quickly." },
                CorrectAnswer = "Being friendly, polite, and attentive to customers."
            }
        }
            };

            return View(quiz);
        }


        // POST: Quiz/Submit
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Submit(QuizViewModel model)
        {
            var app = db.JobApplications.Find(model.ApplicationId);
            if (app == null) return HttpNotFound();

            int score = 0;
            foreach (var q in model.Questions)
            {
                if (q.SelectedAnswer == q.CorrectAnswer)
                {
                    score++;
                }
            }

            int percentage = (score * 100) / model.Questions.Count;

            app.Status = percentage >= 80 ? "Passed Quiz" : "Failed Quiz";
            app.QuizScore = percentage;
            db.SaveChanges();

            ViewBag.Score = percentage;
            ViewBag.Status = app.Status;

            return View("Result");
        }
    }
}
