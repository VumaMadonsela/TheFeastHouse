using _2025Grp005.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Security;

namespace _2025Grp005.Controllers
{
    public class AccountController : Controller
    {
        // GET: Account
        Db db = new Db();
        // GET: User
        public ActionResult Index()
        {
            return RedirectToAction("Login");
        }


        [HttpGet]
        public ActionResult Createaccount()
        {
            return View();
        }


        public ActionResult Createaccount(Registervm model)
        {

            // check if passwords match
            if (model.Password != model.Confirmpassword)
            {
                ModelState.AddModelError("", "Your passwords do not match-");
                return View();
            }


            //check if that account exist in database to avoid dublication
            User us = db.Users.FirstOrDefault(x => x.Email == model.Email);

            if (!(us == null))
            {
                ModelState.AddModelError("", "We already have that account in our system, please login");
                return View();
            }


            //create new user account and assign user role 

            Userrole ur = new Userrole()
            {
                RoleId = 2,
            };

            db.Userroles.Add(ur);
            db.SaveChanges();

            int uid = ur.UserId;

            User u = new User()
            {
                Email = model.Email,
                Id = uid,
                Fullname = model.Fullname,
                Password = model.Password,
                Phone = model.Phone,
                Status = "Available",
                Type = "U"
            };

            db.Users.Add(u);
            db.SaveChanges();


            TempData["Success"] = "Account created successfull please login";

            return RedirectToAction("Login");

        }


        [HttpGet]
        public ActionResult Login()
        {

            //confirm user is not logged in
            string username = User.Identity.Name;
            if (!string.IsNullOrEmpty(username))
            {
                return RedirectToAction("MyProfile");

            }

            //return view
            return View();
        }

        // POST: account/Login
        [HttpPost]
        public ActionResult Login(Loginvm model)
        {
            //check model state
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            //check if user exists
            bool isValid = false;

            using (Db db = new Db())
            {
                if (db.Users.Any(x => x.Email.Equals(model.Email) && x.Password.Equals(model.Password)))
                {
                    isValid = true;

                }


                if (!isValid)
                {
                    ModelState.AddModelError("", "You have entered invalid information (password / email)");
                    return View(model);
                }

                else
                {

                    FormsAuthentication.SetAuthCookie(model.Email, model.Rememberme);
                    return Redirect(FormsAuthentication.GetRedirectUrl(model.Email, model.Rememberme));
                }
            }
        }


        //get user to logout
        [Authorize]
        public ActionResult Logout()
        {
            return Redirect("~/account/signout");
        }

        public ActionResult Signout()
        {
            FormsAuthentication.SignOut();
            return Redirect("~/account/login");
        }



        




        public ActionResult GetOrderAddress()
        {
            List<OrdersForUserVM> ordersForUser = new List<OrdersForUserVM>();
            ViewBag.Bal = "";
            //get user id
            Db db = new Db();



            var ad = db.Addresses.Where(x => x.Username == User.Identity.Name).FirstOrDefault();

            if (ad == null)
            {
                ViewBag.City = "";
                ViewBag.Address = "";
                ViewBag.Province = "";
                ViewBag.Zip = "";
                return View();
            }

            ViewBag.City = ad.City;
            ViewBag.Address = ad.Addres;
            ViewBag.Province = ad.Province;
            ViewBag.Zip = ad.Zip;




            return View();
        }



        [HttpPost]
        public ActionResult GetOrderAddress(Address model)
        {

            var ad = db.Addresses.Where(x => x.Username == User.Identity.Name).ToList();

            if (ad.Count() == 0)
            {
                Address add = new Address()
                {
                    Addres = model.Addres,
                    City = model.City,
                    Province = model.Province,
                    Zip = model.Zip,
                    Username = User.Identity.Name,
                };
                db.Addresses.Add(add);
                db.SaveChanges();
                return RedirectToAction("myprofile");
            }

            else
            {
                int adid = ad.FirstOrDefault().Id;

                Address addd = db.Addresses.Find(adid);
                addd.Addres = model.Addres;
                addd.City = model.City;
                addd.Province = model.Province;
                addd.Zip = model.Zip;
                db.SaveChanges();

                TempData["sucess"] = "Delivery addres updated";
                return RedirectToAction("MyProfile");

            }

        }







        // GET: account/user-profile
        [HttpGet]
        [Authorize]
        public ActionResult MyProfile()
        {

            //get username
            string username = User.Identity.Name;

            //declare model
            UserProfileVM model;

            using (Db db = new Db())
            {
                //get user
                User dto = db.Users.FirstOrDefault(x => x.Email == username);

                //build model
                model = new UserProfileVM(dto);

            }
            //return view with model
            return View(model);
        }



        // Post: account/user-profile
        [HttpPost]
        [Authorize]
        public ActionResult MyProfile(UserProfileVM model)
        {
            //check model state
            if (!ModelState.IsValid)
            {
                return View("myprofile", model);
            }

            //check if password match if need be
            if (!string.IsNullOrWhiteSpace(model.Password))
            {
                if (!model.Password.Equals(model.ConfirmPassword))
                {
                    ModelState.AddModelError("", "Password Does not Match");
                    return View(model);
                }

            }
            using (Db db = new Db())
            {
                //get username
                string username = User.Identity.Name;
                //make sure username is unique
                if (db.Users.Where(x => x.Id != model.Id).Any(x => x.Email == username))
                {
                    ModelState.AddModelError("", "Username" + model.Username + "Already Exist");
                    model.Username = "";
                    return View("myprofile", model);
                }
                //Edit DTO
                User dto = db.Users.Find(model.Id);

                dto.Fullname = model.FirstName;
                dto.Email = model.EmailAddress;
                if (!string.IsNullOrWhiteSpace(model.Password))
                {
                    dto.Password = model.Password;
                }

                //Save
                db.SaveChanges();

            }
            //Set Temp Message
            TempData["Success Message"] = "You have edit your profile";
            //redirect
            return Redirect("~/account/myprofile");

        }




        [Authorize]

        public ActionResult Orders()
        {
            //Intialize List Of OrdersForUserVM
            List<OrdersForUserVM> ordersForUser = new List<OrdersForUserVM>();

            using (Db db = new Db())
            {
                //get user id
                User user = db.Users.Where(x => x.Email == User.Identity.Name).FirstOrDefault();
                int userId = user.Id;
                //Intialize List Of OrderVM
                List<OrderVM> orders = db.Orders.Where(x => x.UserId == userId && ((x.Statusnum != 1 && x.Ordertypenum == 1) || (x.Ordertypenum == 2))).ToArray().Select(x => new OrderVM(x)).ToList();

                //loop through List Of OrderVM
                foreach (var order in orders)
                {
                    //Intialize Product Dictionary
                    Dictionary<string, int> productsAndQty = new Dictionary<string, int>();
                    //declare total
                    int total = 0;
                    //Intialize List Of OrderDetailsDTO
                    List<OrderDetails> orderDetailsDTO = db.OrderDetails.Where(x => x.OrderId == order.OrderId).ToList();
                    //loop through List Of OrderDetailsDTO
                    foreach (var orderDetails in orderDetailsDTO)
                    {

                        string productName = "";


                        if (orderDetails.Product2Id == 0)
                        {

                            //Get The Product
                            Product product = db.Products.Where(x => x.Id == orderDetails.ProductId).FirstOrDefault();
                            //Get The Product Price
                            int price = product.Price;
                            //Get The Product Name
                            productName = product.Name;
                            //Add to Product dictionary
                            productsAndQty.Add(productName, orderDetails.Quantity);
                            //Get Total
                            total += price;
                        }


                        else
                        {
                            Partrequest rq = db.Partrequests.Find(orderDetails.Product2Id);


                            int price = rq.Price;
                            //Get The Product Name
                            productName = rq.Partnumber;
                            //Add to Product dictionary
                            productsAndQty.Add(productName, orderDetails.Quantity);
                            //Get Total
                            total += price;
                        }



                    }
                    //Add to ordersforuserVM List
                    ordersForUser.Add(new OrdersForUserVM()
                    {
                        OrderNumber = order.OrderId,
                        Total = order.TotalPrice,
                        ProductsAndQty = productsAndQty,
                        CreatedAt = order.CreatedAt,
                        Destination = order.Destination,
                        Product2Id = orderDetailsDTO.FirstOrDefault().Product2Id,
                        DeliveryFee = order.DeliveryFee,
                        Tems = order.Tems,
                        Ordertypenum = order.Ordertypenum,
                        Counter = order.Counter,
                    });
                }

            }

            //Return View With List Of OrdersForUserVM

            return View(ordersForUser);
        }


        public ActionResult Track(int id)
        {
            Order ord = db.Orders.Find(id);

            var del = db.Deliveries.Where(x => x.OrderId == ord.OrderId).FirstOrDefault();
            int did = 0;
            if (del != null)
            {
                did = del.Id;
                var dell = db.Deliveries.Find(did);
                ViewBag.D = dell.PickUpTime;

                return View(ord);
            }

            return View(ord);
        }


    }
}