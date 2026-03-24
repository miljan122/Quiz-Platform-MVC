using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using QuizApp.Models;
using System.IO;
using PagedList;



namespace QuizApp.Controllers
{
    public class HomeController : Controller
    {

        QuizAppEntities1 db = new QuizAppEntities1();
        [HttpGet]

        public List<StudentAnswer> GetStudentAnswers()
        {
            // Pretpostavimo da imaš odgovore studenta u nekoj kolekciji
            var answers = new List<StudentAnswer>
        {
            new StudentAnswer { QuestionId = 1, SelectedAnswer = "A", CorrectAnswer = "A" },
            new StudentAnswer { QuestionId = 2, SelectedAnswer = "B", CorrectAnswer = "B" }
        };

            return answers;
        }

        public ActionResult sregister()
        {



            return View();
        }

        [HttpPost]
        public ActionResult sregister(student svm, HttpPostedFileBase imgfile)
        {

            student s = new student();




            try
            {
                s.std_name = svm.std_name;
                s.std_password = svm.std_password;
                s.std_image = UploadImage(imgfile);
                db.students.Add(s);
                db.SaveChanges();
                return RedirectToAction("slogin");
            }
            catch (Exception)
            {
                ViewBag.msg = "Podaci nisu mogli da se unesu";
            }



            return View();
        }
        public string UploadImage(HttpPostedFileBase imgfile)
        {
            string patch = "-1";
            try
            {
                if (imgfile != null && imgfile.ContentLength > 0)
                {
                    string extension = Path.GetExtension(imgfile.FileName).ToLower();
                    if (extension == ".jpg" || extension == ".jpeg" || extension == ".png")
                    {
                        Random r = new Random();
                        string randomName = r.Next(100000).ToString() + Path.GetFileName(imgfile.FileName);
                        string fullPath = Path.Combine(Server.MapPath("/Content/img"), randomName);
                        imgfile.SaveAs(fullPath);
                        patch = "/Content/img/" + randomName;
                    }
                }
                else
                {
                    Response.Write("<script> alert ('Samo .jpg .png ili .jpeg formati! '); </script>");
                }
            }
            catch (Exception)
            {
                patch = "-1";
            }


            return patch;
        }


        public ActionResult LogOut()
        {
            Session.Abandon();
            Session.RemoveAll();
            return RedirectToAction("Index");



        }





        public ActionResult tlogin()
        {


            return View();
        }
        [HttpPost]
        public ActionResult tlogin(tbl_admin ad)
        {

            tbl_admin a = db.tbl_admin.Where(x => x.ad_ime == ad.ad_ime && x.ad_pass == ad.ad_pass).SingleOrDefault();

            if (a != null)
            {
                Session["ad_id"] = a.ad_id;
                return RedirectToAction("Dashboard");
            }
            else
            {
                ViewBag.msg = "Pogresili ste Korisnicko ime ili lozinku !";
                return View();
            }

        }
        public ActionResult slogin()
        {
            return View();
        }
        [HttpPost]
        public ActionResult slogin(student s)
        {
            student sv = db.students.Where(x => x.std_name == s.std_name && x.std_password == s.std_password).SingleOrDefault();
            if (sv == null)
            {
                ViewBag.msg = "Nevazece korisnicko ime ili lozinka";
            }
            else
            {
                Session["std_id"] = sv.std_id;
                return RedirectToAction("ExamDashboard");
            }
            return View();
        }


        public ActionResult StartQuizz()
        {
            if (Session["std_id"] == null)
                return RedirectToAction("slogin");

            if (TempData["score"] == null)
                TempData["score"] = 0;

            if (TempData["questions"] == null)
                return RedirectToAction("ExamDashboard");

            Queue<tbl_question> qlist = (Queue<tbl_question>)TempData["questions"];

            if (qlist.Count == 0)
                return RedirectToAction("EndExam");

            tbl_question q = qlist.Peek(); // NE uklanja ga još
            TempData.Keep();
            return View(q);
        }


        [HttpPost]
        public ActionResult StartQuizz(tbl_question q)
        {
            if (TempData["score"] == null)
                TempData["score"] = 0;

            if (TempData["questions"] != null)
            {
                Queue<tbl_question> qlist = (Queue<tbl_question>)TempData["questions"];

                if (qlist.Count > 0)
                {
                    tbl_question currentQuestion = qlist.Peek();

                    // 1. Provera odgovora
                    if (q.SelectedOption == currentQuestion.QCorrectAns)
                    {
                        TempData["score"] = Convert.ToInt32(TempData["score"]) + 1;
                    }

                    // 2. Snimi odgovor u sesiju
                    var answers = Session["StudentAnswers"] as List<StudentAnswer> ?? new List<StudentAnswer>();
                    answers.Add(new StudentAnswer
                    {
                        QuestionId = currentQuestion.q_id,
                        SelectedAnswer = q.SelectedOption,
                        CorrectAnswer = currentQuestion.QCorrectAns
                    });
                    Session["StudentAnswers"] = answers;

                    // 3. Nastavi kao pre
                    qlist.Dequeue();
                    TempData["questions"] = qlist;
                    TempData.Keep();

                    if (qlist.Count == 0)
                    {
                        return RedirectToAction("EndExam");
                    }

                    return RedirectToAction("StartQuizz");
                }
            }

            return RedirectToAction("ExamDashboard");
        }


                public ActionResult ViewAllQuestions(int? id, int page = 1)
        {
            if (Session["ad_id"] == null)
            {
                return RedirectToAction("tlogin");
            }

            if (id == null)
            {
                return RedirectToAction("Dashboard");
            }

            int pageSize = 10;
            int pageIndex = page;

            var questions = db.tbl_question
                              .Where(x => x.q_fk_catid == id)
                              .OrderBy(x => x.q_id) // sortiranje po ID
                              .Skip((pageIndex - 1) * pageSize)
                              .Take(pageSize)
                              .ToList();

            int totalQuestions = db.tbl_question.Count(x => x.q_fk_catid == id);
            int totalPages = (int)Math.Ceiling((double)totalQuestions / pageSize);

            ViewBag.CurrentPage = pageIndex;
            ViewBag.TotalPages = totalPages;
            ViewBag.CategoryId = id;

            return View(questions);
        }


        public ActionResult EndExam()
        {
            if (Session["std_id"] == null)
            {
                return RedirectToAction("slogin");
            }

            int studentId = Convert.ToInt32(Session["std_id"]);
            int score = Convert.ToInt32(TempData["score"]);

            // Pretpostavimo da si sačuvao odgovore studenta u listu
            var studentAnswers = Session["StudentAnswers"] as List<StudentAnswer> ?? new List<StudentAnswer>();
            ; // Pretpostavi da ovo preuzima odgovore studenta

            int catId = Convert.ToInt32(TempData["cat_id"]);

            // Uzmi naziv ispita
            var examName = db.tbl_category1.Where(c => c.cat_id == catId).Select(c => c.car_name).FirstOrDefault();

            // Snimi rezultat ispita u bazu
            tbl_setExam examResult = new tbl_setExam
            {
                exam_fk_stu = studentId,
                exam_fk_catid = catId,
                exam_name = examName,
                std_score = score,
                exam_date = DateTime.Now
            };

            db.tbl_setExam.Add(examResult);
            db.SaveChanges();

            // Snimi odgovore studenta u tabelu student_answer
            foreach (var answer in studentAnswers)
            {
                // Provera da li pitanje postoji u bazi
                var questionExists = db.tbl_question.Any(q => q.q_id == answer.QuestionId);
                if (questionExists)
                {
                    db.student_answer.Add(new student_answer
                    {
                        sa_fk_exam = examResult.examId,
                        sa_fk_question = answer.QuestionId,
                        sa_selected_ans = answer.SelectedAnswer,
                        sa_correct_ans = answer.CorrectAnswer
                    });
                }
                else
                {
                    // Ako pitanje ne postoji, loguj grešku ili obavesti korisnika
                    Console.WriteLine($"Pitanje sa ID {answer.QuestionId} ne postoji.");
                }
            }
            db.SaveChanges();
            Session.Remove("StudentAnswers");
            // Sačuvaj ID ispita za prikaz rezultata
            TempData["examId"] = examResult.examId;

            // Prikaz rezultata
            ViewBag.Score = score;

            // Preusmeri korisnika na ViewResults
            return View();
        }

    



        public ActionResult ExamDashboard()
        {
            if (Session["std_id"] == null)
            {
                return RedirectToAction("slogin");
            }
            return View();
        }

        [HttpPost]
        public ActionResult ExamDashboard(string room)
        {
            List<tbl_category1> list = db.tbl_category1.ToList();
            foreach(var item in list)
            {
                if(item.cat_encrytped_string == room)
                {

                    List<tbl_question> li = db.tbl_question.Where(x => x.q_fk_catid == item.cat_id).ToList();
                    Queue<tbl_question> que = new Queue<tbl_question>();
                    foreach (tbl_question a in li)
                    {
                        que.Enqueue(a);
                    }
                    TempData["questions"] = que;
                    TempData["score"] = 0;
                    TempData["cat_id"] = item.cat_id;

                    TempData.Keep();
                    return RedirectToAction("StartQuizz");
                }
                else
                {
                    ViewBag.error = "Nije pronadjena soba za test";
                }
            }
            return View();
        }



     





        public ActionResult Dashboard()
        {

            if (Session["ad_id"] == null)
            {
                return RedirectToAction("tlogin");
            }
            return View();
        }
    

        [HttpGet]
        public ActionResult Add_Category()
        {

            if (Session["ad_id"] == null)
            {
                return RedirectToAction("Dashboard");
            }
            // Session["ad_id"] = 2;
            int ad_id = Convert.ToInt32(Session["ad_id"].ToString());
            List<tbl_category1> catli = db.tbl_category1.Where(x => x.cat_fk_ad_id == ad_id).OrderByDescending(x => x.cat_id).ToList();
            ViewData["list"] = catli;
            return View();
        }
        [HttpPost]

        public ActionResult Add_Category(tbl_category1 cat)
        {
            
            List<tbl_category1> catli = db.tbl_category1.OrderByDescending(x => x.cat_id).ToList();
            ViewData["list"] = catli;
            tbl_category1 c = new tbl_category1();


            Random r = new Random();


           
            c.car_name = cat.car_name;

            c.cat_encrytped_string = crypt.Encrypt(cat.car_name.Trim() + r.Next().ToString(), true);

            c.cat_fk_ad_id = Convert.ToInt32(Session["ad_id"].ToString());
           

            db.tbl_category1.Add(c);
            db.SaveChanges();
            return RedirectToAction("Add_Category");
           
        }



        public ActionResult Index()
        {

            if (Session["ad_id"] != null)
            {
                return RedirectToAction("Dashboard");
            }
            return View();
        }
        [HttpGet]
         public ActionResult AddQuestions()
        {


            int s_id = Convert.ToInt32(Session["ad_id"]);
            List<tbl_category1> li = db.tbl_category1.Where(x => x.cat_fk_ad_id == s_id).ToList();
            ViewBag.list = new SelectList(li, "cat_id", "car_name");
            return View();
        }
        [HttpPost]
        public ActionResult AddQuestions(tbl_question q)
        {


            int s_id = Convert.ToInt32(Session["ad_id"]);
            List<tbl_category1> li = db.tbl_category1.Where(x => x.cat_fk_ad_id == s_id).ToList();
            ViewBag.list = new SelectList(li, "cat_id", "car_name");

            tbl_question qa = new tbl_question();
            qa.q_text = q.q_text;
            qa.QA = q.QA;
            qa.QB = q.QB;
            qa.QC = q.QC;
            qa.QD = q.QD;

            qa.QCorrectAns = q.QCorrectAns;
            qa.q_fk_catid = q.q_fk_catid;


            db.tbl_question.Add(qa);
            db.SaveChanges();
            TempData["ms"] = "Uspesno ste dodali pitanje";
            TempData.Keep();

            return RedirectToAction("AddQuestions");
            
        }
        public ActionResult Izvestaj()
        {
            var rezultati = (from e in db.tbl_setExam
                             join s in db.students on e.exam_fk_stu equals s.std_id
                             
                             join c in db.tbl_category1 on e.exam_fk_catid equals c.cat_id
                             select new ExamReportViewModel
                             {
                                 Student = s.std_name,
                                 Ispit = c.car_name,
                                 Poeni = e.std_score,
                                 Datum = e.exam_date
                             }).ToList();

            return View(rezultati);
        }

        public ActionResult About()
        {
            ViewBag.Message = "Your application description page.";

            return View();
        }

        public ActionResult Contact()
        {
            ViewBag.Message = "Your contact page.";

            return View();
        }
        public ActionResult ViewResults(int examId)
        {
            // Uzmi sve odgovore studenta za dati ispit
            var answers = db.student_answer
                            .Where(sa => sa.sa_fk_exam == examId)
                            .Join(db.tbl_question, sa => sa.sa_fk_question, q => q.q_id, (sa, q) => new
                            {
                                Question = q.q_text,
                                CorrectAnswer = q.QCorrectAns,
                                SelectedAnswer = sa.sa_selected_ans
                            })
                            .ToList();

            // Kreiraj model za view
            List<AnswerResultViewModel> results = answers.Select(a => new AnswerResultViewModel
            {
                Question = a.Question,
                CorrectAnswer = a.CorrectAnswer,
                SelectedAnswer = a.SelectedAnswer,
                IsCorrect = a.CorrectAnswer == a.SelectedAnswer
            }).ToList();

            // Proveri da li su odgovori pronađeni
            if (!results.Any())
            {
                ViewBag.Message = "Nema odgovora za ovaj ispit.";
            }

            return View(results);
        }

        public ActionResult ViewTestHistory(int? page)
        {
            if (Session["ad_id"] == null)
            {
                return RedirectToAction("tlogin");
            }

            // Uzmi ID admina iz sesije
            int adminId = Convert.ToInt32(Session["ad_id"]);

            // Uzmi sve rezultate ispita koje je admin kreirao
            var results = (from e in db.tbl_setExam
                           join s in db.students on e.exam_fk_stu equals s.std_id
                           join c in db.tbl_category1 on e.exam_fk_catid equals c.cat_id
                           where c.cat_fk_ad_id == adminId // Filtriraj po adminu
                           select new
                           {
                               StudentName = s.std_name,
                               ExamName = c.car_name,
                               Score = e.std_score,
                               Date = e.exam_date,
                               ExamId = e.examId
                           }).ToList();

            // Pretvori u ViewModel
            var viewModel = results.Select(r => new ExamReportViewModel
            {
                Student = r.StudentName,
                Ispit = r.ExamName,
                Poeni = r.Score,
                Datum = r.Date,
                ExamId = r.ExamId
            }).ToList();

            // Paginacija
            int pageSize = 10; // Broj rezultata po stranici
            int pageNumber = (page ?? 1); // Trenutna stranica, podrazumevano 1 ako je null

            return View(viewModel.ToPagedList(pageNumber, pageSize));
        }


    }

}
