using _2025Grp005.Models;
using iTextSharp.text;
using iTextSharp.text.pdf;
using Newtonsoft.Json;
// using QRCoder;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Net.Mail;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.Helpers;
using System.Web.Mvc;
using Image = iTextSharp.text.Image;

namespace _2025Grp005.Areas.Admin.Controllers
{
    public class AdminController : Controller
    {
        Db db = new Db();
        

        
        // GET: Admin/Admin
        public ActionResult Index()
        {
            return View();
        }


        public ActionResult AddCategories()
        {
            return View();
        }

        [HttpPost]
        public ActionResult AddCategories(Category model)
        {

            Category c = new Category()
            {
                Name = model.Name,
            };
            db.Categories.Add(c);
            db.SaveChanges();

            return RedirectToAction("AddCategories");
        }


        public ActionResult Categories()
        {
            var c = db.Categories.ToList();
            return View(c);
        }


        [Authorize(Roles = "Admin")]
        [HttpGet]
        public ActionResult AddProduct()
        {

            //Intialize Model
            Product model = new Product();
            //Add Select List Of Categories to Model
            using (Db db = new Db())
            {
                model.Categories = new SelectList(db.Categories.ToList(), "Id", "Name");
            }

            //Return view With Model
            return View(model);
        }



        [Authorize(Roles = "Admin")]
        //POST: Admin/shop/AddProduct
        [HttpPost]
        public ActionResult AddProduct(Product model, HttpPostedFileBase file)
        {
            //check model state
            if (!ModelState.IsValid)
            {
                using (Db db = new Db())
                {

                    model.Categories = new SelectList(db.Categories.ToList(), "Id", "Name");
                    return View(model);
                }

            }
            //make sure product name is unique
            using (Db db = new Db())
            {
                if (db.Products.Any(x => x.Name == model.Name))
                {
                    model.Categories = new SelectList(db.Categories.ToList(), "Id", "Name");
                    TempData["Error"] = "Item already exist";
                    ModelState.AddModelError("", "Spare alredy exists!");
                    return View(model);
                }

            }
            //declare product id


            var originalDirectory1 = new DirectoryInfo(string.Format("{0}Images\\Verify", Server.MapPath(@"\")));
            var pathString11 = Path.Combine(originalDirectory1.ToString(), "Test");



            if (!Directory.Exists(pathString11))
            {
                Directory.CreateDirectory(pathString11);
            }


            int id;
            //initilize and save productDTO
            using (Db db = new Db())
            {
                Product product = new Product();
                product.Name = model.Name;
                product.Description = model.Description;
                product.Price = model.Price;
                product.CategoryId = model.CategoryId;
                product.Quantity = model.Quantity;



                Category catDTO = db.Categories.FirstOrDefault(x => x.Id == model.CategoryId);

                db.Products.Add(product);
                db.SaveChanges();

                //Get the id
                id = product.Id;
            }

            //set tempdata messsage
            TempData["Success"] = "item added successfuly!";

            #region Upload Image

            //create necessary directories
            var originalDirectory = new DirectoryInfo(string.Format("{0}Images\\Uploads", Server.MapPath(@"\")));
            var pathString1 = Path.Combine(originalDirectory.ToString(), "Products");
            var pathString2 = Path.Combine(originalDirectory.ToString(), "Products\\" + id.ToString());
            var pathString3 = Path.Combine(originalDirectory.ToString(), "Products\\" + id.ToString() + "\\Thumbs");
            var pathString4 = Path.Combine(originalDirectory.ToString(), "Products\\" + id.ToString() + "\\Gallery");
            var pathString5 = Path.Combine(originalDirectory.ToString(), "Products\\" + id.ToString() + "\\Gallery\\Thumbs");

            if (!Directory.Exists(pathString1))
            {
                Directory.CreateDirectory(pathString1);
            }

            if (!Directory.Exists(pathString2))
            {
                Directory.CreateDirectory(pathString2);
            }
            if (!Directory.Exists(pathString3))
            {
                Directory.CreateDirectory(pathString3);
            }
            if (!Directory.Exists(pathString4))
            {
                Directory.CreateDirectory(pathString4);
            }
            if (!Directory.Exists(pathString5))
            {
                Directory.CreateDirectory(pathString5);
            }

            //check if a file was  uploaded
            if (file != null && file.ContentLength > 0)
            {
                //get file extension
                string ext = file.ContentType.ToLower();
                //verify extension
                if (ext != "image/jpg" &&
                    ext != "image/jpeg" &&
                    ext != "image/pjpeg" &&
                    ext != "image/gif" &&
                    ext != "image/x-png" &&
                    ext != "image/png")
                {
                    using (Db db = new Db())
                    {

                        model.Categories = new SelectList(db.Categories.ToList(), "Id", "Name");
                        ModelState.AddModelError("", "Wrong Image Extension !");
                        return View(model);


                    }
                }
                //initilize image name
                string imageName = file.FileName;
                //save mage name to DTO
                using (Db db = new Db())
                {
                    Product dto = db.Products.Find(id);
                    dto.Image = imageName;
                    db.SaveChanges();
                }
                //set orignial and thumb image path
                var path = string.Format("{0}\\{1}", pathString2, imageName);
                var path2 = string.Format("{0}\\{1}", pathString3, imageName);

                //save original image
                file.SaveAs(path);
                //create and save thumb
                WebImage img = new WebImage(file.InputStream);
                img.Resize(200, 200);
                img.Save(path2);
            }
            #endregion

            //Redirect
            return RedirectToAction("AddProduct");
        }



        public ActionResult ProductDetails(int? id)
        {

            Product model;
            using (Db db = new Db())
            {
                model = db.Products.FirstOrDefault(x => x.Id == id);
            }

            return View("ProductDetails", model);
        }



      


        public ActionResult Products()
        {
            var ps = db.Products.ToList();
            return View(ps);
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
                List<OrderVM> orders = db.Orders.Where(x => x.Statusnum == 2).ToArray().Select(x => new OrderVM(x)).ToList();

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

                    });
                }

            }


            return View(ordersForUser);
        }



        public ActionResult ProcessedOrders()
        {
            //Intialize List Of OrdersForUserVM
            List<OrdersForUserVM> ordersForUser = new List<OrdersForUserVM>();

            using (Db db = new Db())
            {
                //get user id
                User user = db.Users.Where(x => x.Email == User.Identity.Name).FirstOrDefault();
                int userId = user.Id;
                //Intialize List Of OrderVM
                List<OrderVM> orders = db.Orders.Where(x => x.Statusnum <= 5).ToArray().Select(x => new OrderVM(x)).ToList();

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

                    });
                }

            }

            //Return View With List Of OrdersForUserVM

            return View(ordersForUser);
        }

        
        public ActionResult Drivers()
        {
            List<User> drivers = new List<User>();

            var userroles = db.Userroles.Where(x => x.RoleId == 3).ToList();
            foreach (var item in userroles)
            {
                var driver = db.Users.Where(x => x.Id == item.UserId).ToList();
                foreach (var row in driver)
                {
                    drivers.Add(new User()
                    {
                        Fullname = row.Fullname,
                        Email = row.Email,
                        Password = row.Password,
                        Phone = row.Phone,
                    });
                }

            }

            return View(drivers);
        }



        [HttpGet]
        public ActionResult Adddriver()
        {
            return View();
        }





        [HttpPost]
        public ActionResult Adddriver(Registervm model, string reg)
        {

            if (!ModelState.IsValid)
            {
                return View("Adddriver", model);
            }
            //check if password match
            if (!model.Password.Equals(model.Confirmpassword))
            {
                ModelState.AddModelError("", "Password Does not Match");
                return View("Adddriver", model);
            }

            int idd;

            //make sure username is unique
            if (db.Users.Any(x => x.Email.Equals(model.Email)))
            {
                ModelState.AddModelError("", "Please provide a valid Email address");
                model.Email = "";
                return View("Adddriver", model);
            }


            Userrole userRolesDTO = new Userrole()
            {
                RoleId = 3

            };

            db.Userroles.Add(userRolesDTO);
            db.SaveChanges();

            int id = userRolesDTO.UserId;
            idd = id;


            //create userDTO
            User userDTO = new User()
            {
                Id = id,
                Fullname = model.Fullname,
                Email = model.Email,
                Password = model.Password,
                Phone = model.Phone,
                Status = "VERIFIED",

            };
            //Add The DTO
            db.Users.Add(userDTO);
            //Save
            db.SaveChanges();

            Vehicle veh = new Vehicle()
            {
                DriverEmail = model.Email,
                NumberPlate = reg,
                Status = "AVAILABLE"
            };
            db.Vehicles.Add(veh);
            db.SaveChanges();


            TempData["Success"] = "Driver added!";

            return RedirectToAction("Adddriver");
        }






        public ActionResult AssessorDetails(string Email)
        {

            User us = db.Users.FirstOrDefault(x => x.Email == Email);


            return View(us);
        }




        [HttpGet]
        public ActionResult AddDelivery(int? id)
        {
            ViewBag.OrderId = new SelectList(from n in db.Orders
                                             where n.OrderId == id
                                             select n.OrderId);

            ViewBag.Destination = new SelectList(from n in db.Orders
                                                 where n.OrderId == id
                                                 select n.Destination);

            ViewBag.PickUpAddress = new SelectList(from n in db.Orders
                                                   where n.OrderId == id
                                                   select n.Destination);


            ViewBag.DriverName = new SelectList(from n in db.Users
                                                join i in db.Userroles
                                                on n.Id equals i.UserId
                                                where i.RoleId == 3
                                                select n.Email);


            return View();
        }


        [HttpPost]
        public ActionResult AddDelivery([Bind(Include = "Id,OrderId,OrderDetailsId,Controller,DriverName,Destination,PickUpAddress")] Delivery tripDTO, int? id, DateTime PickUpTime)
        {
            if (ModelState.IsValid)
            {

                var pro = db.Orders.FirstOrDefault(x => x.OrderId == id);

                int pec = pro.OrderId;
                string Dest = pro.Destination;

                tripDTO.Destination = Dest;
                tripDTO.PickUpAddress = "";
                tripDTO.OrderId = pec;
                tripDTO.PickUpTime = PickUpTime;
                tripDTO.VehicleId = db.Vehicles.Where(x => x.DriverEmail == tripDTO.DriverName).FirstOrDefault().Id;
                tripDTO.Date = DateTime.UtcNow.AddHours(2);
                tripDTO.DriverId = db.Users.Where(x => x.Email == tripDTO.DriverName).FirstOrDefault().Id;

                db.Deliveries.Add(tripDTO);
                db.SaveChanges();

                Order o = db.Orders.Find(pec);
                o.DeliveryId = tripDTO.Id;
                db.SaveChanges();


                string _sender = "zuzokuhlembhele1@gmail.com";
                string _password = "vyaomayninzrmxej";

                string recipient = tripDTO.DriverName;
                SmtpClient client = new SmtpClient("smtp.gmail.com");

                client.Port = 587;
                client.DeliveryMethod = SmtpDeliveryMethod.Network;
                client.UseDefaultCredentials = false;
                System.Net.NetworkCredential credentials =
                new System.Net.NetworkCredential(_sender, _password);
                client.EnableSsl = true;
                client.Credentials = credentials;
                try
                {
                    var mail = new MailMessage(_sender.Trim(), recipient.Trim());
                    mail.Subject = "NEW DELIVERY ASIGNED TO YOU";
                    mail.Body = "<HTML><BODY><p>PLEASE NOTE: NEW Delivery</p><br><br>" + "<div align='center'>DELIVERY DETAILS<br />From:" + tripDTO.PickUpAddress + "<br />To:" + tripDTO.Destination + "<br />DATE and TIME: " + tripDTO.PickUpTime + "<br/> <h2>PLEASE APPROVE ALLOCATION IF YOU ARE AVAILABLE FOR THIS DELIVERY</h2><br/><a href='https://2022grp13.azurewebsites.net/admin/admin/Approoveallocation?id=" + tripDTO.Id + "' class='btn btn-success'>APPROVE ALLOCATION</a><br/> <a href='https://2022grp13.azurewebsites.net/admin/admin/rejectallocation?id=" + tripDTO.Id + "'>REJECT ALLOCATION</a> </ div > " + " <br></BODY></HTML>";
                    mail.IsBodyHtml = true;
                    // client.Send(mail);
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                    throw ex;
                }

            }


            ViewBag.DriverName = new SelectList(from n in db.Users
                                                join i in db.Userroles
                                                on n.Id equals i.UserId
                                                where i.RoleId == 3
                                                select n.Email);


            TempData["Success"] = "Delivery created & driver Notified";

            return RedirectToAction("Deliveries");

        }



        public ActionResult Deliveries()
        {
            return View(db.Deliveries.ToList());
        }


        public ActionResult Serviceratings()
        {
            var c = db.Serviceratings.ToList().OrderByDescending(x => x.Date);
            return View(c);
        }

        public ActionResult RatingOverview()
        {
            var sr = db.Ratingoverviews.ToList();

            List<RatingOverView> dataPoints = new List<RatingOverView>();

            foreach(var item in sr)
            {
                dataPoints.Add(new RatingOverView(item.Servicename,item.Ratingscore));

            }

            ViewBag.DataPoints = JsonConvert.SerializeObject(dataPoints);

            return View();

        }



        public ActionResult AddSupplier()
        {
            return View();
        }

        [HttpPost]
        public ActionResult AddSupplier(Supplier model)
        {

            Supplier s = new Supplier()
            {
                Email = model.Email,
                Address = model.Address,
                IsActive = true,
                Name = model.Name,
                PhoneNumber = model.PhoneNumber,
            };
            db.Suppliers.Add(s);
            db.SaveChanges();

            return View();
        }


        public ActionResult Suppliers()
        {
            var s = db.Suppliers.ToList();
            return View(s);
        }



        public ActionResult AddIngredient()
        {
            Ingredient i = new Ingredient();
            i.Suppliers = new SelectList(db.Suppliers.ToList(), "Id", "Name");
            return View(i);
        }

        [HttpPost]
        public ActionResult AddIngredient(Ingredient model)
        {

            // Temporarily commenting out QR code generation due to BouncyCastle dependency issue
            // QRCodeGenerator ObjQr = new QRCodeGenerator();
            // QRCodeData qrCodeData = ObjQr.CreateQrCode(model.Barcode, QRCodeGenerator.ECCLevel.Q);
            // Bitmap bitMap = new QRCode(qrCodeData).GetGraphic(20);
            
            // Create a simple placeholder for now
            Bitmap bitMap = new Bitmap(100, 100);

            using (MemoryStream ms = new MemoryStream())

            {

                                    bitMap.Save(ms, ImageFormat.Png);

                byte[] byteImage = ms.ToArray();

                var originalDirectory = new DirectoryInfo(string.Format("{0}Images\\Uploads", Server.MapPath(@"\")));
                string pathString = Path.Combine(originalDirectory.ToString(), "BarCodes");

                if (!Directory.Exists(pathString))
                {
                    Directory.CreateDirectory(pathString);

                }

                ViewBag.Url = "data:image/png;base64," + Convert.ToBase64String(byteImage);
                bitMap.Save(Server.MapPath("~/images/Uploads/BarCodes/" + model.Barcode + ".png"), ImageFormat.Png);
            }

            Ingredient i = new Ingredient()
            {
                Barcode = model.Barcode,
                Description = model.Description,
                Name = model.Name,
                Quantity = model.Quantity,
                SupplierId = model.SupplierId,
                BarcodeImage = model.Barcode + ".png",
                Price = model.Price
            };
            db.Ingredients.Add(i);
            db.SaveChanges();

            Ingredient ii = new Ingredient();
            i.Suppliers = new SelectList(db.Suppliers.ToList(), "Id", "Name");
            return View(i);
        }


        public ActionResult UpdateIngredientinfo(int id)
        {
            Ingredient i = db.Ingredients.Find(id);
            i.Suppliers = new SelectList(db.Suppliers.ToList(), "Id", "Name");
            return View(i);
        }

        [HttpPost]
        public ActionResult UpdateIngredientinfo(int id, Ingredient model)
        {
            Ingredient i = db.Ingredients.Find(id);
            i.Price = model.Price;
            i.SupplierId = model.SupplierId;
            i.Name = model.Name;
            i.Quantity = model.Quantity;
            i.Description = model.Description;
            db.SaveChanges();
            

            return RedirectToAction("AddIngredient");
        }


        public ActionResult Ingredients()
        {
            var i = db.Ingredients.ToList();
            return View(i);
        }

        public ActionResult ProductIgredients(int? id)
        {
            var pi = db.ProductIngredients.Where(x => x.ProductId == id).ToList().OrderByDescending(x => x.isActive);

            return View(pi);
        }

        public ActionResult ActivateDeactivateIngredient(int? ingrid)
        {
            ProductIngredient pi = db.ProductIngredients.Find(ingrid);
            pi.isActive = pi.isActive == false ? true : false;
            db.SaveChanges();

            return Redirect($"/admin/admin/ProductDetails?id={pi.ProductId}");
        }

        public ActionResult IsIngredientOptional(int? ingrid)
        {
            ProductIngredient pi = db.ProductIngredients.Find(ingrid);
            pi.isOptional = pi.isActive == false ? true : false;
            db.SaveChanges();

            return Redirect($"/admin/admin/ProductDetails?id={pi.ProductId}");
        }



        public ActionResult AddproductIngredient(int id, int ingrid)
        {
            ProductIngredient pi = new ProductIngredient()
            {
                ProductId = id,
                IngredientId = ingrid,
                isActive = true,
            };
            db.ProductIngredients.Add(pi);
            db.SaveChanges();

            return Redirect($"/admin/admin/ProductDetails?id={pi.ProductId}");

        }

        public ActionResult NewIngredients(int id)
        {
            List<Ingredient> i = new List<Ingredient>();

            var alli = db.Ingredients.ToList();

            foreach(var item in alli)
            {
                Ingredient im = db.Ingredients.Find(item.Id);
                if (!db.ProductIngredients.Any(x => x.ProductId == id && x.IngredientId == item.Id))
                {
                    i.Add(im);
                }
            }
            ViewBag.Pid = id;

            return View(i);
        }


        public ActionResult ManegeOneItemIngredient()
        {
            return View();
        }



        public ActionResult Neweventbookings()
        {
            var nevb = db.EventBookings.Where(x => x.Statusnum > 2 || x.Statusnum < 0).ToList();
            return View(nevb);
        }

        public ActionResult Neweventbookingdetails(int evid)
        {
            EventBooking eb = db.EventBookings.Find(evid);
            return View(eb);
        }


        public ActionResult EventManu(int evid)
        {
            var evs = db.EventMenus.Where(x => x.EventId == evid).ToList();
            return View(evs);
        }



        public ActionResult EventIngredients(int evid)
        {

            EventBooking evd = db.EventBookings.Find(evid);

             
            List<EventIngr> pr = new List<EventIngr>();

            var evs = db.EventMenus.Where(x => x.EventId == evid).ToList();

            foreach(var item in evs)
            {
                var pis = db.ProductIngredients.Where(x => x.ProductId == item.ProductId).ToList();

                foreach(var itemm in pis)
                {
                    ProductIngredient pi = db.ProductIngredients.Find(itemm.Id);

                    if (pr.FirstOrDefault(x => x.productingrid == pi.Id) != null)
                    {
                        pr.FirstOrDefault(x => x.productingrid == pi.Id).quantity = pr.FirstOrDefault(x => x.productingrid == pi.Id).quantity + item.Qty;
                    }
                    else
                    {
                        pr.Add(new EventIngr
                        {
                            productingrid = pi.Id,
                            quantity = item.Qty
                        });
                    }
                }
               
            }

            ViewBag.Statusnum = evd.Statusnum;

            return View(pr);
        }


        public ActionResult Approvebooking(int evid,EventBooking model)
        {
            model  =db.EventBookings.Find(evid);
            return View(model);
        }



        [HttpPost]
        public ActionResult Approvebooking(EventBooking model, string signature)
        {

            var tm = model.End - model.Eventdatetime;

            model = db.EventBookings.Find(model.Id);
            model.ApprovalSignature = signature;
            model.Trackingstatus = "Approved";
            model.Statusnum = 4;
            model.BookingFee = model.NumberofGuests * 10  + ( tm.Hours * 10);
            model.EventCost = model.MenuCost + model.NumberofGuests * 10 + (tm.Hours * 10);
            db.SaveChanges();
            return Redirect($"/Admin/Admin/EventCostSummary?evid={model.Id}");
        }


        public ActionResult EventCostSummary(int evid)
        {
            EventBooking eb = db.EventBookings.Find(evid);

            return View(eb);
        }



        public ActionResult AutoAssignWaitresses(int evid)
        {

            EventBooking evb = db.EventBookings.Find(evid);

            List<Waitressprofile> wp = new List<Waitressprofile>();

            var allb = db.EventWaitresses.Where(x =>   x.EventBooking.Eventdatetime > evb.Eventdatetime && x.EventBooking.End > evb.Eventdatetime);

            foreach (var item in allb)
            {
                Waitressprofile wpd = db.Waitressprofiles.Find(item.WaitressId);

                if (!wp.Any(x => x.Id == wpd.Id))
                {
                    wp.Add(wpd);
                }

            }


            List<Waitressprofile> wnot = db.Waitressprofiles.ToList();
            foreach(var item in wp)
            {
                Waitressprofile wpd = db.Waitressprofiles.Find(item.Id);
                wnot.Remove(wpd);
            }

            foreach (var item in wnot)
            {
                EventWaitress ew = new EventWaitress()
                {
                    EventId = evid,
                    WaitressId = item.Id
                };
                db.EventWaitresses.Add(ew);
                db.SaveChanges();

            }


            return Redirect($"/admin/admin/EventWaitresses?evid={evid}");
        }


        public ActionResult EventWaitresses(int evid)
        {
            var evw = db.EventWaitresses.Where(x => x.EventId == evid);

            return View(evw);
        }



        public ActionResult AddWaitress()
        {
            return View();
        }

        [HttpPost]
        public ActionResult AddWaitress(Waitressprofile model, HttpPostedFileBase file, string accountPassword)
        {
            // Check for duplicate email in Waitressprofiles
            if (db.Waitressprofiles.Any(x => x.Email == model.Email))
            {
                ModelState.AddModelError("Email", "A waitress with this email address already exists.");
                return View(model);
            }

            // Check for duplicate email in Users table
            if (db.Users.Any(x => x.Email == model.Email))
            {
                ModelState.AddModelError("Email", "A user with this email address already exists in the system.");
                return View(model);
            }

            // Check if file is provided
            if (file == null || file.ContentLength == 0)
            {
                ModelState.AddModelError("", "Please select an image file.");
                return View(model);
            }

            // Validate model state
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            Waitressprofile wp = new Waitressprofile
            {
                Name = model.Name,
                Numberoforders = 0,
                Ratting = 0,
                Surname = model.Surname,
                Email = model.Email,
                Img = file.FileName,
                Language = model.Language
            };

            try
            {
                db.Waitressprofiles.Add(wp);
                db.SaveChanges();

                // Create User account for the waitress
                // First create the User role entry
                Userrole waitressUserRole = new Userrole()
                {
                    RoleId = 5 // Waiter role ID
                };
                db.Userroles.Add(waitressUserRole);
                db.SaveChanges();

                // Get the generated UserId
                int waitressUserId = waitressUserRole.UserId;

                // Create User account with default password
                User waitressUser = new User()
                {
                    Id = waitressUserId,
                    Fullname = model.Name + " " + model.Surname,
                    Email = model.Email,
                    Password = "Waitress@123", // Default password
                    Phone = "", // Can be added later if needed
                    Status = "Available",
                    Type = "W", // Waitress type
                    isBooked = false
                };
                db.Users.Add(waitressUser);
                db.SaveChanges();
            }
            catch (Exception ex)
            {
                // If user creation fails, try to clean up the waitress profile
                var createdWaitress = db.Waitressprofiles.FirstOrDefault(x => x.Email == model.Email);
                if (createdWaitress != null)
                {
                    db.Waitressprofiles.Remove(createdWaitress);
                    db.SaveChanges();
                }
                
                ModelState.AddModelError("", "An error occurred while creating the user account. Please try again.");
                return View(model);
            }

            var originalDirectory1 = new DirectoryInfo(string.Format("{0}Images\\Uploads", Server.MapPath(@"\")));
            var pathString11 = Path.Combine(originalDirectory1.ToString(), "Test");



            if (!Directory.Exists(pathString11))
            {
                Directory.CreateDirectory(pathString11);
            }


            int id = wp.Id;
          
            #region Upload Image

            //create necessary directories
            var originalDirectory = new DirectoryInfo(string.Format("{0}Images\\Uploads", Server.MapPath(@"\")));
            var pathString1 = Path.Combine(originalDirectory.ToString(), "waitresses");
            var pathString2 = Path.Combine(originalDirectory.ToString(), "waitresses\\" + id.ToString());
            

            if (!Directory.Exists(pathString1))
            {
                Directory.CreateDirectory(pathString1);
            }

            if (!Directory.Exists(pathString2))
            {
                Directory.CreateDirectory(pathString2);
            }
          

            //check if a file was  uploaded
            if (file != null && file.ContentLength > 0)
            {
                //get file extension
                string ext = file.ContentType.ToLower();
                //verify extension
                if (ext != "image/jpg" &&
                    ext != "image/jpeg" &&
                    ext != "image/pjpeg" &&
                    ext != "image/gif" &&
                    ext != "image/x-png" &&
                    ext != "image/png")
                {
                    using (Db db = new Db())
                    {

                        ModelState.AddModelError("", "Wrong Image Extension !");
                        return View(model);


                    }
                }
                //initilize image name
                string imageName = file.FileName;
              
                var path = string.Format("{0}\\{1}", pathString2, imageName);
               
                //save original image
                file.SaveAs(path);
              
            }
            #endregion
            
            // Set success message with login credentials
            TempData["Success"] = $"Waitress {model.Name} {model.Surname} has been added successfully! Login credentials: Email: {model.Email}, Password: {(string.IsNullOrWhiteSpace(accountPassword) ? "Waitress@123" : accountPassword)}";
            
            return RedirectToAction("AllWaitreses");
        }


        public ActionResult AllWaitreses()
        {
            var w = db.Waitressprofiles.ToList();

            return View(w);
        }

        [HttpGet]
        public ActionResult EditWaitress(int id)
        {
            var waitress = db.Waitressprofiles.Find(id);
            if (waitress == null)
            {
                return HttpNotFound();
            }
            return View(waitress);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult EditWaitress(int id, Waitressprofile model, HttpPostedFileBase file, string accountPassword)
        {
            var waitress = db.Waitressprofiles.Find(id);
            if (waitress == null)
            {
                return HttpNotFound();
            }

            // Prevent duplicate email on change
            if (!string.Equals(model.Email, waitress.Email, StringComparison.OrdinalIgnoreCase))
            {
                if (db.Waitressprofiles.Any(x => x.Email == model.Email))
                {
                    ModelState.AddModelError("Email", "A waitress with this email address already exists.");
                }
                if (db.Users.Any(x => x.Email == model.Email))
                {
                    ModelState.AddModelError("Email", "A user with this email address already exists in the system.");
                }
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            waitress.Name = model.Name;
            waitress.Surname = model.Surname;
            waitress.Email = model.Email;
            waitress.Language = model.Language;

            // Optional image update
            if (file != null && file.ContentLength > 0)
            {
                string ext = file.ContentType.ToLower();
                if (ext != "image/jpg" && ext != "image/jpeg" && ext != "image/pjpeg" && ext != "image/gif" && ext != "image/x-png" && ext != "image/png")
                {
                    ModelState.AddModelError("", "Wrong Image Extension !");
                    return View(model);
                }

                var originalDirectory = new DirectoryInfo(string.Format("{0}Images\\Uploads", Server.MapPath(@"\")));
                var pathString2 = Path.Combine(originalDirectory.ToString(), "waitresses\\" + id.ToString());
                if (!Directory.Exists(pathString2)) Directory.CreateDirectory(pathString2);
                string imageName = file.FileName;
                var path = string.Format("{0}\\{1}", pathString2, imageName);
                file.SaveAs(path);
                waitress.Img = imageName;
            }

            // Sync user account if exists
            var user = db.Users.FirstOrDefault(x => x.Email == waitress.Email || x.Email == model.Email);
            if (user != null)
            {
                user.Fullname = model.Name + " " + model.Surname;
                user.Email = model.Email;
                if (!string.IsNullOrWhiteSpace(accountPassword))
                {
                    user.Password = accountPassword;
                }
            }

            db.SaveChanges();
            TempData["Success"] = "Waitress details updated.";
            return RedirectToAction("AllWaitreses");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteWaitress(int id)
        {
            var waitress = db.Waitressprofiles.Find(id);
            if (waitress == null)
            {
                TempData["Error"] = "Waitress not found.";
                return RedirectToAction("AllWaitreses");
            }

            // Remove related event links
            var eventLinks = db.EventWaitresses.Where(x => x.WaitressId == id).ToList();
            foreach (var link in eventLinks) db.EventWaitresses.Remove(link);

            // Remove associated user and role if present
            var user = db.Users.FirstOrDefault(x => x.Email == waitress.Email);
            if (user != null)
            {
                var roles = db.Userroles.Where(r => r.UserId == user.Id).ToList();
                foreach (var r in roles) db.Userroles.Remove(r);
                db.Users.Remove(user);
            }

            // Delete image directory (best-effort)
            try
            {
                var baseDir = new DirectoryInfo(string.Format("{0}Images\\Uploads", Server.MapPath(@"\")));
                var dir = Path.Combine(baseDir.ToString(), "waitresses\\" + id.ToString());
                if (Directory.Exists(dir)) Directory.Delete(dir, true);
            }
            catch { }

            db.Waitressprofiles.Remove(waitress);
            db.SaveChanges();

            TempData["Success"] = "Waitress deleted.";
            return RedirectToAction("AllWaitreses");
        }

        public ActionResult Waitreses(int evid)
        {
            var w = db.Waitressprofiles.ToList();

            List<Waitressprofile> wp = new List<Waitressprofile>();


            foreach (var item in w)
            {
                if (!db.EventWaitresses.Any(x => x.EventId == evid && x.WaitressId == item.Id))
                {
                    Waitressprofile dwp = db.Waitressprofiles.Find(item.Id);

                    wp.Add(dwp);
                }
            }

            return View(wp);
        }


        public ActionResult Assignwaitress(int evid)
        {
            ViewBag.evid = evid;
            return View();
        }

        public ActionResult Waitressevents(int wid)
        {
            var we = db.EventWaitresses.Where(x => x.WaitressId == wid).ToList();
            
            return View(we);
        }



        public ActionResult EventWaitress(int evid)
        {
            var ew = db.EventWaitresses.Where(x => x.EventId == evid).ToList();

            return View(ew);
        }

        public ActionResult SaveWaitressassign(int wid, int evid)
        {
            EventWaitress ew = new EventWaitress()
            {
                EventId = evid,
                WaitressId = wid,

            };
            db.EventWaitresses.Add(ew);
            db.SaveChanges();

            return Redirect($"/admin/admin/Assignwaitress?evid={evid}");
        }
        
        public ActionResult Roater()
        {
            return View();
        }


        // Action to fix missing user accounts for waitresses and add sample Zulu waitresses
        public ActionResult FixWaitressUsers()
        {
            try
            {
                int createdUsers = 0;
                int createdWaitresses = 0;
                
                // Sample Zulu waitresses data
                var sampleWaitresses = new[]
                {
                    new { Name = "Nomsa", Surname = "Mthembu", Email = "nomsa.mthembu@restaurant.com", Language = "Zulu" },
                    new { Name = "Thandi", Surname = "Ndlovu", Email = "thandi.ndlovu@restaurant.com", Language = "Zulu" },
                    new { Name = "Sipho", Surname = "Dlamini", Email = "sipho.dlamini@restaurant.com", Language = "Zulu" },
                    new { Name = "Zanele", Surname = "Mbeki", Email = "zanele.mbeki@restaurant.com", Language = "Zulu" },
                    new { Name = "Mandla", Surname = "Khumalo", Email = "mandla.khumalo@restaurant.com", Language = "Zulu" },
                    new { Name = "Nokuthula", Surname = "Zulu", Email = "nokuthula.zulu@restaurant.com", Language = "Zulu" },
                    new { Name = "Bongani", Surname = "Mkhize", Email = "bongani.mkhize@restaurant.com", Language = "Zulu" },
                    new { Name = "Lindiwe", Surname = "Ngcobo", Email = "lindiwe.ngcobo@restaurant.com", Language = "Zulu" }
                };
                
                // First, create sample waitresses if they don't exist
                foreach (var sample in sampleWaitresses)
                {
                    // Check if waitress already exists
                    if (!db.Waitressprofiles.Any(x => x.Email == sample.Email))
                    {
                        var newWaitress = new Waitressprofile
                        {
                            Name = sample.Name,
                            Surname = sample.Surname,
                            Email = sample.Email,
                            Language = sample.Language,
                            Numberoforders = 0,
                            Ratting = 0,
                            Img = "default-waitress.jpg" // Default image
                        };
                        
                        db.Waitressprofiles.Add(newWaitress);
                        db.SaveChanges();
                        createdWaitresses++;
                    }
                }
                
                // Now get all waitresses (including newly created ones)
                var allWaitresses = db.Waitressprofiles.ToList();
                
                // Create user accounts for waitresses who don't have them
                foreach (var waitress in allWaitresses)
                {
                    // Check if this waitress has a corresponding user account
                    var existingUser = db.Users.FirstOrDefault(x => x.Email == waitress.Email);
                    
                    if (existingUser == null)
                    {
                        // Create User role entry first
                        Userrole waitressUserRole = new Userrole()
                        {
                            RoleId = 5 // Waiter role ID
                        };
                        db.Userroles.Add(waitressUserRole);
                        db.SaveChanges();

                        // Get the generated UserId
                        int waitressUserId = waitressUserRole.UserId;

                        // Create User account with default password
                        User waitressUser = new User()
                        {
                            Id = waitressUserId,
                            Fullname = waitress.Name + " " + waitress.Surname,
                            Email = waitress.Email,
                            Password = "Waitress@123", // Default password for generated accounts
                            Phone = "", // Can be added later if needed
                            Status = "Available",
                            Type = "W", // Waitress type
                            isBooked = false
                        };
                        db.Users.Add(waitressUser);
                        db.SaveChanges();
                        
                        createdUsers++;
                    }
                }
                
                string message = "";
                if (createdWaitresses > 0)
                {
                    message += $"Created {createdWaitresses} new Zulu waitresses. ";
                }
                message += $"Created {createdUsers} user accounts. Total waitresses: {allWaitresses.Count}";
                
                TempData["Success"] = message;
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error fixing waitress user accounts: {ex.Message}";
            }
            
            return RedirectToAction("AllWaitreses");
        }

        // System Settings Management
        public ActionResult SystemSettings()
        {
            var settings = db.SystemSettings.ToList();
            
            // Ensure default settings exist
            EnsureDefaultSettings();
            
            settings = db.SystemSettings.ToList();
            return View(settings);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult UpdateSystemSetting(string settingKey, string settingValue)
        {
            try
            {
                var setting = db.SystemSettings.FirstOrDefault(x => x.SettingKey == settingKey);
                
                if (setting != null)
                {
                    var oldValue = setting.SettingValue;
                    setting.SettingValue = settingValue;
                    setting.LastUpdated = DateTime.Now;
                    setting.UpdatedBy = User.Identity.Name;
                    db.SaveChanges();
                    
                    TempData["Success"] = $"Setting '{settingKey}' updated from '{oldValue}' to '{settingValue}' successfully.";
                }
                else
                {
                    TempData["Error"] = $"Setting '{settingKey}' not found.";
                }
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error updating setting: {ex.Message}";
            }
            
            return RedirectToAction("SystemSettings");
        }

        // Staff Attendance Management
        public ActionResult StaffAttendance(DateTime? startDate, DateTime? endDate, int? staffId)
        {
            // Default to last 7 days if no dates provided
            if (!startDate.HasValue)
                startDate = DateTime.Today.AddDays(-7);
            if (!endDate.HasValue)
                endDate = DateTime.Today;

            // Get all time tracking records for the date range
            var timeRecords = db.TimeTrackings
                .Include(t => t.User)
                .Where(t => t.WorkDate >= startDate.Value && t.WorkDate <= endDate.Value)
                .ToList();

            // Filter by staff if specified
            if (staffId.HasValue && staffId.Value > 0)
            {
                timeRecords = timeRecords.Where(t => t.UserId == staffId.Value).ToList();
            }

            // Group by date and staff for better presentation
            var attendanceData = timeRecords
                .GroupBy(t => t.WorkDate.Date)
                .OrderByDescending(g => g.Key)
                .Select(dateGroup => new DailyAttendanceGroupViewModel
                {
                    Date = dateGroup.Key,
                    Records = dateGroup.OrderBy(t => t.ClockInTime).ToList()
                })
                .ToList();

            // Get all staff for filter dropdown
            var allStaff = db.Users
                .Where(u => u.Type == "W" || u.Type == "D") // Waiters and Drivers
                .OrderBy(u => u.Fullname)
                .ToList();

            ViewBag.AttendanceData = attendanceData;
            ViewBag.AllStaff = allStaff;
            ViewBag.StartDate = startDate;
            ViewBag.EndDate = endDate;
            ViewBag.SelectedStaffId = staffId;
            ViewBag.TotalRecords = timeRecords.Count;
            ViewBag.TotalStaff = timeRecords.Select(t => t.UserId).Distinct().Count();

            return View();
        }

        // Daily attendance summary
        public ActionResult DailyAttendanceSummary(DateTime? date)
        {
            if (!date.HasValue)
                date = DateTime.Today;

            var targetDate = date.Value.Date;
            var nextDay = targetDate.AddDays(1);
            
            var dayRecords = db.TimeTrackings
                .Include(t => t.User)
                .Where(t => t.WorkDate >= targetDate && t.WorkDate < nextDay)
                .OrderBy(t => t.ClockInTime)
                .ToList();

            // Get scheduled shifts for the day
            var scheduledShifts = db.Shifts
                .Include(s => s.Staff)
                .Where(s => s.ShiftDate >= targetDate && s.ShiftDate < nextDay)
                .ToList();

            // Combine attendance with schedule data
            var attendanceSummary = scheduledShifts.Select(shift => new AttendanceSummaryViewModel
            {
                Staff = shift.Staff,
                ScheduledShift = shift,
                AttendanceRecord = dayRecords.FirstOrDefault(r => r.UserId == shift.StaffId),
                Status = dayRecords.Any(r => r.UserId == shift.StaffId) 
                    ? (dayRecords.First(r => r.UserId == shift.StaffId).Status == "Clocked In" ? "Present" : "Completed")
                    : "Absent"
            }).ToList();

            // Add staff who clocked in but weren't scheduled
            var unscheduledClockIns = dayRecords.Where(r => 
                !scheduledShifts.Any(s => s.StaffId == r.UserId))
                .Select(r => new AttendanceSummaryViewModel
                {
                    Staff = r.User,
                    ScheduledShift = null,
                    AttendanceRecord = r,
                    Status = r.Status == "Clocked In" ? "Present (Unscheduled)" : "Completed (Unscheduled)"
                }).ToList();

            ViewBag.AttendanceSummary = attendanceSummary.Concat(unscheduledClockIns).ToList();
            ViewBag.SelectedDate = date;
            ViewBag.TotalScheduled = scheduledShifts.Count;
            ViewBag.TotalPresent = dayRecords.Count(r => r.Status == "Clocked In");
            ViewBag.TotalCompleted = dayRecords.Count(r => r.Status == "Clocked Out");
            ViewBag.TotalAbsent = scheduledShifts.Count - dayRecords.Select(r => r.UserId).Distinct().Count();

            return View();
        }

        private void EnsureDefaultSettings()
        {
            // Ensure RequireScheduledShift setting exists
            if (!db.SystemSettings.Any(x => x.SettingKey == "RequireScheduledShift"))
            {
                var setting = new SystemSetting
                {
                    SettingKey = "RequireScheduledShift",
                    SettingValue = "true",
                    Description = "Require staff to have a scheduled shift before they can clock in",
                    LastUpdated = DateTime.Now,
                    UpdatedBy = "System"
                };
                db.SystemSettings.Add(setting);
                db.SaveChanges();
            }

            // Ensure DaysWorkedPerLeaveDay setting exists
            if (!db.SystemSettings.Any(x => x.SettingKey == "DaysWorkedPerLeaveDay"))
            {
                var setting = new SystemSetting
                {
                    SettingKey = "DaysWorkedPerLeaveDay",
                    SettingValue = "20",
                    Description = "Number of days a staff member must work to earn 1 day of leave",
                    LastUpdated = DateTime.Now,
                    UpdatedBy = "System"
                };
                db.SystemSettings.Add(setting);
                db.SaveChanges();
            }

            // Ensure AutoCalculateLeaveBalance setting exists
            if (!db.SystemSettings.Any(x => x.SettingKey == "AutoCalculateLeaveBalance"))
            {
                var setting = new SystemSetting
                {
                    SettingKey = "AutoCalculateLeaveBalance",
                    SettingValue = "true",
                    Description = "Automatically calculate leave balance based on days worked",
                    LastUpdated = DateTime.Now,
                    UpdatedBy = "System"
                };
                db.SystemSettings.Add(setting);
                db.SaveChanges();
            }
        }

        public ActionResult GetRoaterData()
        {
            using (Db dc = new Db())
            {
                var events = dc.EventWaitresses.ToList();

                List<RosterVM> ew = new List<RosterVM>();

                foreach(var item in events)
                {
                    var eb = db.EventBookings.Find(item.EventId);
                    var w = db.Waitressprofiles.Find(item.WaitressId);
                    ew.Add(new RosterVM
                    {
                        End = eb.End,
                        Start = eb.Eventdatetime,
                        Name = w.Name + " " + w.Surname,
                        Descr = eb.Description,

                    });
                }

                return new JsonResult { Data = ew, JsonRequestBehavior = JsonRequestBehavior.AllowGet };
            }
        }


        public ActionResult Languages()
        {
            var ls = db.Languages.ToList();

            return View(ls);
        }

        [HttpGet]
        public ActionResult AddLanguage()
        {
            return View();
        }


        [HttpPost]
        public ActionResult AddLanguage(Language model)
        {
            Language l = new Language()
            {
                Languagename = model.Languagename,
            };
            db.Languages.Add(l);
            db.SaveChanges();

            return RedirectToAction("Languages");
        }

        // Shift Scheduling Functionality
        [Authorize(Roles = "Admin")]
        [HttpGet]
        public ActionResult ScheduleShift()
        {
            var model = new ShiftScheduleViewModel();
            
            // Get all staff members (non-admin users)
            var staffMembers = db.Users.Where(x => x.Type != "A").ToList();
            model.StaffMembers = staffMembers.Select(s => new SelectListItem
            {
                Value = s.Id.ToString(),
                Text = s.Fullname + " (" + GetRoleDisplayName(s.Type) + ")"
            });

            // Define shift types
            model.ShiftTypes = new List<SelectListItem>
            {
                new SelectListItem { Value = "Morning", Text = "Morning (6:00 AM - 2:00 PM)" },
                new SelectListItem { Value = "Afternoon", Text = "Afternoon (2:00 PM - 10:00 PM)" },
                new SelectListItem { Value = "Evening", Text = "Evening (6:00 PM - 12:00 AM)" },
                new SelectListItem { Value = "Night", Text = "Night (10:00 PM - 6:00 AM)" }
            };

            return View(model);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        public ActionResult ScheduleShift(ShiftScheduleViewModel model)
        {
            if (ModelState.IsValid)
            {
                // Derive start/end times from shift type
                TimeSpan derivedStart;
                TimeSpan derivedEnd;
                switch (model.ShiftType)
                {
                    case "Morning":
                        derivedStart = new TimeSpan(6, 0, 0);
                        derivedEnd = new TimeSpan(14, 0, 0);
                        break;
                    case "Afternoon":
                        derivedStart = new TimeSpan(14, 0, 0);
                        derivedEnd = new TimeSpan(22, 0, 0);
                        break;
                    case "Evening":
                        derivedStart = new TimeSpan(18, 0, 0);
                        derivedEnd = new TimeSpan(0, 0, 0);
                        break;
                    case "Night":
                        derivedStart = new TimeSpan(22, 0, 0);
                        derivedEnd = new TimeSpan(6, 0, 0);
                        break;
                    default:
                        ModelState.AddModelError("ShiftType", "Invalid shift type selected.");
                        derivedStart = TimeSpan.Zero;
                        derivedEnd = TimeSpan.Zero;
                        break;
                }

                // Check for scheduling conflicts on the same date
                var existingShifts = db.Shifts.Where(s => s.StaffId == model.StaffId && DbFunctions.TruncateTime(s.ShiftDate) == DbFunctions.TruncateTime(model.ShiftDate)).ToList();

                foreach (var existingShift in existingShifts)
                {
                    // Detect overlap, considering cross-midnight end times
                    var newStart = derivedStart;
                    var newEnd = derivedEnd;
                    var existingStart = existingShift.StartTime;
                    var existingEnd = existingShift.EndTime;

                    bool newCrossesMidnight = newEnd <= newStart;
                    bool existingCrossesMidnight = existingEnd <= existingStart;

                    Func<TimeSpan, TimeSpan, bool> rangesOverlap = (s1, e1) => (s1 < existingEnd && e1 > existingStart);

                    bool overlap;
                    if (!newCrossesMidnight && !existingCrossesMidnight)
                    {
                        overlap = rangesOverlap(newStart, newEnd);
                    }
                    else
                    {
                        // Simplify: if either crosses midnight, consider potential overlap conservatively
                        overlap = true;
                    }

                    if (overlap)
                    {
                        ModelState.AddModelError("", "This staff member already has a shift scheduled during this time period");
                        break;
                    }
                }

                if (ModelState.IsValid)
                {
                    var shift = new Shift
                    {
                        StaffId = model.StaffId,
                        ShiftDate = model.ShiftDate,
                        StartTime = derivedStart,
                        EndTime = derivedEnd,
                        ShiftType = model.ShiftType,
                        Notes = model.Notes,
                        CreatedDate = DateTime.Now,
                        CreatedBy = User.Identity.Name
                    };

                    db.Shifts.Add(shift);
                    db.SaveChanges();

                    TempData["Success"] = "Shift scheduled successfully!";
                    return RedirectToAction("ViewShifts");
                }
            }

            // If we got this far, something failed, redisplay form
            var staffMembers = db.Users.Where(x => x.Type != "A").ToList();
            model.StaffMembers = staffMembers.Select(s => new SelectListItem
            {
                Value = s.Id.ToString(),
                Text = s.Fullname + " (" + GetRoleDisplayName(s.Type) + ")"
            });

            model.ShiftTypes = new List<SelectListItem>
            {
                new SelectListItem { Value = "Morning", Text = "Morning (6:00 AM - 2:00 PM)" },
                new SelectListItem { Value = "Afternoon", Text = "Afternoon (2:00 PM - 10:00 PM)" },
                new SelectListItem { Value = "Evening", Text = "Evening (6:00 PM - 12:00 AM)" },
                new SelectListItem { Value = "Night", Text = "Night (10:00 PM - 6:00 AM)" }
            };

            return View(model);
        }

        [Authorize(Roles = "Admin")]
        public ActionResult ViewShifts()
        {
            var shifts = db.Shifts.Include("Staff").OrderBy(s => s.ShiftDate).ThenBy(s => s.StartTime).ToList();
            return View(shifts);
        }

        [Authorize(Roles = "Admin")]
        [HttpGet]
        public ActionResult EditShift(int id)
        {
            var shift = db.Shifts.Include("Staff").FirstOrDefault(s => s.Id == id);
            if (shift == null)
            {
                TempData["Error"] = "Shift not found!";
                return RedirectToAction("ViewShifts");
            }

            var model = new ShiftScheduleViewModel
            {
                StaffId = shift.StaffId,
                ShiftDate = shift.ShiftDate,
                // Start/End time inputs removed from UI; values derived from ShiftType on save
                ShiftType = shift.ShiftType,
                Notes = shift.Notes
            };

            // Get all staff members (non-admin users)
            var staffMembers = db.Users.Where(x => x.Type != "A").ToList();
            model.StaffMembers = staffMembers.Select(s => new SelectListItem
            {
                Value = s.Id.ToString(),
                Text = s.Fullname + " (" + GetRoleDisplayName(s.Type) + ")",
                Selected = s.Id == shift.StaffId
            });

            // Define shift types
            model.ShiftTypes = new List<SelectListItem>
            {
                new SelectListItem { Value = "Morning", Text = "Morning (6:00 AM - 2:00 PM)", Selected = shift.ShiftType == "Morning" },
                new SelectListItem { Value = "Afternoon", Text = "Afternoon (2:00 PM - 10:00 PM)", Selected = shift.ShiftType == "Afternoon" },
                new SelectListItem { Value = "Evening", Text = "Evening (6:00 PM - 12:00 AM)", Selected = shift.ShiftType == "Evening" },
                new SelectListItem { Value = "Night", Text = "Night (10:00 PM - 6:00 AM)", Selected = shift.ShiftType == "Night" }
            };

            ViewBag.ShiftId = id;
            ViewBag.OriginalStaffName = shift.Staff.Fullname;
            ViewBag.OriginalShiftDate = shift.ShiftDate.ToString("dddd, MMM dd, yyyy");

            return View(model);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        public ActionResult EditShift(int id, ShiftScheduleViewModel model)
        {
            if (ModelState.IsValid)
            {
                var existingShift = db.Shifts.Find(id);
                if (existingShift == null)
                {
                    TempData["Error"] = "Shift not found!";
                    return RedirectToAction("ViewShifts");
                }

                // Derive start/end times from shift type
                TimeSpan derivedStart;
                TimeSpan derivedEnd;
                switch (model.ShiftType)
                {
                    case "Morning":
                        derivedStart = new TimeSpan(6, 0, 0);
                        derivedEnd = new TimeSpan(14, 0, 0);
                        break;
                    case "Afternoon":
                        derivedStart = new TimeSpan(14, 0, 0);
                        derivedEnd = new TimeSpan(22, 0, 0);
                        break;
                    case "Evening":
                        derivedStart = new TimeSpan(18, 0, 0);
                        derivedEnd = new TimeSpan(0, 0, 0);
                        break;
                    case "Night":
                        derivedStart = new TimeSpan(22, 0, 0);
                        derivedEnd = new TimeSpan(6, 0, 0);
                        break;
                    default:
                        ModelState.AddModelError("ShiftType", "Invalid shift type selected.");
                        derivedStart = TimeSpan.Zero;
                        derivedEnd = TimeSpan.Zero;
                        break;
                }

                // Check for scheduling conflicts (excluding the current shift being edited)
                var conflictingShifts = db.Shifts.Where(s => 
                    s.Id != id && 
                    s.StaffId == model.StaffId && 
                    DbFunctions.TruncateTime(s.ShiftDate) == DbFunctions.TruncateTime(model.ShiftDate)).ToList();

                foreach (var conflictingShift in conflictingShifts)
                {
                    // Detect overlap, considering cross-midnight end times
                    var newStart = derivedStart;
                    var newEnd = derivedEnd;
                    var existingStart = conflictingShift.StartTime;
                    var existingEnd = conflictingShift.EndTime;

                    bool newCrossesMidnight = newEnd <= newStart;
                    bool existingCrossesMidnight = existingEnd <= existingStart;

                    Func<TimeSpan, TimeSpan, bool> rangesOverlap = (s1, e1) => (s1 < existingEnd && e1 > existingStart);

                    bool overlap;
                    if (!newCrossesMidnight && !existingCrossesMidnight)
                    {
                        overlap = rangesOverlap(newStart, newEnd);
                    }
                    else
                    {
                        // Simplify: if either crosses midnight, consider potential overlap conservatively
                        overlap = true;
                    }

                    if (overlap)
                    {
                        ModelState.AddModelError("", "This staff member already has another shift scheduled during this time period");
                        break;
                    }
                }

                if (ModelState.IsValid)
                {
                    // Update the existing shift
                    existingShift.StaffId = model.StaffId;
                    existingShift.ShiftDate = model.ShiftDate;
                    existingShift.StartTime = derivedStart;
                    existingShift.EndTime = derivedEnd;
                    existingShift.ShiftType = model.ShiftType;
                    existingShift.Notes = model.Notes;

                    db.SaveChanges();

                    TempData["Success"] = "Shift updated successfully!";
                    return RedirectToAction("ViewShifts");
                }
            }

            // If we got this far, something failed, redisplay form
            var staffMembers = db.Users.Where(x => x.Type != "A").ToList();
            model.StaffMembers = staffMembers.Select(s => new SelectListItem
            {
                Value = s.Id.ToString(),
                Text = s.Fullname + " (" + GetRoleDisplayName(s.Type) + ")",
                Selected = s.Id == model.StaffId
            });

            model.ShiftTypes = new List<SelectListItem>
            {
                new SelectListItem { Value = "Morning", Text = "Morning (6:00 AM - 2:00 PM)", Selected = model.ShiftType == "Morning" },
                new SelectListItem { Value = "Afternoon", Text = "Afternoon (2:00 PM - 10:00 PM)", Selected = model.ShiftType == "Afternoon" },
                new SelectListItem { Value = "Evening", Text = "Evening (6:00 PM - 12:00 AM)", Selected = model.ShiftType == "Evening" },
                new SelectListItem { Value = "Night", Text = "Night (10:00 PM - 6:00 AM)", Selected = model.ShiftType == "Night" }
            };

            var shift = db.Shifts.Include("Staff").FirstOrDefault(s => s.Id == id);
            ViewBag.ShiftId = id;
            ViewBag.OriginalStaffName = shift != null && shift.Staff != null ? shift.Staff.Fullname : "Unknown";
            ViewBag.OriginalShiftDate = shift != null ? shift.ShiftDate.ToString("dddd, MMM dd, yyyy") : "Unknown";

            return View(model);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        public ActionResult DeleteShift(int id)
        {
            var shift = db.Shifts.Find(id);
            if (shift != null)
            {
                db.Shifts.Remove(shift);
                db.SaveChanges();
                TempData["Success"] = "Shift deleted successfully!";
            }
            else
            {
                TempData["Error"] = "Shift not found!";
            }
            return RedirectToAction("ViewShifts");
        }

        private string GetRoleDisplayName(string type)
        {
            switch (type)
            {
                case "W": return "Waiter";
                case "D": return "Driver";
                case "A": return "Assessor";
                case "M": return "Manager";
                default: return "Staff";
            }
        }



        public ActionResult Eventmenuinfo(int evid, int id)
        {
            EventMenu em = db.EventMenus.Find(id);
            em.EventId = evid;
            return View(em);
        }


        public ActionResult MenuItemIgres(int evid, int id)
        {
            var mingr = db.CustomMenuItemIngres.Where(x => x.EventMenuId == id && x.IsRemoved == false).ToList();
            return View(mingr);
        }


        public ActionResult Declinebooking(int evid)
        {
            EventBooking b = db.EventBookings.Find(evid);
            return View(b);
        }


        public ActionResult BookingRefundRequest(int evid)
        {
            EventBooking b = db.EventBookings.Find(evid);
            return View(b);
        }

        public ActionResult BookingRefundInfo(int evid)
        {
            return View();
        }

        public ActionResult EventExtra(int evid)
        {
            EventExtra ee = db.EventExtras.FirstOrDefault(x => x.EventId == evid);
            return View(ee);
        }

        // GET: Task Management
        public ActionResult AssignTask(int? staffId)
        {
            var model = new TaskAssignmentViewModel();

            // If staff member is pre-selected, set appropriate default date
            if (staffId.HasValue)
            {
                model.AssignedToUserId = staffId.Value;
                
                // Find the next scheduled shift for this staff member
                var nextShift = db.Shifts
                    .Where(s => s.StaffId == staffId.Value && s.ShiftDate >= DateTime.Today)
                    .OrderBy(s => s.ShiftDate)
                    .FirstOrDefault();
                
                model.TaskDate = nextShift != null ? nextShift.ShiftDate : DateTime.Today;
            }
            else
            {
                model.TaskDate = DateTime.Today;
            }

            PopulateTaskAssignmentDropdowns(model);
            return View(model);
        }

        // POST: Assign Task
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult AssignTask(TaskAssignmentViewModel model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    var currentUser = db.Users.FirstOrDefault(x => x.Email == User.Identity.Name);
                    if (currentUser == null)
                    {
                        TempData["Error"] = "Unable to identify current user.";
                        PopulateTaskAssignmentDropdowns(model);
                        return View(model);
                    }

                    // Check if the staff member is scheduled for the selected date
                    var targetDate = model.TaskDate.Date;
                    var nextDay = targetDate.AddDays(1);
                    
                    var scheduledShift = db.Shifts.FirstOrDefault(s => 
                        s.StaffId == model.AssignedToUserId && 
                        s.ShiftDate >= targetDate && s.ShiftDate < nextDay);

                    if (scheduledShift == null)
                    {
                        // Find alternative scheduled dates for suggestion
                        var upcomingShifts = db.Shifts
                            .Where(s => s.StaffId == model.AssignedToUserId && s.ShiftDate >= DateTime.Today)
                            .OrderBy(s => s.ShiftDate)
                            .Take(3)
                            .ToList();

                        var assignedUser = db.Users.Find(model.AssignedToUserId);
                        var suggestions = upcomingShifts.Any() 
                            ? "Suggested dates when they are scheduled: " + string.Join(", ", upcomingShifts.Select(s => s.ShiftDate.ToString("MMM dd")))
                            : "This staff member has no upcoming scheduled shifts.";

                        TempData["Error"] = $"{(assignedUser != null ? assignedUser.Fullname : "Staff member")} is not scheduled to work on {model.TaskDate:MMM dd, yyyy}. {suggestions}";
                        PopulateTaskAssignmentDropdowns(model);
                        return View(model);
                    }

                                            var task = new Task
                        {
                            Title = model.Title,
                            Description = model.Description,
                            AssignedToUserId = model.AssignedToUserId,
                            AssignedByUserId = currentUser.Id,
                            TaskDate = model.TaskDate,
                            Priority = model.Priority,
                            Status = "Assigned",
                            CreatedDate = DateTime.Now
                        };

                    db.Tasks.Add(task);
                    db.SaveChanges();

                    // Get assigned user name for confirmation
                    var assignedUserFinal = db.Users.Find(model.AssignedToUserId);
                    var shiftInfo = $" (scheduled {scheduledShift.StartTime:hh\\:mm} - {scheduledShift.EndTime:hh\\:mm})";
                    TempData["Success"] = $"Task '{model.Title}' has been successfully assigned to {(assignedUserFinal != null ? assignedUserFinal.Fullname : "staff member")} for {model.TaskDate:MMM dd}{shiftInfo}!";
                    
                    return RedirectToAction("ViewTasks");
                }
                catch (Exception ex)
                {
                    TempData["Error"] = "An error occurred while assigning the task: " + ex.Message;
                }
            }

            PopulateTaskAssignmentDropdowns(model);
            return View(model);
        }

        // GET: View All Tasks
        public ActionResult ViewTasks(DateTime? filterDate, int? filterStaffId, string filterStatus, string filterPriority)
        {
            var tasks = db.Tasks
                .Include(t => t.AssignedToUser)
                .Include(t => t.AssignedByUser)
                .AsQueryable();

            // Apply filters
            if (filterDate.HasValue)
            {
                var targetDate = filterDate.Value.Date;
                var nextDay = targetDate.AddDays(1);
                tasks = tasks.Where(t => t.TaskDate >= targetDate && t.TaskDate < nextDay);
            }

            if (filterStaffId.HasValue && filterStaffId.Value > 0)
            {
                tasks = tasks.Where(t => t.AssignedToUserId == filterStaffId.Value);
            }

            if (!string.IsNullOrEmpty(filterStatus))
            {
                tasks = tasks.Where(t => t.Status == filterStatus);
            }

            if (!string.IsNullOrEmpty(filterPriority))
            {
                tasks = tasks.Where(t => t.Priority == filterPriority);
            }

            var taskList = tasks.OrderByDescending(t => t.CreatedDate).ToList();

            var model = new TaskListViewModel
            {
                Tasks = taskList,
                FilterDate = filterDate,
                FilterStaffId = filterStaffId,
                FilterStatus = filterStatus,
                FilterPriority = filterPriority
            };

            PopulateTaskListDropdowns(model);
            return View(model);
        }

        // POST: Update Task Status
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult UpdateTaskStatus(int taskId, string status, string completionNotes = "")
        {
            try
            {
                var task = db.Tasks.Find(taskId);
                if (task == null)
                {
                    TempData["Error"] = "Task not found.";
                    return RedirectToAction("ViewTasks");
                }

                task.Status = status;
                if (!string.IsNullOrEmpty(completionNotes))
                {
                    task.CompletionNotes = completionNotes;
                }

                if (status == "Completed")
                {
                    task.CompletedDate = DateTime.Now;
                }

                db.SaveChanges();

                TempData["Success"] = $"Task status updated to '{status}'.";
            }
            catch (Exception ex)
            {
                TempData["Error"] = "An error occurred while updating task status: " + ex.Message;
            }

            return RedirectToAction("ViewTasks");
        }

        // Helper methods for task management
        private void PopulateTaskAssignmentDropdowns(TaskAssignmentViewModel model)
        {
            // Get all staff (Waiters and Drivers)
            var staff = db.Users
                .Where(u => u.Type == "W" || u.Type == "D") // Waiters and Drivers
                .OrderBy(u => u.Fullname)
                .ToList();

            model.StaffMembers = staff.Select(u => new SelectListItem
            {
                Value = u.Id.ToString(),
                Text = $"{u.Fullname} ({GetRoleDisplayName(u.Type)})"
            });

            model.Priorities = new[]
            {
                new SelectListItem { Value = "Low", Text = "Low" },
                new SelectListItem { Value = "Medium", Text = "Medium" },
                new SelectListItem { Value = "High", Text = "High" },
                new SelectListItem { Value = "Urgent", Text = "Urgent" }
            };
        }

        private void PopulateTaskListDropdowns(TaskListViewModel model)
        {
            // Get all staff for filter dropdown
            var staff = db.Users
                .Where(u => u.Type == "W" || u.Type == "D")
                .OrderBy(u => u.Fullname)
                .ToList();

            var staffList = new List<SelectListItem>
            {
                new SelectListItem { Value = "", Text = "All Staff" }
            };
            staffList.AddRange(staff.Select(u => new SelectListItem
            {
                Value = u.Id.ToString(),
                Text = $"{u.Fullname} ({GetRoleDisplayName(u.Type)})"
            }));

            model.StaffMembers = staffList;

            model.StatusOptions = new[]
            {
                new SelectListItem { Value = "", Text = "All Status" },
                new SelectListItem { Value = "Assigned", Text = "Assigned" },
                new SelectListItem { Value = "In Progress", Text = "In Progress" },
                new SelectListItem { Value = "Completed", Text = "Completed" },
                new SelectListItem { Value = "Cancelled", Text = "Cancelled" }
            };

            model.PriorityOptions = new[]
            {
                new SelectListItem { Value = "", Text = "All Priorities" },
                new SelectListItem { Value = "Low", Text = "Low" },
                new SelectListItem { Value = "Medium", Text = "Medium" },
                new SelectListItem { Value = "High", Text = "High" },
                new SelectListItem { Value = "Urgent", Text = "Urgent" }
            };
        }

        // AJAX: Get scheduled dates for a staff member
        [HttpGet]
        public JsonResult GetScheduledDates(int staffId)
        {
            try
            {
                // First, let's test if we can find the staff member
                var staff = db.Users.Find(staffId);
                if (staff == null)
                {
                    return Json(new { success = false, message = "Staff member not found" }, JsonRequestBehavior.AllowGet);
                }

                // Get shifts for this staff member
                var shifts = db.Shifts
                    .Where(s => s.StaffId == staffId && s.ShiftDate >= DateTime.Today)
                    .OrderBy(s => s.ShiftDate)
                    .ToList(); // Materialize first

                var scheduledDates = shifts.Select(s => new
                {
                    date = s.ShiftDate.ToString("yyyy-MM-dd"),
                    displayDate = s.ShiftDate.ToString("dddd, MMM dd"),
                    startTime = s.StartTime.ToString(@"hh\:mm"),
                    endTime = s.EndTime.ToString(@"hh\:mm"),
                    shiftType = s.ShiftType
                }).ToList();

                return Json(new { 
                    success = true, 
                    dates = scheduledDates,
                    staffName = staff.Fullname,
                    totalShifts = scheduledDates.Count
                }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { 
                    success = false, 
                    message = ex.Message,
                    stackTrace = ex.StackTrace
                }, JsonRequestBehavior.AllowGet);
            }
        }

        // Simple test endpoint
        [HttpGet]
        public JsonResult TestEndpoint()
        {
            return Json(new { 
                success = true, 
                message = "Test endpoint is working",
                timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
            }, JsonRequestBehavior.AllowGet);
        }

        #region Leave Management

        // GET: View All Leave Requests
        [Authorize(Roles = "Admin")]
        public ActionResult ViewLeaveRequests(string filterStatus, int? filterStaffId)
        {
            var leaveRequests = db.Leaves
                .Include(l => l.User)
                .Include(l => l.ApprovedByUser)
                .AsQueryable();

            // Apply filters
            if (!string.IsNullOrEmpty(filterStatus) && filterStatus != "All")
            {
                leaveRequests = leaveRequests.Where(l => l.Status == filterStatus);
            }

            if (filterStaffId.HasValue && filterStaffId.Value > 0)
            {
                leaveRequests = leaveRequests.Where(l => l.UserId == filterStaffId.Value);
            }

            var viewModel = leaveRequests
                .OrderByDescending(l => l.RequestDate)
                .ToList()
                .Select(l => new LeaveListViewModel
                {
                    Id = l.Id,
                    StaffName = l.User != null ? l.User.Fullname : "Unknown",
                    LeaveType = l.LeaveType,
                    StartDate = l.StartDate,
                    EndDate = l.EndDate,
                    TotalDays = l.TotalDays,
                    Reason = l.Reason,
                    Status = l.Status,
                    RequestDate = l.RequestDate,
                    ApprovedByName = l.ApprovedByUser != null ? l.ApprovedByUser.Fullname : null,
                    ApprovalDate = l.ApprovalDate,
                    AdminComments = l.AdminComments
                }).ToList();

            // Populate filter dropdowns
            PopulateLeaveFilterDropdowns(filterStatus, filterStaffId);

            return View(viewModel);
        }

        // GET: Approve/Reject Leave Request
        [Authorize(Roles = "Admin")]
        public ActionResult ProcessLeaveRequest(int id)
        {
            var leaveRequest = db.Leaves
                .Include(l => l.User)
                .FirstOrDefault(l => l.Id == id);

            if (leaveRequest == null)
            {
                TempData["Error"] = "Leave request not found.";
                return RedirectToAction("ViewLeaveRequests");
            }

            if (leaveRequest.Status != "Pending")
            {
                TempData["Error"] = "This leave request has already been processed.";
                return RedirectToAction("ViewLeaveRequests");
            }

            var viewModel = new LeaveApprovalViewModel
            {
                LeaveId = leaveRequest.Id,
                StaffName = leaveRequest.User != null ? leaveRequest.User.Fullname : "Unknown",
                LeaveType = leaveRequest.LeaveType,
                StartDate = leaveRequest.StartDate,
                EndDate = leaveRequest.EndDate,
                TotalDays = leaveRequest.TotalDays,
                Reason = leaveRequest.Reason,
                Notes = leaveRequest.Notes,
                RequestDate = leaveRequest.RequestDate,
                Status = leaveRequest.Status
            };

            return View(viewModel);
        }

        // POST: Process Leave Request (Approve/Reject)
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public ActionResult ProcessLeaveRequest(LeaveApprovalViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            try
            {
                var leaveRequest = db.Leaves.Find(model.LeaveId);
                if (leaveRequest == null)
                {
                    TempData["Error"] = "Leave request not found.";
                    return RedirectToAction("ViewLeaveRequests");
                }

                if (leaveRequest.Status != "Pending")
                {
                    TempData["Error"] = "This leave request has already been processed.";
                    return RedirectToAction("ViewLeaveRequests");
                }

                // Get current admin user
                var currentAdmin = db.Users.FirstOrDefault(u => u.Email == User.Identity.Name);
                if (currentAdmin == null)
                {
                    TempData["Error"] = "Admin user not found.";
                    return RedirectToAction("ViewLeaveRequests");
                }

                // Update leave request
                leaveRequest.Status = model.Decision == "Approve" ? "Approved" : "Rejected";
                leaveRequest.ApprovedByUserId = currentAdmin.Id;
                leaveRequest.ApprovalDate = DateTime.Now;
                leaveRequest.AdminComments = model.AdminComments;

                db.SaveChanges();

                string actionText = model.Decision == "Approve" ? "approved" : "rejected";
                TempData["Success"] = $"Leave request has been {actionText} successfully.";
            }
            catch (Exception ex)
            {
                TempData["Error"] = "An error occurred while processing the leave request: " + ex.Message;
            }

            return RedirectToAction("ViewLeaveRequests");
        }

        // GET: Leave Statistics
        [Authorize(Roles = "Admin")]
        public ActionResult LeaveStatistics()
        {
            var currentYear = DateTime.Now.Year;
            var startOfYear = new DateTime(currentYear, 1, 1);
            var endOfYear = new DateTime(currentYear, 12, 31);

            var stats = new LeaveStatisticsViewModel
            {
                TotalRequests = db.Leaves.Count(l => l.RequestDate >= startOfYear && l.RequestDate <= endOfYear),
                PendingRequests = db.Leaves.Count(l => l.Status == "Pending"),
                ApprovedRequests = db.Leaves.Count(l => l.Status == "Approved" && l.RequestDate >= startOfYear && l.RequestDate <= endOfYear),
                RejectedRequests = db.Leaves.Count(l => l.Status == "Rejected" && l.RequestDate >= startOfYear && l.RequestDate <= endOfYear),
                TotalLeaveDays = db.Leaves
                    .Where(l => l.Status == "Approved" && l.StartDate >= startOfYear && l.EndDate <= endOfYear)
                    .Sum(l => (int?)l.TotalDays) ?? 0,
                CurrentYear = currentYear
            };

            return View(stats);
        }

        // Helper method to populate leave filter dropdowns
        private void PopulateLeaveFilterDropdowns(string selectedStatus = null, int? selectedStaffId = null)
        {
            // Status filter
            var statusOptions = new List<SelectListItem>
            {
                new SelectListItem { Text = "All Statuses", Value = "All", Selected = selectedStatus == "All" || string.IsNullOrEmpty(selectedStatus) },
                new SelectListItem { Text = "Pending", Value = "Pending", Selected = selectedStatus == "Pending" },
                new SelectListItem { Text = "Approved", Value = "Approved", Selected = selectedStatus == "Approved" },
                new SelectListItem { Text = "Rejected", Value = "Rejected", Selected = selectedStatus == "Rejected" }
            };
            ViewBag.StatusOptions = statusOptions;

            // Staff filter (Waiters and Drivers only)
            var staffMembers = db.Users.Where(u => 
                db.Userroles.Any(ur => ur.UserId == u.Id && (ur.RoleId == 3 || ur.RoleId == 5)) // Driver or Waiter
            ).ToList();

            var staffOptions = new List<SelectListItem>
            {
                new SelectListItem { Text = "All Staff", Value = "0", Selected = !selectedStaffId.HasValue || selectedStaffId.Value == 0 }
            };
            staffOptions.AddRange(staffMembers.Select(s => new SelectListItem
            {
                Text = s.Fullname,
                Value = s.Id.ToString(),
                Selected = selectedStaffId.HasValue && selectedStaffId.Value == s.Id
            }));
            ViewBag.StaffOptions = staffOptions;
        }

        // Helper method to calculate and update leave balances for all staff
        [Authorize(Roles = "Admin")]
        public ActionResult RecalculateLeaveBalances()
        {
            try
            {
                var daysWorkedPerLeaveDay = int.Parse(GetSystemSetting("DaysWorkedPerLeaveDay", "20"));
                var staffMembers = db.Users.Where(u => 
                    db.Userroles.Any(ur => ur.UserId == u.Id && (ur.RoleId == 3 || ur.RoleId == 5)) // Driver or Waiter
                ).ToList();

                foreach (var staff in staffMembers)
                {
                    CalculateLeaveBalance(staff.Id, daysWorkedPerLeaveDay);
                }

                TempData["Success"] = $"Leave balances recalculated for {staffMembers.Count} staff members.";
            }
            catch (Exception ex)
            {
                TempData["Error"] = "An error occurred while recalculating leave balances: " + ex.Message;
            }

            return RedirectToAction("LeaveBalanceSettings");
        }

        // Calculate leave balance for a specific staff member
        private void CalculateLeaveBalance(int userId, int daysWorkedPerLeaveDay)
        {
            var user = db.Users.Find(userId);
            if (user == null) return;

            // Count unique days worked (clock-ins with clock-outs)
            var completedRecords = db.TimeTrackings
                .Where(t => t.UserId == userId && t.ClockOutTime.HasValue)
                .ToList(); // Materialize to avoid multiple database calls

            var daysWorked = completedRecords
                .Select(t => t.WorkDate.Date)
                .Distinct()
                .Count();

            // Calculate total leave days earned
            var earnedLeaveDays = (decimal)daysWorked / daysWorkedPerLeaveDay;

            // Calculate used leave days (approved leave requests)
            var usedLeaveDays = db.Leaves
                .Where(l => l.UserId == userId && l.Status == "Approved")
                .Sum(l => (decimal?)l.TotalDays) ?? 0;

            // Update user's leave balance
            user.TotalDaysWorked = daysWorked;
            user.LeaveBalance = earnedLeaveDays - usedLeaveDays;
            user.LastBalanceUpdate = DateTime.Now;

            db.SaveChanges();
        }

        // Auto-calculate leave balance when staff clocks out
        public void AutoUpdateLeaveBalance(int userId)
        {
            var autoCalculate = GetSystemSetting("AutoCalculateLeaveBalance", "true").ToLower() == "true";
            if (!autoCalculate) return;

            var daysWorkedPerLeaveDay = int.Parse(GetSystemSetting("DaysWorkedPerLeaveDay", "20"));
            CalculateLeaveBalance(userId, daysWorkedPerLeaveDay);
        }

        // GET: Leave Balance Settings
        [Authorize(Roles = "Admin")]
        public ActionResult LeaveBalanceSettings()
        {
            EnsureDefaultSettings();

            ViewBag.DaysWorkedPerLeaveDay = GetSystemSetting("DaysWorkedPerLeaveDay", "20");
            ViewBag.AutoCalculateLeaveBalance = GetSystemSetting("AutoCalculateLeaveBalance", "true");

            // Auto-recalculate leave balances for all staff when viewing this page
            var daysWorkedPerLeaveDay = int.Parse(GetSystemSetting("DaysWorkedPerLeaveDay", "20"));
            
            // Get staff leave balance summary
            var users = db.Users
                .Where(u => db.Userroles.Any(ur => ur.UserId == u.Id && (ur.RoleId == 3 || ur.RoleId == 5)))
                .ToList(); // Materialize first to avoid LINQ to Entities issues

            // Recalculate balances for each staff member
            foreach (var user in users)
            {
                CalculateLeaveBalance(user.Id, daysWorkedPerLeaveDay);
            }

            // Refresh the users data after calculation
            var refreshedUsers = db.Users
                .Where(u => db.Userroles.Any(ur => ur.UserId == u.Id && (ur.RoleId == 3 || ur.RoleId == 5)))
                .ToList();

            var staffBalances = refreshedUsers.Select(u => new StaffLeaveBalanceViewModel
            {
                Id = u.Id,
                Fullname = u.Fullname,
                TotalDaysWorked = u.TotalDaysWorked,
                LeaveBalance = u.LeaveBalance,
                LastBalanceUpdate = u.LastBalanceUpdate,
                Role = db.Userroles.Where(ur => ur.UserId == u.Id && (ur.RoleId == 3 || ur.RoleId == 5))
                       .Select(ur => ur.RoleId == 3 ? "Driver" : "Waiter").FirstOrDefault()
            }).ToList();

            ViewBag.StaffBalances = staffBalances;

            // Add debug information
            ViewBag.TotalTimeRecords = db.TimeTrackings.Count();
            ViewBag.CompletedTimeRecords = db.TimeTrackings.Count(t => t.ClockOutTime.HasValue);

            return View();
        }

        // POST: Update Leave Balance Settings
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public ActionResult UpdateLeaveBalanceSettings(string daysWorkedPerLeaveDay, string autoCalculateLeaveBalance)
        {
            try
            {
                // Validate days worked per leave day
                if (!int.TryParse(daysWorkedPerLeaveDay, out int days) || days <= 0)
                {
                    TempData["Error"] = "Days worked per leave day must be a positive number.";
                    return RedirectToAction("LeaveBalanceSettings");
                }

                // Update DaysWorkedPerLeaveDay setting
                var daysSetting = db.SystemSettings.FirstOrDefault(x => x.SettingKey == "DaysWorkedPerLeaveDay");
                if (daysSetting != null)
                {
                    daysSetting.SettingValue = daysWorkedPerLeaveDay;
                    daysSetting.LastUpdated = DateTime.Now;
                    daysSetting.UpdatedBy = User.Identity.Name;
                }

                // Update AutoCalculateLeaveBalance setting
                var autoSetting = db.SystemSettings.FirstOrDefault(x => x.SettingKey == "AutoCalculateLeaveBalance");
                if (autoSetting != null)
                {
                    autoSetting.SettingValue = autoCalculateLeaveBalance ?? "false";
                    autoSetting.LastUpdated = DateTime.Now;
                    autoSetting.UpdatedBy = User.Identity.Name;
                }

                db.SaveChanges();

                TempData["Success"] = "Leave balance settings updated successfully.";
            }
            catch (Exception ex)
            {
                TempData["Error"] = "An error occurred while updating settings: " + ex.Message;
            }

            return RedirectToAction("LeaveBalanceSettings");
        }

        // Debug action to create sample time tracking data for testing leave balance calculation
        [Authorize(Roles = "Admin")]
        public ActionResult CreateSampleTimeTrackingData()
        {
            try
            {
                var staffUsers = db.Users
                    .Where(u => db.Userroles.Any(ur => ur.UserId == u.Id && (ur.RoleId == 3 || ur.RoleId == 5)))
                    .Take(3) // Limit to first 3 staff members
                    .ToList();

                int totalRecordsCreated = 0;

                foreach (var user in staffUsers)
                {
                    // Create sample time tracking records for the last 30 days
                    for (int i = 1; i <= 15; i++) // 15 working days
                    {
                        var workDate = DateTime.Today.AddDays(-i);
                        
                        // Skip weekends for more realistic data
                        if (workDate.DayOfWeek == DayOfWeek.Saturday || workDate.DayOfWeek == DayOfWeek.Sunday)
                            continue;

                        // Check if record already exists
                        if (db.TimeTrackings.Any(t => t.UserId == user.Id && 
                            t.WorkDate.Year == workDate.Year && 
                            t.WorkDate.Month == workDate.Month && 
                            t.WorkDate.Day == workDate.Day))
                            continue;

                        var clockInTime = workDate.AddHours(8).AddMinutes(new Random().Next(0, 30)); // 8:00-8:30 AM
                        var clockOutTime = clockInTime.AddHours(8).AddMinutes(new Random().Next(0, 60)); // 8-9 hour shifts

                        var timeRecord = new TimeTracking
                        {
                            UserId = user.Id,
                            WorkDate = workDate,
                            ClockInTime = clockInTime,
                            ClockOutTime = clockOutTime,
                            Status = "Clocked Out",
                            TotalHours = (decimal)(clockOutTime - clockInTime).TotalHours
                        };

                        db.TimeTrackings.Add(timeRecord);
                        totalRecordsCreated++;
                    }
                }

                db.SaveChanges();

                TempData["Success"] = $"Created {totalRecordsCreated} sample time tracking records for {staffUsers.Count} staff members.";
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Error creating sample data: " + ex.Message;
            }

            return RedirectToAction("LeaveBalanceSettings");
        }

        // Helper method to get system settings
        private string GetSystemSetting(string key, string defaultValue)
        {
            var setting = db.SystemSettings.FirstOrDefault(x => x.SettingKey == key);
            return setting != null ? setting.SettingValue : defaultValue;
        }

        #endregion

        #region Payroll Management

        // GET: Payroll Dashboard
        [Authorize(Roles = "Admin")]
        public ActionResult PayrollDashboard()
        {
            try
            {
                var currentMonth = DateTime.Now.Month;
                var currentYear = DateTime.Now.Year;
                var startOfMonth = new DateTime(currentYear, currentMonth, 1);
                var endOfMonth = startOfMonth.AddMonths(1).AddDays(-1);

                var dashboardModel = new PayrollDashboardViewModel
                {
                    TotalStaff = db.Users.Count(u => db.Userroles.Any(ur => ur.UserId == u.Id && (ur.RoleId == 3 || ur.RoleId == 5))),
                    PendingPayrolls = db.Payrolls.Count(p => p.Status == "Pending"),
                    ApprovedPayrolls = db.Payrolls.Count(p => p.Status == "Approved"),
                    PaidPayrolls = db.Payrolls.Count(p => p.Status == "Paid"),
                    TotalPendingAmount = db.Payrolls.Where(p => p.Status == "Pending").Sum(p => (decimal?)p.NetSalary) ?? 0,
                    TotalPaidThisMonth = db.Payrolls.Where(p => p.Status == "Paid" && p.PaidDate >= startOfMonth && p.PaidDate <= endOfMonth).Sum(p => (decimal?)p.NetSalary) ?? 0,
                    RecentPayrolls = db.Payrolls
                        .OrderByDescending(p => p.CreatedDate)
                        .Take(10)
                        .Select(p => new PayrollHistoryViewModel
                        {
                            Id = p.Id,
                            StaffName = p.Staff.Fullname,
                            Role = p.Staff.Type == "W" ? "Waiter" : p.Staff.Type == "D" ? "Driver" : p.Staff.Type == "C" ? "Chef" : p.Staff.Type == "CL" ? "Cleaner" : p.Staff.Type == "M" ? "Manager" : p.Staff.Type == "A" ? "Assessor" : "Staff",
                            PeriodStart = p.PeriodStart,
                            PeriodEnd = p.PeriodEnd,
                            DaysWorked = p.DaysWorked,
                            BaseSalary = p.BaseSalary,
                            BonusAmount = p.BonusAmount,
                            DeductionAmount = p.DeductionAmount,
                            NetSalary = p.NetSalary,
                            Status = p.Status,
                            CreatedDate = p.CreatedDate,
                            CreatedByName = p.CreatedByUser.Fullname,
                            ApprovedDate = p.ApprovedDate,
                            ApprovedByName = p.ApprovedByUser != null ? p.ApprovedByUser.Fullname : null,
                            PaidDate = p.PaidDate,
                            PaymentReference = p.PaymentReference
                        }).ToList()
                };

                return View(dashboardModel);
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Error loading payroll dashboard: " + ex.Message;
                return RedirectToAction("Index");
            }
        }

        // GET: Payroll Settings
        [Authorize(Roles = "Admin")]
        public ActionResult PayrollSettings()
        {
            try
            {
                var currentUserId = GetCurrentUserId();
                EnsureDefaultPayrollSettings();

                var settings = db.PayrollSettings
                    .Where(ps => ps.IsActive)
                    .Select(ps => new PayrollSettingsViewModel
                    {
                        Id = ps.Id,
                        UserId = ps.UserId,
                        StaffName = ps.Staff.Fullname,
                        Role = ps.Staff.Type == "W" ? "Waiter" : ps.Staff.Type == "D" ? "Driver" : ps.Staff.Type == "C" ? "Chef" : ps.Staff.Type == "CL" ? "Cleaner" : ps.Staff.Type == "M" ? "Manager" : ps.Staff.Type == "A" ? "Assessor" : "Staff",
                        DailyRate = ps.DailyRate,
                        BonusAmount = ps.BonusAmount,
                        DeductionAmount = ps.DeductionAmount,
                        BonusDescription = ps.BonusDescription,
                        DeductionDescription = ps.DeductionDescription,
                        IsActive = ps.IsActive,
                        LastUpdated = ps.LastUpdated,
                        UpdatedByName = ps.UpdatedByUser.Fullname
                    }).ToList();

                // Get staff without payroll settings
                var staffWithoutSettings = db.Users
                    .Where(u => db.Userroles.Any(ur => ur.UserId == u.Id && (ur.RoleId == 3 || ur.RoleId == 5)) &&
                               !db.PayrollSettings.Any(ps => ps.UserId == u.Id && ps.IsActive))
                    .Select(u => new PayrollSettingsViewModel
                    {
                        UserId = u.Id,
                        StaffName = u.Fullname,
                        Role = db.Userroles.Where(ur => ur.UserId == u.Id)
                              .Select(ur => ur.RoleId == 3 ? "Driver" : ur.RoleId == 5 ? "Waiter" : ur.RoleId == 2 ? "Manager" : ur.RoleId == 4 ? "Chef" : ur.RoleId == 6 ? "Cleaner" : ur.RoleId == 7 ? "Assessor" : "Staff").FirstOrDefault(),
                        DailyRate = 0,
                        IsActive = false
                    }).ToList();

                ViewBag.StaffWithoutSettings = staffWithoutSettings;
                return View(settings);
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Error loading payroll settings: " + ex.Message;
                return RedirectToAction("Index");
            }
        }

        // Helper method to ensure default payroll settings exist
        private void EnsureDefaultPayrollSettings()
        {
            try
            {
                var currentUserId = GetCurrentUserId();
                
                // Check if we have staff without payroll settings
                var staffWithoutSettings = db.Users
                    .Where(u => db.Userroles.Any(ur => ur.UserId == u.Id) &&
                               !db.PayrollSettings.Any(ps => ps.UserId == u.Id && ps.IsActive))
                    .ToList();

                foreach (var staff in staffWithoutSettings)
                {
                    var defaultSetting = new PayrollSettings
                    {
                        UserId = staff.Id,
                        DailyRate = 500.00m, // Default daily rate
                        BonusAmount = 0,
                        DeductionAmount = 0,
                        IsActive = true,
                        LastUpdated = DateTime.Now,
                        UpdatedByUserId = currentUserId
                    };
                    db.PayrollSettings.Add(defaultSetting);
                }

                if (staffWithoutSettings.Any())
                {
                    db.SaveChanges();
                }
            }
            catch (Exception)
            {
                // Silently fail to avoid disrupting the main flow
            }
        }

        // Helper method to calculate payroll based on days worked - FIXED CALCULATIONS
        private ProcessPayrollViewModel CalculatePayroll(int userId, PayrollSettings settings)
        {
            var staff = db.Users.FirstOrDefault(u => u.Id == userId);
            var role = db.Userroles.Where(ur => ur.UserId == userId && (ur.RoleId == 3 || ur.RoleId == 5 || ur.RoleId == 6 || ur.RoleId == 7))
              .Select(ur => ur.RoleId == 3 ? "Driver" : ur.RoleId == 5 ? "Waiter" : ur.RoleId == 6 ? "Chef" : "Cleaner").FirstOrDefault();

            // Get the last 30 days of work
            var endDate = DateTime.Today;
            var startDate = endDate.AddDays(-30);

            // Count days worked in this period
            var daysWorked = db.TimeTrackings
                .Count(t => t.UserId == userId && 
                           t.WorkDate >= startDate && 
                           t.WorkDate <= endDate && 
                           t.Status == "Clocked Out");

            // Ensure at least 1 day worked for calculation purposes
            daysWorked = Math.Max(1, daysWorked);

            // Calculate base salary based on actual days worked
            decimal dailyRate = settings.DailyRate;
            decimal baseSalary = dailyRate * daysWorked;
            decimal bonusAmount = settings.BonusAmount;
            decimal deductionAmount = settings.DeductionAmount;
            
            // Calculate tax deductions based on monthly equivalent salary
            // This ensures fair tax calculation regardless of days worked
            decimal monthlyEquivalentSalary = dailyRate * 30;
            
            // Calculate monthly tax amounts first, then convert to daily rates
            decimal monthlyPAYE = PayrollSettingsViewModel.CalculatePAYE(monthlyEquivalentSalary);
            decimal monthlyUIF = PayrollSettingsViewModel.CalculateUIF(monthlyEquivalentSalary);
            
            // Convert to daily rates and apply to actual days worked
            decimal dailyPAYERate = monthlyPAYE / 30;
            decimal dailyUIFRate = monthlyUIF / 30;
            
            // Apply tax rates to actual days worked
            decimal paye = Math.Round(dailyPAYERate * daysWorked, 2);
            decimal uif = Math.Round(dailyUIFRate * daysWorked, 2);
            
            // Calculate net salary
            decimal totalDeductions = paye + uif + deductionAmount;
            decimal netSalary = baseSalary + bonusAmount - totalDeductions;
            
            // Log calculation details for debugging (remove in production)
            System.Diagnostics.Debug.WriteLine($"Payroll Calculation for {staff?.Fullname}:");
            System.Diagnostics.Debug.WriteLine($"Daily Rate: {dailyRate}, Days Worked: {daysWorked}");
            System.Diagnostics.Debug.WriteLine($"Monthly Equivalent: {monthlyEquivalentSalary}");
            System.Diagnostics.Debug.WriteLine($"Monthly PAYE: {monthlyPAYE}, Daily PAYE Rate: {dailyPAYERate}");
            System.Diagnostics.Debug.WriteLine($"Monthly UIF: {monthlyUIF}, Daily UIF Rate: {dailyUIFRate}");
            System.Diagnostics.Debug.WriteLine($"Final PAYE: {paye}, Final UIF: {uif}");
            System.Diagnostics.Debug.WriteLine($"Net Salary: {netSalary}");

            // Create payroll model
            var model = new ProcessPayrollViewModel
            {
                UserId = userId,
                StaffName = staff?.Fullname ?? "Unknown",
                Role = role ?? "Unknown",
                PeriodStart = startDate,
                PeriodEnd = endDate,
                DaysWorked = daysWorked,
                DailyRate = dailyRate,
                BaseSalary = baseSalary,
                BonusAmount = bonusAmount,
                DeductionAmount = deductionAmount,
                PAYE = paye,
                UIF = uif,
                NetSalary = netSalary,
                BonusDescription = settings.BonusDescription,
                DeductionDescription = settings.DeductionDescription
            };

            return model;
        }
        
        // Test method to validate payroll calculations (remove in production)
        [HttpGet]
        [Authorize(Roles = "Admin")]
        public ActionResult TestPayrollCalculations()
        {
            try
            {
                // Test case: Zethembe Mbanjwa scenario
                decimal dailyRate = 2000.00m;
                int daysWorked = 11;
                decimal bonus = 50.00m;
                decimal deductions = 50.00m;
                
                decimal expectedBaseSalary, expectedPAYE, expectedUIF, expectedNetSalary;
                PayrollSettingsViewModel.ValidatePayrollCalculation(dailyRate, daysWorked, bonus, deductions, 
                    out expectedBaseSalary, out expectedPAYE, out expectedUIF, out expectedNetSalary);
                
                // Calculate UIF manually for verification
                decimal monthlyEquivalent = dailyRate * 30;
                decimal monthlyUIF = monthlyEquivalent * 0.01m; // 1%
                decimal dailyUIFRate = monthlyUIF / 30;
                decimal calculatedUIF = dailyUIFRate * daysWorked;
                
                var testResults = new
                {
                    DailyRate = dailyRate,
                    DaysWorked = daysWorked,
                    Bonus = bonus,
                    Deductions = deductions,
                    ExpectedBaseSalary = expectedBaseSalary,
                    ExpectedPAYE = expectedPAYE,
                    ExpectedUIF = expectedUIF,
                    ExpectedNetSalary = expectedNetSalary,
                    MonthlyEquivalent = monthlyEquivalent,
                    AnnualEquivalent = monthlyEquivalent * 12,
                    UIFBreakdown = new
                    {
                        MonthlyUIF = monthlyUIF,
                        DailyUIFRate = dailyUIFRate,
                        CalculatedUIF = calculatedUIF
                    }
                };
                
                return Json(testResults, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { Error = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        // POST: Update Payroll Settings
        [HttpPost]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public ActionResult UpdatePayrollSettings(int userId, decimal dailyRate, decimal bonusAmount, decimal deductionAmount, string bonusDescription, string deductionDescription)
        {
            try
            {
                var currentUserId = GetCurrentUserId();
                var existingSetting = db.PayrollSettings.FirstOrDefault(ps => ps.UserId == userId && ps.IsActive);

                if (existingSetting != null)
                {
                    existingSetting.DailyRate = dailyRate;
                    existingSetting.BonusAmount = bonusAmount;
                    existingSetting.DeductionAmount = deductionAmount;
                    existingSetting.BonusDescription = bonusDescription;
                    existingSetting.DeductionDescription = deductionDescription;
                    existingSetting.LastUpdated = DateTime.Now;
                    existingSetting.UpdatedByUserId = currentUserId;
                }
                else
                {
                    var newSetting = new PayrollSettings
                    {
                        UserId = userId,
                        DailyRate = dailyRate,
                        BonusAmount = bonusAmount,
                        DeductionAmount = deductionAmount,
                        BonusDescription = bonusDescription,
                        DeductionDescription = deductionDescription,
                        IsActive = true,
                        LastUpdated = DateTime.Now,
                        UpdatedByUserId = currentUserId
                    };
                    db.PayrollSettings.Add(newSetting);
                }

                db.SaveChanges();
                TempData["Success"] = "Payroll settings updated successfully.";
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Error updating payroll settings: " + ex.Message;
            }

            return RedirectToAction("PayrollSettings");
        }

        // GET: Process Payroll
        [Authorize(Roles = "Admin")]
        public ActionResult ProcessPayroll(int? userId)
        {
            try
            {
                PopulateStaffDropdown();

                if (userId.HasValue)
                {
                    var staff = db.Users.FirstOrDefault(u => u.Id == userId.Value);
                    var payrollSettings = db.PayrollSettings.FirstOrDefault(ps => ps.UserId == userId.Value && ps.IsActive);

                    if (staff == null)
                    {
                        TempData["Error"] = "Staff member not found.";
                        return RedirectToAction("PayrollSettings");
                    }

                    if (payrollSettings == null)
                    {
                        TempData["Error"] = "Please set up payroll settings for this staff member first.";
                        return RedirectToAction("PayrollSettings");
                    }

                    // Calculate payroll based on days worked
                    var payrollData = CalculatePayroll(userId.Value, payrollSettings);
                    return View(payrollData);
                }

                return View(new ProcessPayrollViewModel());
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Error loading payroll processing: " + ex.Message;
                return RedirectToAction("PayrollSettings");
            }
        }

        // POST: Process Payroll
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public ActionResult ProcessPayroll(ProcessPayrollViewModel model, string notes)
        {
            try
            {
                var currentUserId = GetCurrentUserId();
                var staff = db.Users.FirstOrDefault(u => u.Id == model.UserId);
                if (staff == null)
                {
                    TempData["Error"] = "Staff member not found.";
                    return RedirectToAction("ProcessPayroll");
                }

                // Create payroll record
                var payroll = new Payroll
                {
                    UserId = model.UserId,
                    PeriodStart = model.PeriodStart,
                    PeriodEnd = model.PeriodEnd,
                    DaysWorked = model.DaysWorked,
                    DailyRate = model.DailyRate,
                    BaseSalary = model.BaseSalary,
                    BonusAmount = model.BonusAmount,
                    DeductionAmount = model.DeductionAmount,
                    PAYE = model.PAYE,
                    UIF = model.UIF,
                    NetSalary = model.NetSalary,
                    BonusDescription = model.BonusDescription,
                    DeductionDescription = model.DeductionDescription,
                    Notes = notes,
                    Status = "Pending",
                    CreatedDate = DateTime.Now,
                    CreatedByUserId = currentUserId
                };

                db.Payrolls.Add(payroll);
                db.SaveChanges();

                // Create payroll items
                if (model.PayrollItems != null && model.PayrollItems.Any())
                {
                    foreach (var item in model.PayrollItems)
                    {
                        var payrollItem = new PayrollItem
                        {
                            PayrollId = payroll.Id,
                            ItemType = item.ItemType,
                            Description = item.Description,
                            Amount = item.Amount,
                            WorkDate = item.WorkDate,
                            Hours = item.Hours
                        };
                        db.PayrollItems.Add(payrollItem);
                    }
                    db.SaveChanges();
                }

                TempData["Success"] = $"Payroll processed successfully for {staff.Fullname}. Net salary: R{model.NetSalary:N2}";
                return RedirectToAction("PayrollHistory");
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Error processing payroll: " + ex.Message;
                return RedirectToAction("ProcessPayroll");
            }
        }

        // POST: Process Payroll for ALL staff (last 30 days)
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public ActionResult ProcessPayrollAll(string notes)
        {
            try
            {
                var currentUserId = GetCurrentUserId();
                var staffList = db.Users
                    .Where(u => db.Userroles.Any(ur => ur.UserId == u.Id && (ur.RoleId == 3 || ur.RoleId == 5 || ur.RoleId == 6 || ur.RoleId == 7)))
                    .ToList();

                int processedCount = 0;
                decimal totalAmount = 0;

                foreach (var staff in staffList)
                {
                    // Get payroll settings
                    var settings = db.PayrollSettings
                        .FirstOrDefault(ps => ps.UserId == staff.Id && ps.IsActive);

                    if (settings == null)
                    {
                        // Create default settings
                        settings = new PayrollSettings
                        {
                            UserId = staff.Id,
                            DailyRate = 500.00m, // Default daily rate
                            BonusAmount = 0,
                            DeductionAmount = 0,
                            IsActive = true,
                            LastUpdated = DateTime.Now,
                            UpdatedByUserId = currentUserId
                        };
                        db.PayrollSettings.Add(settings);
                        db.SaveChanges();
                    }

                    // Calculate payroll
                    var payrollModel = CalculatePayroll(staff.Id, settings);
                    
                    // Create payroll record
                    var payroll = new Payroll
                    {
                        UserId = staff.Id,
                        PeriodStart = payrollModel.PeriodStart,
                        PeriodEnd = payrollModel.PeriodEnd,
                        DaysWorked = payrollModel.DaysWorked,
                        DailyRate = payrollModel.DailyRate,
                        BaseSalary = payrollModel.BaseSalary,
                        BonusAmount = payrollModel.BonusAmount,
                        DeductionAmount = payrollModel.DeductionAmount,
                        PAYE = payrollModel.PAYE,
                        UIF = payrollModel.UIF,
                        NetSalary = payrollModel.NetSalary,
                        BonusDescription = settings.BonusDescription,
                        DeductionDescription = settings.DeductionDescription,
                        Notes = notes,
                        Status = "Pending",
                        CreatedDate = DateTime.Now,
                        CreatedByUserId = currentUserId
                    };

                    db.Payrolls.Add(payroll);
                    processedCount++;
                    totalAmount += payrollModel.NetSalary;
                }

                db.SaveChanges();

                TempData["Success"] = $"Bulk payroll processed successfully for {processedCount} staff members. Total amount: R{totalAmount:N2}";
                return RedirectToAction("PayrollHistory");
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Error processing bulk payroll: " + ex.Message;
                return RedirectToAction("ProcessPayroll");
            }
        }

        // Helper method to get current user ID
        private int GetCurrentUserId()
        {
            var currentUser = db.Users.FirstOrDefault(x => x.Email == User.Identity.Name);
            return currentUser != null ? currentUser.Id : 1; // Default to admin if not found
        }

        // Helper method to populate staff dropdown
        private void PopulateStaffDropdown()
        {
            var staff = db.Users
                .Where(u => db.Userroles.Any(ur => ur.UserId == u.Id && (ur.RoleId == 3 || ur.RoleId == 5 || ur.RoleId == 6 || ur.RoleId == 7)))
                .Select(u => new SelectListItem
                {
                    Value = u.Id.ToString(),
                    Text = u.Fullname + " (" + (db.Userroles.Where(ur => ur.UserId == u.Id && (ur.RoleId == 3 || ur.RoleId == 5 || ur.RoleId == 6 || ur.RoleId == 7))
                                                .Select(ur => ur.RoleId == 3 ? "Driver" : ur.RoleId == 5 ? "Waiter" : ur.RoleId == 6 ? "Chef" : "Cleaner").FirstOrDefault()) + ")"
                }).ToList();

            ViewBag.StaffOptions = staff;
        }

        #endregion

        // Diagnostic action to test database and model compatibility
        [Authorize(Roles = "Admin")]
        public ActionResult TestDatabaseConnection()
        {
            try
            {
                var result = new
                {
                    Success = true,
                    Message = "Database connection test",
                    Timestamp = DateTime.Now,
                    Tests = new List<object>()
                };

                // Test 1: Basic database connection
                try
                {
                    var userCount = db.Users.Count();
                    result.Tests.Add(new { Test = "Basic Connection", Success = true, Message = $"Connected successfully. Users count: {userCount}" });
                }
                catch (Exception ex)
                {
                    result.Tests.Add(new { Test = "Basic Connection", Success = false, Message = ex.Message });
                }

                // Test 2: Check if Payroll table has new columns
                try
                {
                    var payrollCount = db.Payrolls.Count();
                    result.Tests.Add(new { Test = "Payroll Table", Success = true, Message = $"Payroll table accessible. Count: {payrollCount}" });
                }
                catch (Exception ex)
                {
                    result.Tests.Add(new { Test = "Payroll Table", Success = false, Message = ex.Message });
                }

                // Test 3: Check if PayrollItem table has new columns
                try
                {
                    var payrollItemCount = db.PayrollItems.Count();
                    result.Tests.Add(new { Test = "PayrollItem Table", Success = true, Message = $"PayrollItem table accessible. Count: {payrollItemCount}" });
                }
                catch (Exception ex)
                {
                    result.Tests.Add(new { Test = "PayrollItem Table", Success = false, Message = ex.Message });
                }

                // Test 4: Try to create a test Payroll record
                try
                {
                    var testPayroll = new Payroll
                    {
                        UserId = 1,
                        PeriodStart = DateTime.Today,
                        PeriodEnd = DateTime.Today,
                        DaysWorked = 1,
                        DailyRate = 100,
                        BaseSalary = 100,
                        NetSalary = 100,
                        Status = "Test",
                        CreatedDate = DateTime.Now,
                        CreatedByUserId = 1,
                        ProcessedDate = DateTime.Now,
                        ProcessedByUserId = 1,
                        IsActive = true
                    };
                    
                    db.Payrolls.Add(testPayroll);
                    db.SaveChanges();
                    
                    // Clean up test record
                    db.Payrolls.Remove(testPayroll);
                    db.SaveChanges();
                    
                    result.Tests.Add(new { Test = "Payroll Insert/Delete", Success = true, Message = "Successfully created and deleted test payroll record" });
                }
                catch (Exception ex)
                {
                    result.Tests.Add(new { Test = "Payroll Insert/Delete", Success = false, Message = ex.Message });
                }

                return Json(result, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { Success = false, Message = ex.Message, InnerException = ex.InnerException?.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        // Force database initialization to trigger automatic migrations
        [Authorize(Roles = "Admin")]
        public ActionResult InitializeDatabase()
        {
            try
            {
                // Force database initialization which will trigger automatic migrations
                var context = new Db();
                context.Database.Initialize(force: false);
                
                // Test if the new columns are accessible
                var testPayroll = new Payroll
                {
                    UserId = 1,
                    PeriodStart = DateTime.Today,
                    PeriodEnd = DateTime.Today,
                    DaysWorked = 1,
                    DailyRate = 100,
                    BaseSalary = 100,
                    NetSalary = 100,
                    Status = "Test",
                    CreatedDate = DateTime.Now,
                    CreatedByUserId = 1,
                    ProcessedDate = DateTime.Now,
                    ProcessedByUserId = 1,
                    IsActive = true
                };
                
                context.Payrolls.Add(testPayroll);
                context.SaveChanges();
                
                // Clean up
                context.Payrolls.Remove(testPayroll);
                context.SaveChanges();
                
                TempData["Success"] = "Database initialized successfully. New columns are now available.";
                return RedirectToAction("PayrollDashboard");
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Database initialization failed: " + ex.Message;
                if (ex.InnerException != null)
                {
                    TempData["Error"] += " Inner exception: " + ex.InnerException.Message;
                }
                return RedirectToAction("PayrollDashboard");
            }
        }

        // Manual database fix using raw SQL
        [Authorize(Roles = "Admin")]
        public ActionResult FixDatabaseSchema()
        {
            try
            {
                var connection = db.Database.Connection;
                connection.Open();
                
                using (var command = connection.CreateCommand())
                {
                    // Check if Payroll table exists and add missing columns
                    command.CommandText = @"
                        IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'Payrolls' AND COLUMN_NAME = 'ProcessedDate')
                        BEGIN
                            ALTER TABLE Payrolls ADD ProcessedDate DATETIME NULL;
                        END";
                    command.ExecuteNonQuery();
                    
                    command.CommandText = @"
                        IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'Payrolls' AND COLUMN_NAME = 'ProcessedByUserId')
                        BEGIN
                            ALTER TABLE Payrolls ADD ProcessedByUserId INT NULL;
                        END";
                    command.ExecuteNonQuery();
                    
                    command.CommandText = @"
                        IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'Payrolls' AND COLUMN_NAME = 'IsActive')
                        BEGIN
                            ALTER TABLE Payrolls ADD IsActive BIT NOT NULL DEFAULT 1;
                        END";
                    command.ExecuteNonQuery();
                    
                    // Check if PayrollItem table exists and add missing columns
                    command.CommandText = @"
                        IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'PayrollItems' AND COLUMN_NAME = 'IsActive')
                        BEGIN
                            ALTER TABLE PayrollItems ADD IsActive BIT NOT NULL DEFAULT 1;
                        END";
                    command.ExecuteNonQuery();
                }
                
                connection.Close();
                
                TempData["Success"] = "Database schema fixed successfully. Missing columns have been added.";
                return RedirectToAction("PayrollDashboard");
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Database schema fix failed: " + ex.Message;
                if (ex.InnerException != null)
                {
                    TempData["Error"] += " Inner exception: " + ex.InnerException.Message;
                }
                return RedirectToAction("PayrollDashboard");
            }
        }

        [Authorize(Roles = "Admin")]
        public ActionResult PayrollHistory(int? staffId)
        {
            try
            {
                // Get all staff members for dropdown
                var staffMembers = db.Users
                    .Where(u => u.Type == "W" || u.Type == "D") // Waiters and Drivers
                    .OrderBy(u => u.Fullname)
                    .ToList();

                ViewBag.StaffMembers = new SelectList(staffMembers, "Id", "Fullname", staffId);

                // If staffId is provided, get their payroll history
                if (staffId.HasValue)
                {
                    var payrollHistory = db.Payrolls
                        .Where(p => p.UserId == staffId.Value)
                        .OrderByDescending(p => p.PeriodStart)
                        .ToList();

                    var staffMember = staffMembers.FirstOrDefault(s => s.Id == staffId.Value);
                    ViewBag.SelectedStaffName = staffMember?.Fullname ?? "Unknown Staff";

                    return View(payrollHistory);
                }

                // If no staffId, show all payroll history
                var allPayrollHistory = db.Payrolls
                    .OrderByDescending(p => p.PeriodStart)
                    .ToList();

                ViewBag.SelectedStaffName = "All Staff";
                return View(allPayrollHistory);
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Error loading payroll history: " + ex.Message;
                return RedirectToAction("PayrollDashboard");
            }
        }



        // Export Payroll History to CSV
        [Authorize(Roles = "Admin")]
        [HttpPost]
        public ActionResult ExportPayrollHistoryToCsv(int? staffId)
        {
            try
            {
                var payrollData = GetPayrollDataForExport(staffId);
                var fileName = $"PayrollHistory_{DateTime.Now:yyyyMMdd_HHmmss}.csv";
                
                return File(GenerateCsvFile(payrollData), "text/csv", fileName);
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Error exporting to CSV: " + ex.Message;
                return RedirectToAction("PayrollHistory", new { staffId });
            }
        }

        // Helper method to get payroll data for export
        private List<PayrollExportViewModel> GetPayrollDataForExport(int? staffId)
        {
            var query = db.Payrolls.AsQueryable();
            
            if (staffId.HasValue)
            {
                query = query.Where(p => p.UserId == staffId.Value);
            }

            var payrollData = query
                .Include(p => p.Staff)
                .Include(p => p.CreatedByUser)
                .Include(p => p.ApprovedByUser)
                .OrderByDescending(p => p.PeriodStart)
                .ToList()
                .Select(p => new PayrollExportViewModel
                {
                    StaffName = p.Staff?.Fullname ?? "Unknown",
                    Role = p.Staff?.Type == "W" ? "Waiter" : p.Staff?.Type == "D" ? "Driver" : "Unknown",
                    PeriodStart = p.PeriodStart,
                    PeriodEnd = p.PeriodEnd,
                    DaysWorked = p.DaysWorked,
                    DailyRate = p.DailyRate,
                    BaseSalary = p.BaseSalary,
                    BonusAmount = p.BonusAmount,
                    DeductionAmount = p.DeductionAmount,
                    NetSalary = p.NetSalary,
                    Status = p.Status,
                    CreatedDate = p.CreatedDate,
                    CreatedBy = p.CreatedByUser?.Fullname ?? "Unknown",
                    ApprovedDate = p.ApprovedDate,
                    ApprovedBy = p.ApprovedByUser?.Fullname ?? "Not Approved",
                    PaidDate = p.PaidDate,
                    PaymentReference = p.PaymentReference ?? "N/A"
                }).ToList();

            return payrollData;
        }



        // Generate CSV file
        private byte[] GenerateCsvFile(List<PayrollExportViewModel> payrollData)
        {
            using (var memoryStream = new MemoryStream())
            using (var writer = new StreamWriter(memoryStream))
            {
                // Write headers
                var headers = new[]
                {
                    "Staff Name", "Role", "Period Start", "Period End", "Days Worked", "Daily Rate",
                    "Base Salary", "Bonus Amount", "Deduction Amount", "Net Salary", "Status",
                    "Created Date", "Created By", "Approved Date", "Approved By", "Paid Date", "Payment Reference"
                };
                writer.WriteLine(string.Join(",", headers.Select(h => $"\"{h}\"")));

                // Write data
                foreach (var data in payrollData)
                {
                    var row = new[]
                    {
                        data.StaffName,
                        data.Role,
                        data.PeriodStart.ToString("dd/MM/yyyy"),
                        data.PeriodEnd.ToString("dd/MM/yyyy"),
                        data.DaysWorked.ToString(),
                        data.DailyRate.ToString("N2"),
                        data.BaseSalary.ToString("N2"),
                        data.BonusAmount.ToString("N2"),
                        data.DeductionAmount.ToString("N2"),
                        data.NetSalary.ToString("N2"),
                        data.Status,
                        data.CreatedDate.ToString("dd/MM/yyyy HH:mm"),
                        data.CreatedBy,
                        data.ApprovedDate?.ToString("dd/MM/yyyy HH:mm") ?? "N/A",
                        data.ApprovedBy,
                        data.PaidDate?.ToString("dd/MM/yyyy HH:mm") ?? "N/A",
                        data.PaymentReference
                    };
                    writer.WriteLine(string.Join(",", row.Select(cell => $"\"{cell}\"")));
                }

                writer.Flush();
                return memoryStream.ToArray();
            }
        }

        [Authorize(Roles = "Admin")]
        public ActionResult GetPayrollDetails(int id)
        {
            try
            {
                var payroll = db.Payrolls
                    .Include(p => p.Staff)
                    .Include(p => p.PayrollItems)
                    .FirstOrDefault(p => p.Id == id);

                if (payroll == null)
                {
                    return Content("<div class='alert alert-danger'>Payroll record not found.</div>");
                }

                return PartialView("_PayrollDetails", payroll);
            }
            catch (Exception ex)
            {
                return Content($"<div class='alert alert-danger'>Error loading payroll details: {ex.Message}</div>");
            }
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public JsonResult MarkPayrollAsPaid(int id)
        {
            try
            {
                var payroll = db.Payrolls.Find(id);
                if (payroll == null)
                {
                    return Json(new { success = false, message = "Payroll record not found." });
                }

                payroll.Status = "Paid";
                payroll.PaidDate = DateTime.Now;
                db.SaveChanges();

                return Json(new { success = true, message = "Payroll marked as paid successfully." });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Error marking payroll as paid: " + ex.Message });
            }
        }

        // Manual database fix using raw SQL
        [Authorize(Roles = "Admin")]
        public ActionResult PrintPayroll(int id)
        {
            try
            {
                var payroll = db.Payrolls
                    .Include(p => p.Staff)
                    .Include(p => p.PayrollItems)
                    .FirstOrDefault(p => p.Id == id);

                if (payroll == null)
                {
                    TempData["Error"] = "Payroll record not found.";
                    return RedirectToAction("PayrollHistory");
                }

                return View(payroll);
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Error loading payroll for printing: " + ex.Message;
                return RedirectToAction("PayrollHistory");
            }
        }

        [Authorize(Roles = "Admin")]
        public ActionResult Chefs()
        {
            var users = (from u in db.Users
                         join ur in db.Userroles on u.Id equals ur.UserId
                         where ur.RoleId == 6
                         select u).ToList();
            return View(users);
        }

        [Authorize(Roles = "Admin")]
        public ActionResult Cleaners()
        {
            var users = (from u in db.Users
                         join ur in db.Userroles on u.Id equals ur.UserId
                         where ur.RoleId == 7
                         select u).ToList();
            return View(users);
        }

        [Authorize(Roles = "Admin")]
        public ActionResult SeedKitchenStaff()
        {
            try
            {
                // Ensure roles 6=Chef, 7=Cleaner exist
                if (!db.Roles.Any(r => r.Id == 6)) db.Roles.Add(new Role { Id = 6, Name = "Chef" });
                if (!db.Roles.Any(r => r.Id == 7)) db.Roles.Add(new Role { Id = 7, Name = "Cleaner" });
                db.SaveChanges();

                // Helper local function
                Action<string, string, int> ensureUser = (fullname, email, roleId) =>
                {
                    if (db.Users.Any(x => x.Email == email)) return;
                    var ur = new Userrole { RoleId = roleId };
                    db.Userroles.Add(ur);
                    db.SaveChanges();
                    var uid = ur.UserId;
                    db.Users.Add(new User
                    {
                        Id = uid,
                        Fullname = fullname,
                        Email = email,
                        Password = "Staff@123",
                        Phone = "",
                        Status = "Available",
                        Type = roleId == 6 ? "C" : "CL",
                        isBooked = false
                    });
                    db.SaveChanges();
                };

                // Two chefs
                ensureUser("Head Chef", "head.chef@restaurant.com", 6);
                ensureUser("Sous Chef", "sous.chef@restaurant.com", 6);
                // Two cleaners
                ensureUser("Senior Cleaner", "senior.cleaner@restaurant.com", 7);
                ensureUser("Junior Cleaner", "junior.cleaner@restaurant.com", 7);

                TempData["Success"] = "Chef and Cleaner roles/users seeded (if missing).";
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Seeding failed: " + ex.Message;
            }
            return RedirectToAction("Chefs");
        }

        // GET: Download Study Leave Attachment
        [Authorize(Roles = "Admin")]
        public ActionResult DownloadStudyLeaveAttachment(int id)
        {
            try
            {
                var leaveRequest = db.Leaves
                    .Include(l => l.User)
                    .FirstOrDefault(l => l.Id == id);

                if (leaveRequest == null)
                {
                    TempData["Error"] = "Leave request not found.";
                    return RedirectToAction("ViewLeaveRequests");
                }

                if (leaveRequest.LeaveType != "Study Leave" || string.IsNullOrEmpty(leaveRequest.Notes))
                {
                    TempData["Error"] = "No study leave attachment found for this request.";
                    return RedirectToAction("ProcessLeaveRequest", new { id });
                }

                // Extract file path from notes
                string filePath = null;
                var match = Regex.Match(leaveRequest.Notes, @"StudyProof:\s*([^\r\n]+)");
                if (match.Success)
                {
                    filePath = match.Groups[1].Value.Trim();
                }

                if (string.IsNullOrEmpty(filePath))
                {
                    TempData["Error"] = "No attachment file path found in the leave request.";
                    return RedirectToAction("ProcessLeaveRequest", new { id });
                }

                // Construct the full path
                string fullPath = Path.Combine(Server.MapPath("~/Images/Uploads"), filePath);
                
                if (!System.IO.File.Exists(fullPath))
                {
                    TempData["Error"] = "The attachment file could not be found on the server.";
                    return RedirectToAction("ProcessLeaveRequest", new { id });
                }

                // Get file info
                var file = new FileInfo(fullPath);
                string fileName = file.Name;
                string contentType = GetContentType(file.Extension);

                // Return the file
                return File(fullPath, contentType, fileName);
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Error downloading attachment: " + ex.Message;
                return RedirectToAction("ViewLeaveRequests");
            }
        }

        // Helper method to get content type
        private string GetContentType(string fileExtension)
        {
            switch (fileExtension.ToLower())
            {
                case ".pdf":
                    return "application/pdf";
                case ".jpg":
                case ".jpeg":
                    return "image/jpeg";
                case ".png":
                    return "image/png";
                case ".doc":
                    return "application/msword";
                case ".docx":
                    return "application/vnd.openxmlformats-officedocument.wordprocessingml.document";
                default:
                    return "application/octet-stream";
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public ActionResult ClockOutStaff(int timeTrackingId, string notes)
        {
            try
            {
                var timeRecord = db.TimeTrackings.Find(timeTrackingId);
                if (timeRecord == null)
                {
                    TempData["Error"] = "Time tracking record not found.";
                    return RedirectToAction("StaffAttendance");
                }

                if (timeRecord.Status != "Clocked In")
                {
                    TempData["Error"] = "Staff member is not currently clocked in.";
                    return RedirectToAction("StaffAttendance");
                }

                // Clock out the staff member
                timeRecord.ClockOutTime = DateTime.Now;
                timeRecord.Status = "Clocked Out";
                
                // Calculate total hours worked
                var totalHours = (decimal)(timeRecord.ClockOutTime.Value - timeRecord.ClockInTime).TotalHours;
                timeRecord.TotalHours = Math.Round(totalHours, 2);
                
                // Add admin notes if provided
                if (!string.IsNullOrWhiteSpace(notes))
                {
                    timeRecord.Notes = (string.IsNullOrEmpty(timeRecord.Notes) ? "" : timeRecord.Notes + " | ") + 
                                       "Admin clock-out: " + notes;
                }
                else
                {
                    timeRecord.Notes = (string.IsNullOrEmpty(timeRecord.Notes) ? "" : timeRecord.Notes + " | ") + 
                                       "Admin clock-out";
                }

                db.SaveChanges();

                // Update staff's total days worked (for leave calculations)
                var staffMember = db.Users.Find(timeRecord.UserId);
                if (staffMember != null)
                {
                    staffMember.TotalDaysWorked++;
                    db.SaveChanges();
                    
                    // Auto-update leave balance if enabled
                    AutoUpdateLeaveBalance(timeRecord.UserId);
                }

                TempData["Success"] = $"Successfully clocked out {staffMember?.Fullname ?? "staff member"} with {timeRecord.TotalHours} hours worked.";
                
                // Redirect back to the page they were on
                return RedirectToAction("StaffAttendance", new { 
                    startDate = Request.QueryString["startDate"], 
                    endDate = Request.QueryString["endDate"], 
                    staffId = Request.QueryString["staffId"] 
                });
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Error clocking out staff: " + ex.Message;
                return RedirectToAction("StaffAttendance");
            }
        }

        // Add this action to manage 2FA for staff
        [HttpGet]
        [Authorize(Roles = "Admin")]
        public ActionResult ManageStaff2FA(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(System.Net.HttpStatusCode.BadRequest);
            }
            
            // Get the staff member
            User user = db.Users.Find(id);
            if (user == null)
            {
                return HttpNotFound();
            }
            
            // Get the user's 2FA status
            bool has2FAEnabled = user.TwoFactorEnabled;
            TwoFactorAuth tfa = db.TwoFactorAuth.FirstOrDefault(t => t.UserId == user.Id && t.IsActive);
            
            // Get system setting for requiring 2FA
            var setting = db.SystemSettings.FirstOrDefault(s => s.SettingKey == "Require2FA");
            ViewBag.Require2FA = setting != null ? setting.SettingValue : "false";
            
            // Create the view model
            var model = new Staff2FAViewModel
            {
                UserId = user.Id,
                UserName = user.Fullname,
                Email = user.Email,
                TwoFactorEnabled = has2FAEnabled,
                HasSecretKey = tfa != null
            };
            
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public ActionResult ResetStaff2FA(int userId)
        {
            // Get the staff member
            User user = db.Users.Find(userId);
            if (user == null)
            {
                return HttpNotFound();
            }
            
            // Disable 2FA for the user
            user.TwoFactorEnabled = false;
            
            // Deactivate all existing 2FA records for the user
            var tfaRecords = db.TwoFactorAuth.Where(t => t.UserId == userId && t.IsActive);
            foreach (var tfa in tfaRecords)
            {
                tfa.IsActive = false;
            }
            
            db.SaveChanges();
            
            TempData["Success"] = $"Two-factor authentication has been reset for {user.Fullname}.";
            return RedirectToAction("ManageStaff2FA", new { id = userId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public ActionResult RequireStaff2FA(int userId, bool require)
        {
            // Get the staff member
            User user = db.Users.Find(userId);
            if (user == null)
            {
                return HttpNotFound();
            }
            
            // Update the system setting for requiring 2FA
            var setting = db.SystemSettings.FirstOrDefault(s => s.SettingKey == "Require2FA");
            if (setting == null)
            {
                setting = new SystemSetting
                {
                    SettingKey = "Require2FA",
                    SettingValue = require.ToString().ToLower(),
                    Description = "Require two-factor authentication for staff clock-in",
                    UpdatedBy = User.Identity.Name,
                    LastUpdated = DateTime.Now
                };
                db.SystemSettings.Add(setting);
            }
            else
            {
                setting.SettingValue = require.ToString().ToLower();
                setting.UpdatedBy = User.Identity.Name;
                setting.LastUpdated = DateTime.Now;
            }
            
            db.SaveChanges();
            
            TempData["Success"] = require 
                ? "Two-factor authentication is now required for all staff members." 
                : "Two-factor authentication is now optional for staff members.";
            
            return RedirectToAction("ManageStaff2FA", new { id = userId });
        }

        [HttpGet]
        [Authorize(Roles = "Admin")]
        public ActionResult Security()
        {
            try
            {
                // Get system setting for requiring 2FA
                bool require2FA = false;
                try
                {
                    var require2FASetting = db.SystemSettings.FirstOrDefault(s => s.SettingKey == "Require2FA");
                    require2FA = require2FASetting != null ? require2FASetting.SettingValue.ToLower() == "true" : false;
                }
                catch
                {
                    // If SystemSettings table doesn't exist or has issues, default to false
                    require2FA = false;
                }
                ViewBag.Require2FA = require2FA;
                
                // Get count of users with 2FA enabled
                int totalUsers = 0;
                int usersWithTwoFactor = 0;
                try
                {
                    totalUsers = db.Users.Count(u => u.Type == "W" || u.Type == "D" || u.Type == "C" || u.Type == "CL");
                    usersWithTwoFactor = db.Users.Count(u => u.TwoFactorEnabled && (u.Type == "W" || u.Type == "D" || u.Type == "C" || u.Type == "CL"));
                }
                catch
                {
                    // If there's an issue with user counts, default to 0
                    totalUsers = 0;
                    usersWithTwoFactor = 0;
                }
                
                ViewBag.TotalUsers = totalUsers;
                ViewBag.UsersWithTwoFactor = usersWithTwoFactor;
                ViewBag.TwoFactorPercentage = totalUsers > 0 ? (int)((double)usersWithTwoFactor / totalUsers * 100) : 0;
                
                // Get recent 2FA activities
                List<TwoFactorActivityViewModel> recentTwoFactorActivities = new List<TwoFactorActivityViewModel>();
                try
                {
                    recentTwoFactorActivities = db.TwoFactorAuth
                        .Where(t => t.IsActive && t.User != null && t.LastUsedDate.HasValue)
                        .OrderByDescending(t => t.LastUsedDate)
                        .Take(10)
                        .Select(t => new TwoFactorActivityViewModel
                        {
                            Name = t.User.Fullname ?? "Unknown",
                            Email = t.User.Email ?? "No Email",
                            LastUsed = t.LastUsedDate,
                            Type = t.User.Type == "W" ? "Waiter" : t.User.Type == "D" ? "Driver" : t.User.Type == "C" ? "Chef" : "Cleaner"
                        })
                        .ToList();
                }
                catch
                {
                    // If there's an issue with 2FA activities, default to empty list
                    recentTwoFactorActivities = new List<TwoFactorActivityViewModel>();
                }
                
                ViewBag.RecentTwoFactorActivities = recentTwoFactorActivities;
                
                return View();
            }
            catch (Exception ex)
            {
                // Log the error (you might want to add proper logging here)
                TempData["Error"] = "Error loading security settings: " + ex.Message;
                return RedirectToAction("Index");
            }
        }

        // Use Case 10: Manage Communication
        [Authorize(Roles = "Admin")]
        [HttpGet]
        public ActionResult Communications()
        {
            var notifications = db.Notifications
                .OrderByDescending(n => n.CreatedDate)
                .Take(100)
                .ToList();
            return View(notifications);
        }

        [Authorize(Roles = "Admin")]
        [HttpGet]
        public ActionResult CreateNotification()
        {
            // Get staff users with their emails
            var staffUsers = db.Users
                .Where(u => u.Type == "W" || u.Type == "D" || u.Type == "C" || u.Type == "CL")
                .OrderBy(u => u.Fullname)
                .ToList();
            
            // Create staff options for dropdown
            ViewBag.StaffOptions = staffUsers
                .Select(u => new SelectListItem { 
                    Value = u.Id.ToString(), 
                    Text = u.Fullname + " (" + u.GetUserTypeDisplay() + ")" 
                })
                .ToList();
                
            // Provide the full user objects for email mapping
            ViewBag.StaffWithEmails = staffUsers;
            
            return View(new Notification());
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult CreateNotification(Notification model)
        {
            // Get staff users with their emails for post-back scenarios
            var staffUsers = db.Users
                .Where(u => u.Type == "W" || u.Type == "D" || u.Type == "C" || u.Type == "CL")
                .OrderBy(u => u.Fullname)
                .ToList();
            
            ViewBag.StaffOptions = staffUsers
                .Select(u => new SelectListItem { 
                    Value = u.Id.ToString(), 
                    Text = u.Fullname + " (" + u.GetUserTypeDisplay() + ")" 
                })
                .ToList();
                
            ViewBag.StaffWithEmails = staffUsers;
            var currentUser = db.Users.FirstOrDefault(x => x.Email == User.Identity.Name);
            if (currentUser == null)
            {
                TempData["Error"] = "User not found.";
                return View(model);
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            model.CreatedByUserId = currentUser.Id;
            model.Status = "Draft";
            db.Notifications.Add(model);
            db.SaveChanges();

            // If "Send Now" was clicked, SaveAsDraft will be false. Send immediately.
            if (!model.SaveAsDraft)
            {
                var n = db.Notifications.Find(model.Id);
                if (n == null)
                {
                    TempData["Error"] = "Notification not found after creation.";
                    return RedirectToAction("Communications");
                }

                // Build recipient list (same logic as SendNotification)
                List<string> recipients = new List<string>();
                if (n.RecipientType == "All")
                {
                    recipients = db.Users
                        .Where(u => u.Type == "W" || u.Type == "D" || u.Type == "C" || u.Type == "CL")
                        .Select(u => u.Email)
                        .Where(e => e != null && e != "")
                        .Distinct()
                        .ToList();
                }

                else if (n.RecipientType == "Emails" && !string.IsNullOrWhiteSpace(n.RecipientEmails))
                {
                    recipients = n.RecipientEmails
                        .Replace("\r", "\n")
                        .Split(new[] { '\n', ',' }, StringSplitOptions.RemoveEmptyEntries)
                        .Select(e => e.Trim())
                        .Where(e => !string.IsNullOrWhiteSpace(e))
                        .Distinct()
                        .ToList();
                }
                else if (n.RecipientType == "Users" && !string.IsNullOrWhiteSpace(n.RecipientUserIds))
                {
                    var ids = n.RecipientUserIds
                        .Split(new[] { ',', '\n' }, StringSplitOptions.RemoveEmptyEntries)
                        .Select(s => s.Trim())
                        .Where(s => int.TryParse(s, out _))
                        .Select(int.Parse)
                        .ToList();
                    recipients = db.Users.Where(u => ids.Contains(u.Id)).Select(u => u.Email).Where(e => e != null && e != "").Distinct().ToList();
                }

                n.TotalRecipients = recipients.Count;
                n.TotalSent = 0;
                n.TotalFailed = 0;

                // Create delivery records
                foreach (var email in recipients)
                {
                    db.NotificationDeliveries.Add(new NotificationDelivery
                    {
                        NotificationId = n.Id,
                        RecipientEmail = email,
                        Status = "Pending"
                    });
                }
                db.SaveChanges();

                // Attempt to send using SMTP settings used elsewhere in project
                string sender = "zuzokuhlembhele1@gmail.com";
                string password = "vyaomayninzrmxej";
                var client = new System.Net.Mail.SmtpClient("smtp.gmail.com")
                {
                    Port = 587,
                    DeliveryMethod = System.Net.Mail.SmtpDeliveryMethod.Network,
                    UseDefaultCredentials = false,
                    EnableSsl = true,
                    Credentials = new System.Net.NetworkCredential(sender, password)
                };

                var deliveries = db.NotificationDeliveries.Where(d => d.NotificationId == n.Id).ToList();
                foreach (var d in deliveries)
                {
                    try
                    {
                        var mail = new System.Net.Mail.MailMessage(sender.Trim(), d.RecipientEmail.Trim())
                        {
                            Subject = n.Title,
                            Body = n.Body,
                            IsBodyHtml = true,
                            Priority = System.Net.Mail.MailPriority.Normal
                        };
                        client.Send(mail);
                        d.Status = "Sent";
                        d.AttemptCount += 1;
                        d.LastAttemptAt = DateTime.Now;
                        n.TotalSent += 1;
                    }
                    catch (Exception ex)
                    {
                        d.Status = "Failed";
                        d.AttemptCount += 1;
                        d.LastAttemptAt = DateTime.Now;
                        d.ErrorMessage = ex.Message;
                        n.TotalFailed += 1;
                    }
                }

                n.Status = n.TotalFailed == 0 ? "Sent" : (n.TotalSent > 0 ? "PartiallySent" : "Failed");
                db.SaveChanges();

                TempData["Success"] = $"Send complete. Sent: {n.TotalSent}, Failed: {n.TotalFailed}.";
                return RedirectToAction("Communications");
            }

            TempData["Success"] = "Notification created.";
            return RedirectToAction("EditNotification", new { id = model.Id });
        }

        [Authorize(Roles = "Admin")]
        [HttpGet]
        public ActionResult EditNotification(int id)
        {
            ViewBag.Roles = db.Roles.ToList();
            
            // Get staff users with their emails
            var staffUsers = db.Users
                .Where(u => u.Type == "W" || u.Type == "D" || u.Type == "C" || u.Type == "CL")
                .OrderBy(u => u.Fullname)
                .ToList();
            
            // Create staff options for dropdown
            ViewBag.StaffOptions = staffUsers
                .Select(u => new SelectListItem { 
                    Value = u.Id.ToString(), 
                    Text = u.Fullname + " (" + (u.Type == "W" ? "Waiter" : u.Type == "D" ? "Driver" : u.Type == "C" ? "Chef" : "Cleaner") + ")" 
                })
                .ToList();
                
            // Provide the full user objects for email mapping
            ViewBag.StaffWithEmails = staffUsers;
            
            var n = db.Notifications.Find(id);
            if (n == null) return HttpNotFound();
            return View(n);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult EditNotification(Notification model)
        {
            ViewBag.Roles = db.Roles.ToList();
            
            // Get staff users with their emails for post-back scenarios
            var staffUsers = db.Users
                .Where(u => u.Type == "W" || u.Type == "D" || u.Type == "C" || u.Type == "CL")
                .OrderBy(u => u.Fullname)
                .ToList();
            
            ViewBag.StaffOptions = staffUsers
                .Select(u => new SelectListItem { 
                    Value = u.Id.ToString(), 
                    Text = u.Fullname + " (" + (u.Type == "W" ? "Waiter" : u.Type == "D" ? "Driver" : u.Type == "C" ? "Chef" : "Cleaner") + ")" 
                })
                .ToList();
                
            ViewBag.StaffWithEmails = staffUsers;
            var n = db.Notifications.Find(model.Id);
            if (n == null) return HttpNotFound();

            if (!ModelState.IsValid) return View(model);

            n.Title = model.Title;
            n.Body = model.Body;
            n.RecipientType = model.RecipientType;
            n.RoleId = model.RoleId;
            n.RecipientEmails = model.RecipientEmails;
            db.SaveChanges();

            TempData["Success"] = "Notification updated.";
            return RedirectToAction("EditNotification", new { id = n.Id });
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult SendNotification(int id)
        {
            var n = db.Notifications.Find(id);
            if (n == null) return HttpNotFound();

            // Build recipient list
            List<string> recipients = new List<string>();
            if (n.RecipientType == "All")
            {
                // Send to all staff (exclude admins). Staff types observed in codebase: W (Waiter), D (Driver), C (Chef), CL (Cleaner)
                recipients = db.Users
                    .Where(u => u.Type == "W" || u.Type == "D" || u.Type == "C" || u.Type == "CL")
                    .Select(u => u.Email)
                    .Where(e => e != null && e != "")
                    .Distinct()
                    .ToList();
            }
            else if (n.RecipientType == "Role" && n.RoleId.HasValue)
            {
                var userIds = db.Userroles.Where(ur => ur.RoleId == n.RoleId.Value).Select(ur => ur.UserId).ToList();
                recipients = db.Users.Where(u => userIds.Contains(u.Id)).Select(u => u.Email).Where(e => e != null && e != "").Distinct().ToList();
            }
            else if (n.RecipientType == "Emails" && !string.IsNullOrWhiteSpace(n.RecipientEmails))
            {
                recipients = n.RecipientEmails
                    .Replace("\r", "\n")
                    .Split(new[] { '\n', ',' }, StringSplitOptions.RemoveEmptyEntries)
                    .Select(e => e.Trim())
                    .Where(e => !string.IsNullOrWhiteSpace(e))
                    .Distinct()
                    .ToList();
            }
            else if (n.RecipientType == "Users" && !string.IsNullOrWhiteSpace(n.RecipientUserIds))
            {
                var ids = n.RecipientUserIds
                    .Split(new[] { ',', '\n' }, StringSplitOptions.RemoveEmptyEntries)
                    .Select(s => s.Trim())
                    .Where(s => int.TryParse(s, out _))
                    .Select(int.Parse)
                    .ToList();
                recipients = db.Users.Where(u => ids.Contains(u.Id)).Select(u => u.Email).Where(e => e != null && e != "").Distinct().ToList();
            }

            n.TotalRecipients = recipients.Count;
            n.TotalSent = 0;
            n.TotalFailed = 0;

            // Create delivery records
            foreach (var email in recipients)
            {
                db.NotificationDeliveries.Add(new NotificationDelivery
                {
                    NotificationId = n.Id,
                    RecipientEmail = email,
                    Status = "Pending"
                });
            }
            db.SaveChanges();

            // Attempt to send using SMTP settings used elsewhere in project
            string sender = "zuzokuhlembhele1@gmail.com";
            string password = "vyaomayninzrmxej";
            var client = new System.Net.Mail.SmtpClient("smtp.gmail.com")
            {
                Port = 587,
                DeliveryMethod = System.Net.Mail.SmtpDeliveryMethod.Network,
                UseDefaultCredentials = false,
                EnableSsl = true,
                Credentials = new System.Net.NetworkCredential(sender, password)
            };

            var deliveries = db.NotificationDeliveries.Where(d => d.NotificationId == n.Id).ToList();
            foreach (var d in deliveries)
            {
                try
                {
                    var mail = new System.Net.Mail.MailMessage(sender.Trim(), d.RecipientEmail.Trim())
                    {
                        Subject = n.Title,
                        Body = n.Body,
                        IsBodyHtml = true,
                        Priority = System.Net.Mail.MailPriority.Normal
                    };
                    client.Send(mail);
                    d.Status = "Sent";
                    d.AttemptCount += 1;
                    d.LastAttemptAt = DateTime.Now;
                    n.TotalSent += 1;
                }
                catch (Exception ex)
                {
                    d.Status = "Failed";
                    d.AttemptCount += 1;
                    d.LastAttemptAt = DateTime.Now;
                    d.ErrorMessage = ex.Message;
                    n.TotalFailed += 1;
                }
            }

            n.Status = n.TotalFailed == 0 ? "Sent" : (n.TotalSent > 0 ? "PartiallySent" : "Failed");
            db.SaveChanges();

            TempData["Success"] = $"Send complete. Sent: {n.TotalSent}, Failed: {n.TotalFailed}.";
            return RedirectToAction("Communications");
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public JsonResult ApproveAllPayrolls(int? staffId)
        {
            try
            {
                var currentAdmin = db.Users.FirstOrDefault(u => u.Email == User.Identity.Name);

                var payrollsQuery = db.Payrolls.Where(p => p.Status == "Pending");
                if (staffId.HasValue)
                {
                    payrollsQuery = payrollsQuery.Where(p => p.UserId == staffId.Value);
                }

                var pendingPayrolls = payrollsQuery.ToList();
                foreach (var payroll in pendingPayrolls)
                {
                    payroll.Status = "Approved";
                    payroll.ApprovedDate = DateTime.Now;
                    if (currentAdmin != null)
                    {
                        payroll.ApprovedByUserId = currentAdmin.Id;
                    }
                }

                db.SaveChanges();
                return Json(new { success = true, approvedCount = pendingPayrolls.Count });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Error approving payrolls: " + ex.Message });
            }
        }

        // GET: Performance Reviews (placeholder)
        [Authorize(Roles = "Admin")]
        public ActionResult PerformanceReviews(DateTime? start, DateTime? end, int? staffId)
        {
            var periodEnd = (end ?? DateTime.Today);
            var periodStart = (start ?? periodEnd.AddDays(-30));

            var staffQuery = db.Users.Where(u => u.Type == "W" || u.Type == "D");
            if (staffId.HasValue)
            {
                staffQuery = staffQuery.Where(u => u.Id == staffId.Value);
            }
            var staffList = staffQuery.OrderBy(u => u.Fullname).ToList();

            var model = new PerformanceReviewsViewModel
            {
                PeriodStart = periodStart,
                PeriodEnd = periodEnd,
                SelectedStaffId = staffId,
                StaffOptions = db.Users
                    .Where(u => u.Type == "W" || u.Type == "D")
                    .OrderBy(u => u.Fullname)
                    .Select(u => new SelectListItem
                    {
                        Value = u.Id.ToString(),
                        Text = u.Fullname
                    }).ToList()
            };

            foreach (var staff in staffList)
            {
                var timeRecords = db.TimeTrackings
                    .Where(t => t.UserId == staff.Id && t.WorkDate >= periodStart && t.WorkDate <= periodEnd)
                    .ToList();

                var tasks = db.Tasks
                    .Where(t => t.AssignedToUserId == staff.Id && t.TaskDate >= periodStart && t.TaskDate <= periodEnd)
                    .ToList();

                int daysWorked = timeRecords
                    .Select(t => t.WorkDate.Date)
                    .Distinct().Count();

                int totalClockIns = timeRecords.Count(t => t.ClockInTime != default(DateTime));

                // Late clock-ins: after scheduled start if a shift exists that day and clock-in is > 15 mins after StartTime
                var shifts = db.Shifts
                    .Where(s => s.StaffId == staff.Id && s.ShiftDate >= periodStart && s.ShiftDate <= periodEnd)
                    .ToList();

                int lateClockIns = 0;
                foreach (var tr in timeRecords)
                {
                    var shift = shifts.FirstOrDefault(s => s.ShiftDate.Date == tr.WorkDate.Date);
                    if (shift != null)
                    {
                        var allowed = tr.WorkDate.Date.Add(shift.StartTime).AddMinutes(15);
                        if (tr.ClockInTime > allowed)
                        {
                            lateClockIns++;
                        }
                    }
                }

                int tasksAssigned = tasks.Count;
                int tasksCompleted = tasks.Count(t => t.Status == "Completed");

                decimal avgHoursPerDay = 0m;
                if (daysWorked > 0)
                {
                    var totalHours = timeRecords.Where(t => t.TotalHours.HasValue).Sum(t => t.TotalHours.Value);
                    avgHoursPerDay = totalHours / daysWorked;
                }

                var existingReview = db.PerformanceReviews
                    .Where(r => r.UserId == staff.Id && r.PeriodStart == periodStart && r.PeriodEnd == periodEnd)
                    .OrderByDescending(r => r.UpdatedDate)
                    .FirstOrDefault();

                var row = new PerformanceReviewRowViewModel
                {
                    StaffId = staff.Id,
                    StaffName = staff.Fullname,
                    Role = GetRoleDisplayName(staff.Type),
                    PeriodStart = periodStart,
                    PeriodEnd = periodEnd,
                    DaysWorked = daysWorked,
                    TotalClockIns = totalClockIns,
                    LateClockIns = lateClockIns,
                    LateRatePercent = totalClockIns > 0 ? Math.Round((lateClockIns * 100m) / totalClockIns, 1) : 0,
                    TasksAssigned = tasksAssigned,
                    TasksCompleted = tasksCompleted,
                    TaskCompletionRatePercent = tasksAssigned > 0 ? Math.Round((tasksCompleted * 100m) / tasksAssigned, 1) : 0,
                    AverageHoursPerDay = Math.Round(avgHoursPerDay, 2),
                    StaffSubmittedDate = existingReview?.StaffSubmittedDate,
                    StaffSelfRatingOverall = existingReview?.StaffSelfRatingOverall,
                    ReviewId = existingReview?.Id,
                    ReviewStatus = existingReview?.Status ?? ""
                };

                model.Rows.Add(row);
            }

            return View(model);
        }

        [Authorize(Roles = "Admin")]
        public ActionResult CreatePerformanceReview(int userId, DateTime? start, DateTime? end)
        {
            var staff = db.Users.FirstOrDefault(u => u.Id == userId);
            if (staff == null) { TempData["Error"] = "Staff not found"; return RedirectToAction("PerformanceReviews"); }

            var periodEnd = (end ?? DateTime.Today);
            var periodStart = (start ?? periodEnd.AddDays(-30));

            var model = new PerformanceReviewEditViewModel
            {
                UserId = staff.Id,
                StaffName = staff.Fullname,
                Role = GetRoleDisplayName(staff.Type),
                PeriodStart = periodStart,
                PeriodEnd = periodEnd,
                Status = "In Progress"
            };

            return View(model);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult CreatePerformanceReview(PerformanceReviewEditViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var review = new PerformanceReview
            {
                UserId = model.UserId,
                PeriodStart = model.PeriodStart,
                PeriodEnd = model.PeriodEnd,
                AdminRatingOverall = model.AdminRatingOverall,
                AdminFeedback = model.AdminFeedback,
                Status = string.IsNullOrEmpty(model.Status) ? "In Progress" : model.Status
            };
            db.PerformanceReviews.Add(review);
            db.SaveChanges();

            TempData["Success"] = "Performance review created.";
            return RedirectToAction("EditPerformanceReview", new { id = review.Id });
        }

        [Authorize(Roles = "Admin")]
        public ActionResult EditPerformanceReview(int id)
        {
            var review = db.PerformanceReviews.Include("Staff").FirstOrDefault(r => r.Id == id);
            if (review == null) { TempData["Error"] = "Review not found"; return RedirectToAction("PerformanceReviews"); }

            var model = new PerformanceReviewEditViewModel
            {
                Id = review.Id,
                UserId = review.UserId,
                StaffName = review.Staff?.Fullname,
                Role = GetRoleDisplayName(review.Staff?.Type),
                PeriodStart = review.PeriodStart,
                PeriodEnd = review.PeriodEnd,
                AdminRatingOverall = review.AdminRatingOverall,
                AdminFeedback = review.AdminFeedback,
                Status = review.Status
            };
            return View(model);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult EditPerformanceReview(PerformanceReviewEditViewModel model, string complete = null)
        {
            var review = db.PerformanceReviews.FirstOrDefault(r => r.Id == model.Id);
            if (review == null) { TempData["Error"] = "Review not found"; return RedirectToAction("PerformanceReviews"); }

            review.AdminRatingOverall = model.AdminRatingOverall;
            review.AdminFeedback = model.AdminFeedback;
            review.Status = !string.IsNullOrEmpty(complete) ? "Review Complete" : (string.IsNullOrEmpty(model.Status) ? review.Status : model.Status);
            review.UpdatedDate = DateTime.Now;

            db.SaveChanges();
            TempData["Success"] = !string.IsNullOrEmpty(complete) ? "Review marked complete." : "Review saved.";
            return RedirectToAction("EditPerformanceReview", new { id = model.Id });
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult BulkCompleteReviews(int[] ids)
        {
            if (ids == null || ids.Length == 0) { TempData["Error"] = "No reviews selected."; return RedirectToAction("PerformanceReviews"); }
            var reviews = db.PerformanceReviews.Where(r => ids.Contains(r.Id)).ToList();
            foreach (var r in reviews)
            {
                r.Status = "Review Complete";
                r.UpdatedDate = DateTime.Now;
            }
            db.SaveChanges();
            TempData["Success"] = $"Marked {reviews.Count} review(s) complete.";
            return RedirectToAction("PerformanceReviews");
        }

        #region Business Reports and Forecasting

        // Main Business Reports Dashboard
        [Authorize(Roles = "Admin")]
        public ActionResult BusinessReports()
        {
            return BusinessReports(null, null, null);
        }

        [Authorize(Roles = "Admin")]
        [HttpGet]
        public ActionResult BusinessReports(DateTime? startDate, DateTime? endDate, string reportType)
        {
            try
            {
                var periodEnd = endDate ?? DateTime.Today;
                var periodStart = startDate ?? periodEnd.AddDays(-30);

                var model = new BusinessReportsViewModel
                {
                    PeriodStart = periodStart,
                    PeriodEnd = periodEnd,
                    SelectedReportType = reportType ?? "overview",
                    ReportTypes = new List<SelectListItem>
                    {
                        new SelectListItem { Value = "overview", Text = "Executive Overview" },
                        new SelectListItem { Value = "performance", Text = "Staff Performance Analytics" },
                        new SelectListItem { Value = "financial", Text = "Financial Metrics" },
                        new SelectListItem { Value = "operational", Text = "Operational Insights" }
                    }
                };

                // Generate all analytics with specific error handling
                try
                {
                    model.StaffPerformance = GenerateStaffPerformanceAnalytics(periodStart, periodEnd);
                }
                catch (Exception ex)
                {
                    TempData["Warning"] = "Staff performance data unavailable: " + ex.Message;
                    model.StaffPerformance = new StaffPerformanceAnalyticsViewModel();
                }

                try
                {
                    model.FinancialMetrics = GenerateFinancialMetrics(periodStart, periodEnd);
                }
                catch (Exception ex)
                {
                    TempData["Warning"] = "Financial metrics unavailable: " + ex.Message;
                    model.FinancialMetrics = new FinancialMetricsViewModel();
                }

                try
                {
                    model.OperationalInsights = GenerateOperationalInsights(periodStart, periodEnd);
                }
                catch (Exception ex)
                {
                    TempData["Warning"] = "Operational insights unavailable: " + ex.Message;
                    model.OperationalInsights = new OperationalInsightsViewModel();
                }

                return View(model);
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Error generating business reports: " + ex.Message;
                var errorModel = new BusinessReportsViewModel
                {
                    PeriodStart = startDate ?? DateTime.Today.AddDays(-30),
                    PeriodEnd = endDate ?? DateTime.Today,
                    SelectedReportType = reportType ?? "overview",
                    ReportTypes = new List<SelectListItem>
                    {
                        new SelectListItem { Value = "overview", Text = "Executive Overview" },
                        new SelectListItem { Value = "performance", Text = "Staff Performance Analytics" },
                        new SelectListItem { Value = "financial", Text = "Financial Metrics" },
                        new SelectListItem { Value = "operational", Text = "Operational Insights" }
                    }
                };
                return View(errorModel);
            }
        }

        // Generate Staff Performance Analytics
        private StaffPerformanceAnalyticsViewModel GenerateStaffPerformanceAnalytics(DateTime startDate, DateTime endDate)
        {
            var previousPeriodStart = startDate.AddDays(-(endDate - startDate).Days);
            var previousPeriodEnd = startDate.AddDays(-1);

            var staff = db.Users.Where(u => u.Type == "W" || u.Type == "D").ToList();
            var performanceTrends = new List<StaffPerformanceTrendViewModel>();
            var punctualityMetrics = new List<PunctualityMetricViewModel>();
            var taskEfficiency = new List<TaskEfficiencyViewModel>();

            foreach (var member in staff)
            {
                // Current period data
                var currentTimeRecords = db.TimeTrackings
                    .Where(t => t.UserId == member.Id && t.WorkDate >= startDate && t.WorkDate <= endDate)
                    .ToList();

                var currentTasks = db.Tasks
                    .Where(t => t.AssignedToUserId == member.Id && t.TaskDate >= startDate && t.TaskDate <= endDate)
                    .ToList();

                var currentShifts = db.Shifts
                    .Where(s => s.StaffId == member.Id && s.ShiftDate >= startDate && s.ShiftDate <= endDate)
                    .ToList();

                // Previous period data for comparison
                var previousTimeRecords = db.TimeTrackings
                    .Where(t => t.UserId == member.Id && t.WorkDate >= previousPeriodStart && t.WorkDate <= previousPeriodEnd)
                    .ToList();

                var previousTasks = db.Tasks
                    .Where(t => t.AssignedToUserId == member.Id && t.TaskDate >= previousPeriodStart && t.TaskDate <= previousPeriodEnd)
                    .ToList();

                // Calculate performance metrics
                var daysWorked = currentTimeRecords.Select(t => t.WorkDate.Date).Distinct().Count();
                var avgHoursPerDay = daysWorked > 0 ? 
                    currentTimeRecords.Where(t => t.TotalHours.HasValue).Sum(t => t.TotalHours.Value) / daysWorked : 0;
                
                var taskCompletionRate = currentTasks.Count > 0 ? 
                    (decimal)currentTasks.Count(t => t.Status == "Completed") / currentTasks.Count * 100 : 0;

                // Calculate punctuality
                var lateClockIns = 0;
                var onTimeShifts = 0;
                var totalShifts = currentShifts.Count;

                foreach (var timeRecord in currentTimeRecords)
                {
                    var shift = currentShifts.FirstOrDefault(s => s.ShiftDate.Date == timeRecord.WorkDate.Date);
                    if (shift != null)
                    {
                        var allowedTime = timeRecord.WorkDate.Date.Add(shift.StartTime).AddMinutes(15);
                        if (timeRecord.ClockInTime <= allowedTime)
                            onTimeShifts++;
                        else
                            lateClockIns++;
                    }
                }

                var punctualityRate = totalShifts > 0 ? (decimal)onTimeShifts / totalShifts * 100 : 0;

                // Calculate overall performance score
                var performanceScore = (punctualityRate * 0.3m) + (taskCompletionRate * 0.4m) + 
                                     (daysWorked > 0 ? Math.Min(avgHoursPerDay / 8 * 100, 100) * 0.3m : 0);

                // Previous period comparison
                var previousDaysWorked = previousTimeRecords.Select(t => t.WorkDate.Date).Distinct().Count();
                var previousTaskCompletionRate = previousTasks.Count > 0 ? 
                    (decimal)previousTasks.Count(t => t.Status == "Completed") / previousTasks.Count * 100 : 0;
                var previousPerformanceScore = previousDaysWorked > 0 ? 
                    (punctualityRate * 0.3m) + (previousTaskCompletionRate * 0.4m) + 30m : 0;

                var trendPercentage = previousPerformanceScore > 0 ? 
                    (performanceScore - previousPerformanceScore) / previousPerformanceScore * 100 : 0;

                // Add to collections
                performanceTrends.Add(new StaffPerformanceTrendViewModel
                {
                    StaffId = member.Id,
                    StaffName = member.Fullname,
                    Role = GetRoleDisplayName(member.Type),
                    PerformanceScore = Math.Round(performanceScore, 1),
                    PreviousPeriodScore = Math.Round(previousPerformanceScore, 1),
                    TrendPercentage = Math.Round(trendPercentage, 1),
                    TrendDirection = trendPercentage > 5 ? "up" : trendPercentage < -5 ? "down" : "stable",
                    DaysWorked = daysWorked,
                    AverageHoursPerDay = Math.Round(avgHoursPerDay, 2),
                    TaskCompletionRate = Math.Round(taskCompletionRate, 1),
                    PunctualityRate = Math.Round(punctualityRate, 1)
                });

                punctualityMetrics.Add(new PunctualityMetricViewModel
                {
                    StaffId = member.Id,
                    StaffName = member.Fullname,
                    Role = GetRoleDisplayName(member.Type),
                    TotalShifts = totalShifts,
                    OnTimeShifts = onTimeShifts,
                    LateShifts = lateClockIns,
                    MissedShifts = Math.Max(0, totalShifts - currentTimeRecords.Count),
                    PunctualityPercentage = Math.Round(punctualityRate, 1),
                    AverageLatnessMinutes = lateClockIns > 0 ? 
                        currentTimeRecords.Where(t => {
                            var shift = currentShifts.FirstOrDefault(s => s.ShiftDate.Date == t.WorkDate.Date);
                            return shift != null && t.ClockInTime > t.WorkDate.Date.Add(shift.StartTime).AddMinutes(15);
                        }).Average(t => {
                            var shift = currentShifts.FirstOrDefault(s => s.ShiftDate.Date == t.WorkDate.Date);
                            return shift != null ? (decimal)(t.ClockInTime - t.WorkDate.Date.Add(shift.StartTime)).TotalMinutes : 0;
                        }) : 0
                });

                taskEfficiency.Add(new TaskEfficiencyViewModel
                {
                    StaffId = member.Id,
                    StaffName = member.Fullname,
                    Role = GetRoleDisplayName(member.Type),
                    TasksAssigned = currentTasks.Count,
                    TasksCompleted = currentTasks.Count(t => t.Status == "Completed"),
                    TasksInProgress = currentTasks.Count(t => t.Status == "In Progress"),
                    TasksOverdue = currentTasks.Count(t => t.TaskDate < DateTime.Today && t.Status != "Completed"),
                    CompletionRate = Math.Round(taskCompletionRate, 1),
                    AverageCompletionTime = currentTasks.Where(t => t.Status == "Completed").Count() > 0 ?
                        (decimal)currentTasks.Where(t => t.Status == "Completed")
                            .Average(t => (DateTime.Now - t.TaskDate).TotalHours) : 0
                });
            }

            return new StaffPerformanceAnalyticsViewModel
            {
                PerformanceTrends = performanceTrends.OrderByDescending(p => p.PerformanceScore).ToList(),
                PunctualityMetrics = punctualityMetrics.OrderByDescending(p => p.PunctualityPercentage).ToList(),
                TaskEfficiency = taskEfficiency.OrderByDescending(t => t.CompletionRate).ToList(),
                OverallPerformanceScore = performanceTrends.Count > 0 ? 
                    Math.Round(performanceTrends.Average(p => p.PerformanceScore), 1) : 0,
                TotalStaffAnalyzed = staff.Count
            };
        }

        // Generate Financial Metrics
        private FinancialMetricsViewModel GenerateFinancialMetrics(DateTime startDate, DateTime endDate)
        {
            var previousPeriodStart = startDate.AddDays(-(endDate - startDate).Days);
            var previousPeriodEnd = startDate.AddDays(-1);

            // Current period payroll costs
            var currentPayrolls = db.Payrolls
                .Where(p => p.PeriodStart >= startDate && p.PeriodEnd <= endDate)
                .ToList();

            var previousPayrolls = db.Payrolls
                .Where(p => p.PeriodStart >= previousPeriodStart && p.PeriodEnd <= previousPeriodEnd)
                .ToList();

            var totalCurrentCost = currentPayrolls.Sum(p => p.NetSalary);
            var totalPreviousCost = previousPayrolls.Sum(p => p.NetSalary);
            var trendPercentage = totalPreviousCost > 0 ? 
                (totalCurrentCost - totalPreviousCost) / totalPreviousCost * 100 : 0;

            // Calculate cost by role
            var costByRole = new List<RoleBasedCostViewModel>();
            var roles = new[] { "W", "D", "C", "CL" };
            var roleNames = new Dictionary<string, string> { {"W", "Waiter"}, {"D", "Driver"}, {"C", "Chef"}, {"CL", "Cleaner"} };

            foreach (var role in roles)
            {
                var roleStaff = db.Users.Where(u => u.Type == role).Select(u => u.Id).ToList();
                var roleCost = currentPayrolls.Where(p => roleStaff.Contains(p.UserId)).Sum(p => p.NetSalary);
                var roleCount = roleStaff.Count;
                
                if (roleCount > 0)
                {
                    costByRole.Add(new RoleBasedCostViewModel
                    {
                        Role = roleNames[role],
                        StaffCount = roleCount,
                        TotalCost = roleCost,
                        AverageCostPerPerson = roleCount > 0 ? roleCost / roleCount : 0,
                        CostPercentage = totalCurrentCost > 0 ? roleCost / totalCurrentCost * 100 : 0,
                        UtilizationRate = CalculateRoleUtilization(role, startDate, endDate)
                    });
                }
            }

            // Calculate total hours and cost per hour
            var totalHours = db.TimeTrackings
                .Where(t => t.WorkDate >= startDate && t.WorkDate <= endDate && t.TotalHours.HasValue)
                .Sum(t => t.TotalHours.Value);

            var avgCostPerHour = totalHours > 0 ? totalCurrentCost / (decimal)totalHours : 0;

            // Generate forecast for next 3 months
            var forecast = GeneratePayrollForecast(startDate, endDate);
            var predictedNextMonth = forecast.FirstOrDefault()?.PredictedCost ?? 0;

            return new FinancialMetricsViewModel
            {
                TotalPayrollCost = totalCurrentCost,
                PreviousPeriodPayrollCost = totalPreviousCost,
                PayrollTrendPercentage = Math.Round(trendPercentage, 1),
                AverageCostPerHour = Math.Round(avgCostPerHour, 2),
                StaffUtilizationRate = CalculateOverallUtilization(startDate, endDate),
                CostByRole = costByRole,
                PayrollForecast = forecast,
                PredictedNextMonthCost = predictedNextMonth,
                CostEfficiencyScore = CalculateCostEfficiencyScore(costByRole, totalCurrentCost, totalHours)
            };
        }

        // Generate Operational Insights
        private OperationalInsightsViewModel GenerateOperationalInsights(DateTime startDate, DateTime endDate)
        {
            var staffingRecommendations = GenerateStaffingRecommendations(startDate, endDate);
            var leavePatterns = GenerateLeavePatternAnalysis(startDate, endDate);
            var peakStaffing = GeneratePeakStaffingAnalysis(startDate, endDate);

            var efficiency = CalculateOperationalEfficiency(startDate, endDate);
            var recommendationSummary = GenerateRecommendationSummary(staffingRecommendations, leavePatterns);

            return new OperationalInsightsViewModel
            {
                StaffingRecommendations = staffingRecommendations,
                LeavePatterns = leavePatterns,
                PeakStaffingNeeds = peakStaffing,
                OverallOperationalEfficiency = efficiency,
                RecommendationSummary = recommendationSummary
            };
        }

        // Helper methods for calculations
        private decimal CalculateRoleUtilization(string roleType, DateTime startDate, DateTime endDate)
        {
            var roleStaff = db.Users.Where(u => u.Type == roleType).Select(u => u.Id).ToList();
            var totalScheduledHours = db.Shifts
                .Where(s => roleStaff.Contains(s.StaffId) && s.ShiftDate >= startDate && s.ShiftDate <= endDate)
                .Sum(s => (decimal)(s.EndTime - s.StartTime).TotalHours);

            var totalWorkedHours = db.TimeTrackings
                .Where(t => roleStaff.Contains(t.UserId) && t.WorkDate >= startDate && t.WorkDate <= endDate && t.TotalHours.HasValue)
                .Sum(t => t.TotalHours.Value);

            return totalScheduledHours > 0 ? Math.Round((decimal)totalWorkedHours / totalScheduledHours * 100, 1) : 0;
        }

        private decimal CalculateOverallUtilization(DateTime startDate, DateTime endDate)
        {
            var totalScheduledHours = db.Shifts
                .Where(s => s.ShiftDate >= startDate && s.ShiftDate <= endDate)
                .Sum(s => (decimal)(s.EndTime - s.StartTime).TotalHours);

            var totalWorkedHours = db.TimeTrackings
                .Where(t => t.WorkDate >= startDate && t.WorkDate <= endDate && t.TotalHours.HasValue)
                .Sum(t => t.TotalHours.Value);

            return totalScheduledHours > 0 ? Math.Round((decimal)totalWorkedHours / totalScheduledHours * 100, 1) : 0;
        }

        private List<PayrollForecastViewModel> GeneratePayrollForecast(DateTime startDate, DateTime endDate)
        {
            var forecast = new List<PayrollForecastViewModel>();
            var avgMonthlyCost = db.Payrolls
                .Where(p => p.Status == "Paid" && p.PaidDate >= startDate.AddMonths(-6))
                .GroupBy(p => new { p.PaidDate.Value.Year, p.PaidDate.Value.Month })
                .Select(g => g.Sum(p => p.NetSalary))
                .DefaultIfEmpty(0)
                .Average();

            for (int i = 1; i <= 3; i++)
            {
                var forecastMonth = endDate.AddMonths(i);
                var seasonalMultiplier = GetSeasonalMultiplier(forecastMonth.Month);
                var predictedCost = avgMonthlyCost * seasonalMultiplier;

                forecast.Add(new PayrollForecastViewModel
                {
                    Month = forecastMonth,
                    PredictedCost = Math.Round(predictedCost, 2),
                    ActualCost = 0, // Will be filled when actual data is available
                    Variance = 0,
                    ForecastAccuracy = "Pending"
                });
            }

            return forecast;
        }

        private decimal GetSeasonalMultiplier(int month)
        {
            // Adjust for seasonal variations (example: holiday seasons might be busier)
            switch (month)
            {
                case 12: case 1: case 2: return 1.2m; // Holiday season
                case 6: case 7: return 1.1m; // Mid-year peak
                case 3: case 9: return 0.9m; // Slower periods
                default: return 1.0m;
            }
        }

        private decimal CalculateCostEfficiencyScore(List<RoleBasedCostViewModel> costByRole, decimal totalCost, decimal totalHours)
        {
            if (totalHours == 0 || totalCost == 0) return 0;

            var efficiencyFactors = new List<decimal>();
            
            // Factor 1: Cost per hour compared to industry standard
            var costPerHour = totalCost / totalHours;
            var industryStandard = 150m; // R150 per hour average
            var costEfficiency = Math.Max(0, (industryStandard - costPerHour) / industryStandard * 100);
            efficiencyFactors.Add(costEfficiency);

            // Factor 2: Role distribution efficiency
            var idealDistribution = new Dictionary<string, decimal> { {"Waiter", 40}, {"Driver", 30}, {"Chef", 20}, {"Cleaner", 10} };
            var actualDistribution = costByRole.ToDictionary(r => r.Role, r => r.CostPercentage);
            var distributionScore = idealDistribution.Sum(ideal => 
                100 - Math.Abs(ideal.Value - (actualDistribution.ContainsKey(ideal.Key) ? actualDistribution[ideal.Key] : 0)));
            efficiencyFactors.Add(distributionScore / idealDistribution.Count);

            return Math.Round(efficiencyFactors.Average(), 1);
        }

        private List<StaffingOptimizationViewModel> GenerateStaffingRecommendations(DateTime startDate, DateTime endDate)
        {
            var recommendations = new List<StaffingOptimizationViewModel>();
            var roles = new[] { "W", "D", "C", "CL" };
            var roleNames = new Dictionary<string, string> { {"W", "Waiter"}, {"D", "Driver"}, {"C", "Chef"}, {"CL", "Cleaner"} };

            foreach (var role in roles)
            {
                var currentStaff = db.Users.Count(u => u.Type == role);
                var utilization = CalculateRoleUtilization(role, startDate, endDate);
                
                int recommendedStaff;
                string justification;
                decimal potentialSavings = 0;
                string optimizationType;

                if (utilization < 70)
                {
                    recommendedStaff = Math.Max(1, (int)(currentStaff * 0.8));
                    optimizationType = "decrease";
                    justification = $"Low utilization ({utilization}%). Consider reducing staff or redistributing workload.";
                    potentialSavings = (currentStaff - recommendedStaff) * 15000; // Estimated monthly savings
                }
                else if (utilization > 95)
                {
                    recommendedStaff = (int)(currentStaff * 1.2);
                    optimizationType = "increase";
                    justification = $"High utilization ({utilization}%). Consider hiring additional staff to prevent burnout.";
                    potentialSavings = -(recommendedStaff - currentStaff) * 15000; // Additional cost
                }
                else
                {
                    recommendedStaff = currentStaff;
                    optimizationType = "maintain";
                    justification = $"Optimal utilization ({utilization}%). Current staffing level is appropriate.";
                }

                recommendations.Add(new StaffingOptimizationViewModel
                {
                    Role = roleNames[role],
                    CurrentStaffCount = currentStaff,
                    RecommendedStaffCount = recommendedStaff,
                    Justification = justification,
                    PotentialSavings = potentialSavings,
                    OptimizationType = optimizationType
                });
            }

            return recommendations;
        }

        private List<LeavePatternAnalysisViewModel> GenerateLeavePatternAnalysis(DateTime startDate, DateTime endDate)
        {
            var analysis = new List<LeavePatternAnalysisViewModel>();
            var monthlyLeaves = db.Leaves
                .Where(l => l.StartDate >= startDate && l.EndDate <= endDate)
                .GroupBy(l => new { l.StartDate.Year, l.StartDate.Month })
                .ToList();

            foreach (var monthGroup in monthlyLeaves)
            {
                var month = new DateTime(monthGroup.Key.Year, monthGroup.Key.Month, 1);
                var leaves = monthGroup.ToList();
                var approvedLeaves = leaves.Count(l => l.Status == "Approved");
                var totalDays = leaves.Where(l => l.Status == "Approved").Sum(l => l.TotalDays);
                var totalStaff = db.Users.Count(u => u.Type == "W" || u.Type == "D" || u.Type == "C" || u.Type == "CL");
                var leaveRate = totalStaff > 0 ? (decimal)totalDays / (totalStaff * DateTime.DaysInMonth(month.Year, month.Month)) * 100 : 0;
                
                var mostCommonType = leaves.GroupBy(l => l.LeaveType)
                    .OrderByDescending(g => g.Count())
                    .FirstOrDefault()?.Key ?? "None";

                var operationalImpact = leaveRate * 2; // Simple calculation
                var impactLevel = operationalImpact > 20 ? "high" : operationalImpact > 10 ? "medium" : "low";

                analysis.Add(new LeavePatternAnalysisViewModel
                {
                    Month = month.ToString("MMM yyyy"),
                    TotalLeaveRequests = leaves.Count,
                    ApprovedLeaves = approvedLeaves,
                    LeaveRate = Math.Round(leaveRate, 1),
                    MostCommonLeaveType = mostCommonType,
                    OperationalImpact = Math.Round(operationalImpact, 1),
                    ImpactLevel = impactLevel
                });
            }

            return analysis.OrderBy(a => DateTime.ParseExact(a.Month, "MMM yyyy", null)).ToList();
        }

        private List<PeakStaffingViewModel> GeneratePeakStaffingAnalysis(DateTime startDate, DateTime endDate)
        {
            var analysis = new List<PeakStaffingViewModel>();
            var shiftTypes = new[] { "Morning", "Afternoon", "Evening", "Night" };

            foreach (var shiftType in shiftTypes)
            {
                var shifts = db.Shifts
                    .Where(s => s.ShiftDate >= startDate && s.ShiftDate <= endDate && s.ShiftType == shiftType)
                    .ToList();

                var requiredStaff = shifts.Count > 0 ? (int)Math.Ceiling(shifts.Count / (double)(endDate - startDate).Days) : 0;
                var availableStaff = db.Users.Count(u => u.Type == "W" || u.Type == "D");
                var staffingGap = Math.Max(0, requiredStaff - availableStaff);

                string recommendation;
                if (staffingGap > 0)
                    recommendation = $"Consider hiring {staffingGap} additional staff or adjusting shift schedules.";
                else if (staffingGap < -2)
                    recommendation = "Consider reducing staff or adding more shifts to optimize utilization.";
                else
                    recommendation = "Current staffing appears adequate for this shift type.";

                analysis.Add(new PeakStaffingViewModel
                {
                    Period = $"{startDate:MMM dd} - {endDate:MMM dd}",
                    ShiftType = shiftType,
                    RequiredStaff = requiredStaff,
                    AverageAvailableStaff = availableStaff,
                    StaffingGap = staffingGap,
                    Recommendation = recommendation
                });
            }

            return analysis;
        }

        private decimal CalculateOperationalEfficiency(DateTime startDate, DateTime endDate)
        {
            var factors = new List<decimal>();

            // Factor 1: Staff utilization
            var utilization = CalculateOverallUtilization(startDate, endDate);
            factors.Add(utilization);

            // Factor 2: Task completion rate
            var totalTasks = db.Tasks.Count(t => t.TaskDate >= startDate && t.TaskDate <= endDate);
            var completedTasks = db.Tasks.Count(t => t.TaskDate >= startDate && t.TaskDate <= endDate && t.Status == "Completed");
            var taskCompletionRate = totalTasks > 0 ? (decimal)completedTasks / totalTasks * 100 : 0;
            factors.Add(taskCompletionRate);

            // Factor 3: Attendance rate
            var scheduledShifts = db.Shifts.Count(s => s.ShiftDate >= startDate && s.ShiftDate <= endDate);
            var workedShifts = db.TimeTrackings.Count(t => t.WorkDate >= startDate && t.WorkDate <= endDate);
            var attendanceRate = scheduledShifts > 0 ? (decimal)workedShifts / scheduledShifts * 100 : 0;
            factors.Add(attendanceRate);

            return factors.Count > 0 ? Math.Round(factors.Average(), 1) : 0;
        }

        private string GenerateRecommendationSummary(List<StaffingOptimizationViewModel> staffing, List<LeavePatternAnalysisViewModel> leaves)
        {
            var recommendations = new List<string>();

            // Staffing recommendations
            var hireRecommendations = staffing.Where(s => s.OptimizationType == "increase").ToList();
            var reduceRecommendations = staffing.Where(s => s.OptimizationType == "decrease").ToList();

            if (hireRecommendations.Any())
                recommendations.Add($"Consider hiring additional staff in: {string.Join(", ", hireRecommendations.Select(h => h.Role))}");

            if (reduceRecommendations.Any())
                recommendations.Add($"Potential cost savings through staff optimization in: {string.Join(", ", reduceRecommendations.Select(r => r.Role))}");

            // Leave pattern insights
            var highImpactMonths = leaves.Where(l => l.ImpactLevel == "high").ToList();
            if (highImpactMonths.Any())
                recommendations.Add($"High leave impact periods: {string.Join(", ", highImpactMonths.Select(h => h.Month))} - consider backup staffing");

            return recommendations.Any() ? string.Join(". ", recommendations) + "." : "Operations appear to be running efficiently with no major concerns.";
        }

        // PDF Report Generation
        [Authorize(Roles = "Admin")]
        public ActionResult GeneratePdfReport(DateTime? startDate, DateTime? endDate, string reportType)
        {
            try
            {
                var periodEnd = endDate ?? DateTime.Today;
                var periodStart = startDate ?? periodEnd.AddDays(-30);

                var reportData = new BusinessReportsViewModel
                {
                    PeriodStart = periodStart,
                    PeriodEnd = periodEnd,
                    SelectedReportType = reportType ?? "overview"
                };

                reportData.StaffPerformance = GenerateStaffPerformanceAnalytics(periodStart, periodEnd);
                reportData.FinancialMetrics = GenerateFinancialMetrics(periodStart, periodEnd);
                reportData.OperationalInsights = GenerateOperationalInsights(periodStart, periodEnd);

                var pdfModel = new BusinessReportPdfViewModel
                {
                    ReportTitle = $"Business Analytics Report - {reportType?.ToUpper() ?? "OVERVIEW"}",
                    GeneratedDate = DateTime.Now,
                    PeriodStart = periodStart,
                    PeriodEnd = periodEnd,
                    GeneratedBy = User.Identity.Name,
                    ReportData = reportData,
                    ExecutiveSummary = GenerateExecutiveSummary(reportData)
                };

                return GeneratePdfDocument(pdfModel);
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Error generating PDF report: " + ex.Message;
                return RedirectToAction("BusinessReports");
            }
        }

        private List<KeyMetricViewModel> GenerateExecutiveSummary(BusinessReportsViewModel data)
        {
            var metrics = new List<KeyMetricViewModel>
            {
                new KeyMetricViewModel
                {
                    MetricName = "Overall Performance Score",
                    CurrentValue = data.StaffPerformance.OverallPerformanceScore.ToString("F1") + "%",
                    PreviousValue = "N/A",
                    ChangePercentage = 0,
                    TrendDirection = "stable",
                    Description = "Average staff performance across all metrics"
                },
                new KeyMetricViewModel
                {
                    MetricName = "Total Payroll Cost",
                    CurrentValue = "R" + data.FinancialMetrics.TotalPayrollCost.ToString("N2"),
                    PreviousValue = "R" + data.FinancialMetrics.PreviousPeriodPayrollCost.ToString("N2"),
                    ChangePercentage = data.FinancialMetrics.PayrollTrendPercentage,
                    TrendDirection = data.FinancialMetrics.PayrollTrendPercentage > 0 ? "up" : "down",
                    Description = "Total staff compensation for the period"
                },
                new KeyMetricViewModel
                {
                    MetricName = "Operational Efficiency",
                    CurrentValue = data.OperationalInsights.OverallOperationalEfficiency.ToString("F1") + "%",
                    PreviousValue = "N/A",
                    ChangePercentage = 0,
                    TrendDirection = "stable",
                    Description = "Overall operational effectiveness score"
                },
                new KeyMetricViewModel
                {
                    MetricName = "Staff Utilization",
                    CurrentValue = data.FinancialMetrics.StaffUtilizationRate.ToString("F1") + "%",
                    PreviousValue = "N/A",
                    ChangePercentage = 0,
                    TrendDirection = "stable",
                    Description = "Percentage of scheduled hours actually worked"
                }
            };

            return metrics;
        }

        private ActionResult GeneratePdfDocument(BusinessReportPdfViewModel model)
        {
            // Using iTextSharp to generate PDF (similar to existing PDF generation in the project)
            var fileName = $"BusinessReport_{model.PeriodStart:yyyyMMdd}_{model.PeriodEnd:yyyyMMdd}_{DateTime.Now:yyyyMMddHHmmss}.pdf";
            var filePath = Path.Combine(Server.MapPath("~/Images/"), fileName);

            using (var fs = new FileStream(filePath, FileMode.Create))
            {
                var document = new Document(PageSize.A4, 25, 25, 30, 30);
                var writer = PdfWriter.GetInstance(document, fs);

                document.Open();

                // Title
                var titleFont = iTextSharp.text.FontFactory.GetFont("Arial", 18, iTextSharp.text.Font.BOLD);
                var title = new Paragraph(model.ReportTitle, titleFont);
                title.Alignment = Element.ALIGN_CENTER;
                title.SpacingAfter = 20f;
                document.Add(title);

                // Report info
                var infoFont = iTextSharp.text.FontFactory.GetFont("Arial", 10);
                var info = new Paragraph($"Period: {model.PeriodStart:yyyy-MM-dd} to {model.PeriodEnd:yyyy-MM-dd}\n" +
                                                        $"Generated: {model.GeneratedDate:yyyy-MM-dd HH:mm}\n" +
                                                        $"Generated by: {model.GeneratedBy}", infoFont);
                info.SpacingAfter = 20f;
                document.Add(info);

                // Executive Summary
                var sectionFont = iTextSharp.text.FontFactory.GetFont("Arial", 14, iTextSharp.text.Font.BOLD);
                var summaryTitle = new Paragraph("Executive Summary", sectionFont);
                summaryTitle.SpacingAfter = 10f;
                document.Add(summaryTitle);

                var summaryTable = new PdfPTable(4);
                summaryTable.WidthPercentage = 100;
                summaryTable.SpacingAfter = 20f;

                // Headers
                summaryTable.AddCell(new Phrase("Metric", iTextSharp.text.FontFactory.GetFont("Arial", 10, iTextSharp.text.Font.BOLD)));
                summaryTable.AddCell(new Phrase("Current", iTextSharp.text.FontFactory.GetFont("Arial", 10, iTextSharp.text.Font.BOLD)));
                summaryTable.AddCell(new Phrase("Previous", iTextSharp.text.FontFactory.GetFont("Arial", 10, iTextSharp.text.Font.BOLD)));
                summaryTable.AddCell(new Phrase("Trend", iTextSharp.text.FontFactory.GetFont("Arial", 10, iTextSharp.text.Font.BOLD)));

                foreach (var metric in model.ExecutiveSummary)
                {
                    summaryTable.AddCell(metric.MetricName);
                    summaryTable.AddCell(metric.CurrentValue);
                    summaryTable.AddCell(metric.PreviousValue);
                    summaryTable.AddCell(metric.ChangePercentage.ToString("F1") + "%");
                }

                document.Add(summaryTable);

                // Staff Performance Section
                var perfTitle = new Paragraph("Staff Performance Analytics", sectionFont);
                perfTitle.SpacingAfter = 10f;
                document.Add(perfTitle);

                var perfTable = new PdfPTable(5);
                perfTable.WidthPercentage = 100;
                perfTable.SpacingAfter = 20f;

                perfTable.AddCell(new Phrase("Staff Member", iTextSharp.text.FontFactory.GetFont("Arial", 9, iTextSharp.text.Font.BOLD)));
                perfTable.AddCell(new Phrase("Role", iTextSharp.text.FontFactory.GetFont("Arial", 9, iTextSharp.text.Font.BOLD)));
                perfTable.AddCell(new Phrase("Performance Score", iTextSharp.text.FontFactory.GetFont("Arial", 9, iTextSharp.text.Font.BOLD)));
                perfTable.AddCell(new Phrase("Days Worked", iTextSharp.text.FontFactory.GetFont("Arial", 9, iTextSharp.text.Font.BOLD)));
                perfTable.AddCell(new Phrase("Task Completion", iTextSharp.text.FontFactory.GetFont("Arial", 9, iTextSharp.text.Font.BOLD)));

                foreach (var staff in model.ReportData.StaffPerformance.PerformanceTrends.Take(10))
                {
                    perfTable.AddCell(new Phrase(staff.StaffName, iTextSharp.text.FontFactory.GetFont("Arial", 8)));
                    perfTable.AddCell(new Phrase(staff.Role, iTextSharp.text.FontFactory.GetFont("Arial", 8)));
                    perfTable.AddCell(new Phrase(staff.PerformanceScore.ToString("F1") + "%", iTextSharp.text.FontFactory.GetFont("Arial", 8)));
                    perfTable.AddCell(new Phrase(staff.DaysWorked.ToString(), iTextSharp.text.FontFactory.GetFont("Arial", 8)));
                    perfTable.AddCell(new Phrase(staff.TaskCompletionRate.ToString("F1") + "%", iTextSharp.text.FontFactory.GetFont("Arial", 8)));
                }

                document.Add(perfTable);

                // Financial Metrics Section
                var finTitle = new Paragraph("Financial Overview", sectionFont);
                finTitle.SpacingAfter = 10f;
                document.Add(finTitle);

                var finTable = new PdfPTable(3);
                finTable.WidthPercentage = 100;
                finTable.SpacingAfter = 20f;

                finTable.AddCell(new Phrase("Role", iTextSharp.text.FontFactory.GetFont("Arial", 10, iTextSharp.text.Font.BOLD)));
                finTable.AddCell(new Phrase("Total Cost", iTextSharp.text.FontFactory.GetFont("Arial", 10, iTextSharp.text.Font.BOLD)));
                finTable.AddCell(new Phrase("Staff Count", iTextSharp.text.FontFactory.GetFont("Arial", 10, iTextSharp.text.Font.BOLD)));

                foreach (var role in model.ReportData.FinancialMetrics.CostByRole)
                {
                    finTable.AddCell(role.Role);
                    finTable.AddCell("R" + role.TotalCost.ToString("N2"));
                    finTable.AddCell(role.StaffCount.ToString());
                }

                document.Add(finTable);

                // Recommendations
                var recTitle = new Paragraph("Recommendations", sectionFont);
                recTitle.SpacingAfter = 10f;
                document.Add(recTitle);

                var recommendations = new Paragraph(model.ReportData.OperationalInsights.RecommendationSummary, infoFont);
                document.Add(recommendations);

                document.Close();
            }

            // Return file download
            var fileBytes = System.IO.File.ReadAllBytes(filePath);
            System.IO.File.Delete(filePath); // Clean up

            return File(fileBytes, "application/pdf", fileName);
        }

        // CSV Report Generation
        [Authorize(Roles = "Admin")]
        public ActionResult GenerateCsvReport(DateTime? startDate, DateTime? endDate, string reportType)
        {
            try
            {
                var periodEnd = endDate ?? DateTime.Today;
                var periodStart = startDate ?? periodEnd.AddDays(-30);

                var reportData = new BusinessReportsViewModel
                {
                    PeriodStart = periodStart,
                    PeriodEnd = periodEnd,
                    SelectedReportType = reportType ?? "overview"
                };

                reportData.StaffPerformance = GenerateStaffPerformanceAnalytics(periodStart, periodEnd);
                reportData.FinancialMetrics = GenerateFinancialMetrics(periodStart, periodEnd);
                reportData.OperationalInsights = GenerateOperationalInsights(periodStart, periodEnd);

                var csvData = GenerateBusinessReportCsv(reportData, reportType ?? "overview");
                var fileName = $"BusinessReport_{reportType ?? "overview"}_{periodStart:yyyyMMdd}_{periodEnd:yyyyMMdd}_{DateTime.Now:yyyyMMddHHmmss}.csv";

                return File(csvData, "text/csv", fileName);
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Error generating CSV report: " + ex.Message;
                return RedirectToAction("BusinessReports");
            }
        }

        private byte[] GenerateBusinessReportCsv(BusinessReportsViewModel data, string reportType)
        {
            try
            {
                using (var memoryStream = new MemoryStream())
                using (var writer = new StreamWriter(memoryStream))
                {
                    // Report Header
                    writer.WriteLine($"Business Analytics Report - {reportType?.ToUpper() ?? "OVERVIEW"}");
                    writer.WriteLine($"Generated: {DateTime.Now:yyyy-MM-dd HH:mm}");
                    writer.WriteLine($"Period: {data.PeriodStart:yyyy-MM-dd} to {data.PeriodEnd:yyyy-MM-dd}");
                    writer.WriteLine("");

                    // Executive Summary
                    writer.WriteLine("EXECUTIVE SUMMARY");
                    writer.WriteLine("Metric,Current Value,Previous Value,Trend %");
                    writer.WriteLine($"Overall Performance,{data.StaffPerformance?.OverallPerformanceScore:F1 ?? 0}%,N/A,0%");
                    writer.WriteLine($"Total Payroll Cost,R{data.FinancialMetrics?.TotalPayrollCost:N0 ?? 0},N/A,{data.FinancialMetrics?.PayrollTrendPercentage:F1 ?? 0}%");
                    writer.WriteLine($"Operational Efficiency,{data.OperationalInsights?.OverallOperationalEfficiency:F1 ?? 0}%,N/A,0%");
                    writer.WriteLine($"Staff Utilization,{data.FinancialMetrics?.StaffUtilizationRate:F1 ?? 0}%,N/A,0%");
                    writer.WriteLine("");

                    // Staff Performance Analytics
                    if (data.StaffPerformance?.PerformanceTrends != null && data.StaffPerformance.PerformanceTrends.Any())
                    {
                        writer.WriteLine("STAFF PERFORMANCE ANALYTICS");
                        writer.WriteLine("Staff Member,Role,Performance Score,Days Worked,Avg Hours/Day,Task Completion %,Punctuality %");
                        foreach (var staff in data.StaffPerformance.PerformanceTrends)
                        {
                            writer.WriteLine($"\"{staff.StaffName ?? "Unknown"}\",\"{staff.Role ?? "Unknown"}\",{staff.PerformanceScore:F1}%,{staff.DaysWorked},{staff.AverageHoursPerDay:F1},{staff.TaskCompletionRate:F1}%,{staff.PunctualityRate:F1}%");
                        }
                        writer.WriteLine("");
                    }

                    // Financial Metrics
                    if (data.FinancialMetrics?.CostByRole != null && data.FinancialMetrics.CostByRole.Any())
                    {
                        writer.WriteLine("FINANCIAL METRICS");
                        writer.WriteLine("Role,Total Cost,Staff Count,Average Cost per Staff");
                        foreach (var role in data.FinancialMetrics.CostByRole)
                        {
                            var avgCost = role.StaffCount > 0 ? role.TotalCost / role.StaffCount : 0;
                            writer.WriteLine($"\"{role.Role ?? "Unknown"}\",R{role.TotalCost:N2},{role.StaffCount},R{avgCost:N2}");
                        }
                        writer.WriteLine("");
                    }

                    // Operational Insights
                    if (data.OperationalInsights != null)
                    {
                        writer.WriteLine("OPERATIONAL INSIGHTS");
                        writer.WriteLine("Recommendation Summary");
                        writer.WriteLine($"\"{data.OperationalInsights.RecommendationSummary ?? "No recommendations available"}\"");
                        writer.WriteLine("");

                        // Staffing Optimization
                        if (data.OperationalInsights.StaffingRecommendations != null && data.OperationalInsights.StaffingRecommendations.Any())
                        {
                            writer.WriteLine("STAFFING OPTIMIZATION");
                            writer.WriteLine("Role,Current Staff,Recommended Change,Optimization Type,Justification");
                            foreach (var staffing in data.OperationalInsights.StaffingRecommendations)
                            {
                                writer.WriteLine($"\"{staffing.Role ?? "Unknown"}\",{staffing.CurrentStaffCount},{staffing.RecommendedStaffCount},\"{staffing.OptimizationType ?? "Unknown"}\",\"{staffing.Justification ?? "No justification provided"}\"");
                            }
                            writer.WriteLine("");
                        }

                        // Leave Pattern Analysis
                        if (data.OperationalInsights.LeavePatterns != null && data.OperationalInsights.LeavePatterns.Any())
                        {
                            writer.WriteLine("LEAVE PATTERN ANALYSIS");
                            writer.WriteLine("Month,Leave Requests,Approved Leaves,Leave Rate %,Most Common Type,Impact Level");
                            foreach (var leave in data.OperationalInsights.LeavePatterns)
                            {
                                writer.WriteLine($"\"{leave.Month ?? "Unknown"}\",{leave.TotalLeaveRequests},{leave.ApprovedLeaves},{leave.LeaveRate:F1}%,\"{leave.MostCommonLeaveType ?? "Unknown"}\",\"{leave.ImpactLevel ?? "Unknown"}\"");
                            }
                        }
                    }

                    writer.Flush();
                    return memoryStream.ToArray();
                }
            }
            catch (Exception ex)
            {
                // Log the error and return a simple error CSV
                using (var memoryStream = new MemoryStream())
                using (var writer = new StreamWriter(memoryStream))
                {
                    writer.WriteLine("Error generating CSV report");
                    writer.WriteLine($"Error: {ex.Message}");
                    writer.WriteLine($"Generated: {DateTime.Now:yyyy-MM-dd HH:mm}");
                    writer.Flush();
                    return memoryStream.ToArray();
                }
            }
        }

        #endregion
    }
}