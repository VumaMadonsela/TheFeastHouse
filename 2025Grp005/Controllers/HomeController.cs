using _2025Grp005.Models;
using iTextSharp.text;
using iTextSharp.text.pdf;
using QRCoder;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Helpers;
using System.Web.Mvc;
using Image = iTextSharp.text.Image;

namespace _2025Grp005.Controllers
{
    public class HomeController : Controller
    {
        Db db = new Db();

        public ActionResult Index()
        {

            //var accountSid = "AC824fec382bfcc0c218181d9916d66411";
            //var authToken = "a7b0b85c8f9b83b9af885b684bb29441";
            //TwilioClient.Init(accountSid, authToken);

            //string url = "https://www.cakedeco.com/751002.gif";

            //Uri uri = new Uri(url);

            //var messageOptions = new CreateMessageOptions(
            //  new PhoneNumber("whatsapp:+27795715152"));
            //messageOptions.From = new PhoneNumber("whatsapp:+14155238886");
            //messageOptions.Body = "testng";
            //messageOptions.MediaUrl.Add(uri);

            //var message = MessageResource.Create(messageOptions);
            //Console.WriteLine(message.Body);

            if (User.IsInRole("Admin"))
            {
                return Redirect("/admin/admin/index");
            }

            if (User.IsInRole("Driver"))
            {
                return Redirect("/Driver/Index");
            }

            if (User.IsInRole("Waiter"))
            {
                return Redirect("/Waiter/Waiter/Index");
            }

            return View();
        }


        public ActionResult Products(int? cid)
        {
           
            if (cid != null && cid != 0)
            {
                var p = db.Products.Where(x => x.Quantity > 0 && x.CategoryId == cid).ToList();
                return View(p);

            }
            else
            {
                var p = db.Products.Where(x => x.Quantity > 0 ).ToList();
                return View(p);
            }
           
        }

        public ActionResult Categories()
        {
            var c = db.Categories.ToList();
            return View(c);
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




        public ActionResult ProductDetails(int? id)
        {

            Product model;
            using (Db db = new Db())
            {
                model = db.Products.FirstOrDefault(x => x.Id == id);
            }

            return View("ProductDetails", model);
        }



        public ActionResult Cart()
        {
            // Init the cart list
            var cart = Session["cart"] as List<CartVM> ?? new List<CartVM>();

            // Check if cart is empty
            if (cart.Count == 0 || Session["cart"] == null)
            {
                ViewBag.Message = "cart is empty.";

                return View();
            }
            // Calculate total and save to ViewBag

            double total = 0;

            foreach (var item in cart)
            {
                total += item.Total;
            }

            int productQuantity = 0;
            int status = 0;
            using (Db db = new Db())

                foreach (var item in cart)
                {

                    //Get Current User Balance
                    var p = db.Products.FirstOrDefault(x => x.Id == item.ProductId);
                    productQuantity += p.Quantity;

                    if (productQuantity < item.Quantity)
                    {
                        status = 1;
                    }
                    //Get Current User Balance
                }
            ViewBag.Stat = status;

            ViewBag.Quant = productQuantity;


            ViewBag.GrandTotal = total;
            ViewBag.Dilivloyal = total - 100;
            // Return view with list
            return View(cart);
        }




        public ActionResult AddtoCart(int productId)
        {

            List<CartVM> cart = Session["cart"] as List<CartVM> ?? new List<CartVM>();

            int qty = 1;

            Db cc = new Db();


            // Init CartVM
            CartVM model = new CartVM();


            using (Db db = new Db())
            {
                // Get the product
                Product product = db.Products.Find(productId);
                int pr = product.Price;

                var productInCart = cart.FirstOrDefault(x => x.ProductId == productId);


                if ((productInCart == null) && (product.Quantity >= 1))
                {

                    cart.Add(new CartVM()
                    {
                        ProductId = product.Id,
                        ProductName = product.Name,
                        Quantity = 1,
                        Price = pr,
                        Image = product.Image,
                        ProductQuant = product.Quantity
                    });

                }


                else if ((productInCart != null) && (product.Quantity - 1 >= productInCart.Quantity))
                {
                    // If it is, increment
                    productInCart.Quantity++;
                }

                {
                    Redirect("/home/cart");
                }

                string dat = DateTime.UtcNow.DayOfWeek.ToString().ToUpper();


            }

            // Get total qty and price and add to model
            int price = 0;

            foreach (var item in cart)
            {
                qty += item.Quantity;

                price += item.Quantity * item.Price;
            }


            model.Quantity = qty;

            model.Price = price;


            // Save cart back to session
            Session["cart"] = cart;

            // Return partial view with model
            return Redirect("/home/cart");
        }



        public ActionResult Getqoutation()
        {

            return View();
        }


        public ActionResult IncrementProduct(int productId)
        {
            // Init cart list
            List<CartVM> cart = Session["cart"] as List<CartVM>;
            using (Db db = new Db())
            {
                Product product = db.Products.Find(productId);

                // Get cartVM from list
                CartVM model = cart.FirstOrDefault(x => x.ProductId == productId);
                if (product.Quantity > model.Quantity)
                {
                    model.Quantity++;
                    // Store needed data
                    var result = new { qty = model.Quantity, price = model.Price };
                    // Return json with data
                    return RedirectToAction("cart");
                }

                else
                {
                    return RedirectToAction("cart");

                }
                // Increment qty

            }

        }

        // GET: /Cart/DecrementProduct
        public ActionResult DecrementProduct(int productId)
        {
            List<CartVM> cart = Session["cart"] as List<CartVM>;
            using (Db db = new Db())
            {
                // Get model from list
                CartVM model = cart.FirstOrDefault(x => x.ProductId == productId);

                // Decrement qty
                if (model.Quantity > 1)
                {
                    model.Quantity--;
                }
                else
                {
                    model.Quantity = 0;
                    cart.Remove(model);
                }

                // Store needed data
                var result = new { qty = model.Quantity, price = model.Price };
                // Return json
                return RedirectToAction("cart");
            }
        }

        // GET: /Cart/RemoveProduct
        public ActionResult RemoveProduct(int productId)
        {
            // Init cart list
            List<CartVM> cart = Session["cart"] as List<CartVM>;
            using (Db db = new Db())
            {
                CartVM model = cart.FirstOrDefault(x => x.ProductId == productId);
                // Remove model from list
                cart.Remove(model);
            }

            return RedirectToAction("cart");

        }



        public ActionResult Clearcart()
        {
            // Init cart list
            List<CartVM> cart = Session["cart"] as List<CartVM>;
            var ck = cart.ToList();

            foreach (var item in ck)
            {
                CartVM model = cart.FirstOrDefault(x => x.ProductId == item.ProductId);
                // Remove model from list
                cart.Remove(model);
            }


            return RedirectToAction("cart");

        }

        public ActionResult Reorder(int id)
        {
            var details = db.OrderDetails.Where(x => x.OrderId == id).ToList();
            List<CartVM> cart = Session["cart"] as List<CartVM> ?? new List<CartVM>();

            foreach (var item in details)
            {
                Product pr = db.Products.Find(item.ProductId);

                cart.Add(new CartVM()
                {
                    Color = item.Color,
                    Image = pr.Image,
                    Price = pr.Price,
                    ProductId = pr.Id,
                    Quantity = item.Quantity,
                    ProductName = pr.Name,
                    ProductQuant = item.Quantity,
                });
            }
            Session["cart"] = cart;



            return Redirect("/home/cart");
        }



        public ActionResult DeliveryFee(int id, string dist)
        {


            double distt = double.Parse(dist.Replace(" ", "").Replace("km", "").Replace(".", ","));


            double delfee = distt * 1;

            Order order = db.Orders.Find(id);

            order.TotalPrice = order.TotalPrice + int.Parse(delfee.ToString().Replace(",", "")) / 10;
            order.DeliveryFee = int.Parse(delfee.ToString().Replace(",", "")) / 10;
            db.SaveChanges();

            return RedirectToAction("PaymentOptions");
        }




        // POST: /Cart/PlaceOrder
        [Authorize]
        public ActionResult PlaceOrder(string shipping)
        {
            // Get cart list
            List<CartVM> cart = Session["cart"] as List<CartVM>;

            // Get username
            string username = User.Identity.Name;
            int orderId = 0;

            using (Db db = new Db())
            {
                Order orderDTO = new Order();

                var add = db.Addresses.Where(x => x.Username == User.Identity.Name).FirstOrDefault();
                if (add == null)
                {
                    TempData["Error"] = "Please add delivery address";
                    return Redirect("/Account/myprofile");
                }





                // Get user id
                var q = db.Users.FirstOrDefault(x => x.Email == username);
                int userId = q.Id;
                int tot = 0;

                foreach (var item in cart)
                {

                    tot = cart.Sum(x => x.Total);
                }

                orderDTO.TotalPrice = tot;
                orderDTO.UserId = userId;
                orderDTO.CreatedAt = DateTime.UtcNow.AddHours(2);
                orderDTO.Statusnum = 1;
                orderDTO.Ordertypenum = 1;
                orderDTO.Ordertype = "STRAIGHT";

                orderDTO.Status = "NEW";
                string deliveryaddress = "";
                if (shipping == "address")
                {
                    deliveryaddress = add.Addres + " " + add.City + " " + add.Province + " " + add.Zip;
                }

                if (shipping == "TOBECOLLECTED")
                {
                    deliveryaddress = "TOBECOLEECTED";
                }
                if (shipping == "non")
                {

                    TempData["Error"] = "Please choose delivery option";
                    return RedirectToAction("Cart");
                }


                orderDTO.Destination = deliveryaddress;

                db.Orders.Add(orderDTO);
                db.SaveChanges();
                orderId = orderDTO.OrderId;


                OrderDetails orderDetailsDTO = new OrderDetails();
                // Add to OrderDetailsDTO
                foreach (var item in cart)
                {
                    orderDetailsDTO.OrderId = orderId;
                    orderDetailsDTO.ProductId = item.ProductId;
                    orderDetailsDTO.Color = item.Color;
                    orderDetailsDTO.Quantity = item.Quantity;
                    orderDetailsDTO.Producttypenum = 1;
                    db.OrderDetails.Add(orderDetailsDTO);
                    db.SaveChanges();
                }
            }

            // Reset session
            Session["cart"] = null;

            return RedirectToAction("PaymentOptions");
        }


        public ActionResult Cartcount()
        {
            List<CartVM> cart = Session["cart"] as List<CartVM>;
            if (cart != null)
            {
                int c = 0;

                foreach (var item in cart)
                {
                    c = c + item.Quantity;
                }

                return Content(c.ToString());
            }
            else
            {
                return Content("0");
            }

        }



        [Authorize]
        public ActionResult PaymentOptions()
        {
            //Intialize List Of OrdersForUserVM
            List<OrdersForUserVM> ordersForUser = new List<OrdersForUserVM>();
            ViewBag.Bal = "";

            using (Db db = new Db())
            {
                //get user id
                User user = db.Users.Where(x => x.Email == User.Identity.Name).FirstOrDefault();
                int userId = user.Id;
                //Intialize List Of OrderVM
                List<OrderVM> orders = db.Orders.Where(x => x.UserId == userId && x.Statusnum == 1).ToArray().Select(x => new OrderVM(x)).OrderByDescending(p => p.CreatedAt).Take(1).ToList();

                string dest = orders.FirstOrDefault().Destination;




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


        /// <summary>
        /// ///////////////////////////////////////////////////
        /// 
        /// 
        /// 
        /// 
        /// 
        /// 
        /// </summary>
        /// <returns></returns>
        /// 








        [Authorize]
        public ActionResult DeductQuantity(Nullable<int> orderid)
        {
            //Intialize List Of OrdersForUserVM
            List<OrdersForUserVM> ordersForUser = new List<OrdersForUserVM>();

            using (Db db = new Db())
            {
                //get user id
                User user = db.Users.Where(x => x.Email == User.Identity.Name).FirstOrDefault();
                int userId = user.Id;
                //Intialize List Of OrderVM

                if (orderid != null)
                {
                    List<OrderVM> orders = db.Orders.Where(x => x.UserId == userId && x.OrderId == orderid).ToArray().Select(x => new OrderVM(x)).OrderByDescending(p => p.CreatedAt).Take(1).ToList();

                    //loop through List Of OrderVMx.
                    foreach (var order in orders)
                    {
                        //Intialize Product Dictionary
                        Dictionary<string, int> productsAndQty = new Dictionary<string, int>();
                        //declare total
                        int total = 0;
                        //Intialize List Of OrderDetailsDTO
                        List<OrderDetails> orderDetailsDTO = db.OrderDetails.Where(x => x.OrderId == order.OrderId).ToList();

                        if (orderDetailsDTO.FirstOrDefault().Product2Id == 0)
                        {



                            //loop through List Of OrderDetailsDTO
                            foreach (var orderDetails in orderDetailsDTO)
                            {
                                //Get The Product
                                Product product = db.Products.Where(x => x.Id == orderDetails.ProductId).FirstOrDefault();
                                //Get The Product Price
                                int price = product.Price;
                                //Get The Product Name
                                string productName = product.Name;
                                //Add to Product dictionary
                                productsAndQty.Add(productName, orderDetails.Quantity);
                                //Get Total
                                total += orderDetails.Quantity * price;

                            }



                            /////////////////////////////////////
                            ////////////////////////////////////
                            ///
                            foreach (var item in orderDetailsDTO)
                            {

                                Partrequest rq = db.Partrequests.Find(item.Product2Id);

                                //Get Current User Balance
                                var p = db.Products.FirstOrDefault(x => x.Id == item.ProductId);
                                int productQuantity = p.Quantity;

                                var productId = item.ProductId; // Set a user ID that you would like to retrieve

                                var dbContext = new Db(); // Your entity framework DbContext

                                // Retrieve a user from the database
                                var product = dbContext.Set<Product>().Find(productId);
                                // Update a property on your user
                                product.Quantity = productQuantity - item.Quantity;
                                // Save the new value to the database
                                dbContext.SaveChanges();

                            }


                            foreach (var item in orderDetailsDTO)
                            {

                                //Get Current User Balance
                                var p = db.Orders.FirstOrDefault(x => x.OrderId == item.OrderId);
                                string productQuantity = p.Status;
                                //Get Current User Balance

                                var orderId = item.OrderId; // Set a user ID that you would like to retrieve

                                var dbContext = new Db(); // Your entity framework DbContext

                                // Retrieve a user from the database
                                var orderr = dbContext.Set<Order>().Find(orderId);
                                // Update a property on your user
                                orderr.Status = "PROCESSING";
                                orderr.Statusnum = 2;

                                GetQuery query = new GetQuery();

                                orderr.OrderCode = query.Main();

                                // Save the new value to the database
                                dbContext.SaveChanges();
                            }


                            //Add to ordersforuserVM List
                            ordersForUser.Add(new OrdersForUserVM()
                            {
                                OrderNumber = order.OrderId,
                                Total = total,
                                ProductsAndQty = productsAndQty,
                                CreatedAt = order.CreatedAt

                            });

                        }

                        else
                        {


                            //loop through List Of OrderDetailsDTO
                            foreach (var orderDetails in orderDetailsDTO)
                            {

                                Partrequest rq = db.Partrequests.Find(orderDetails.Product2Id);

                                //Get The Product
                                Product product = db.Products.Where(x => x.Id == orderDetails.ProductId).FirstOrDefault();
                                //Get The Product Price
                                int price = rq.Price;
                                //Get The Product Name
                                string productName = rq.Partnumber;
                                //Add to Product dictionary
                                productsAndQty.Add(productName, orderDetails.Quantity);
                                //Get Total
                                total += price;

                            }



                            /////////////////////////////////////
                            ////////////////////////////////////
                            ///
                            foreach (var item in orderDetailsDTO)
                            {


                                Partrequest rq = db.Partrequests.Find(item.Product2Id);

                                rq.Status = "PAYMENT RECEIVED";
                                rq.Statusnum = 5;
                                db.SaveChanges();


                            }


                            foreach (var item in orderDetailsDTO)
                            {

                                //Get Current User Balance
                                var p = db.Orders.FirstOrDefault(x => x.OrderId == item.OrderId);
                                string productQuantity = p.Status;
                                //Get Current User Balance

                                var orderId = item.OrderId; // Set a user ID that you would like to retrieve

                                var dbContext = new Db(); // Your entity framework DbContext

                                // Retrieve a user from the database
                                var orderr = dbContext.Set<Order>().Find(orderId);

                                // Update a property on your user
                                orderr.Status = "PROCESSING";
                                orderr.Statusnum = 2;

                                GetQuery query = new GetQuery();

                                orderr.OrderCode = query.Main();

                                // Save the new value to the database
                                dbContext.SaveChanges();
                            }


                            //Add to ordersforuserVM List
                            ordersForUser.Add(new OrdersForUserVM()
                            {
                                OrderNumber = order.OrderId,
                                Total = total,
                                ProductsAndQty = productsAndQty,
                                CreatedAt = order.CreatedAt

                            });


                        }


                    }

                }


                else
                {

                    List<OrderVM> orders = db.Orders.Where(x => x.UserId == userId && x.Statusnum == 1).ToArray().Select(x => new OrderVM(x)).OrderByDescending(p => p.CreatedAt).Take(1).ToList();

                    //loop through List Of OrderVMx.
                    foreach (var order in orders)
                    {
                        //Intialize Product Dictionary
                        Dictionary<string, int> productsAndQty = new Dictionary<string, int>();
                        //declare total
                        int total = 0;
                        //Intialize List Of OrderDetailsDTO
                        List<OrderDetails> orderDetailsDTO = db.OrderDetails.Where(x => x.OrderId == order.OrderId).ToList();

                        if (orderDetailsDTO.FirstOrDefault().Product2Id == 0)
                        {



                            //loop through List Of OrderDetailsDTO
                            foreach (var orderDetails in orderDetailsDTO)
                            {

                                //Get The Product
                                Product product = db.Products.Where(x => x.Id == orderDetails.ProductId).FirstOrDefault();
                                //Get The Product Price
                                int price = product.Price;
                                //Get The Product Name
                                string productName = product.Name;
                                //Add to Product dictionary
                                productsAndQty.Add(productName, orderDetails.Quantity);
                                //Get Total
                                total += orderDetails.Quantity * price;

                            }



                            /////////////////////////////////////
                            ////////////////////////////////////
                            ///
                            foreach (var item in orderDetailsDTO)
                            {

                                Partrequest rq = db.Partrequests.Find(item.Product2Id);


                                //Get Current User Balance
                                var p = db.Products.FirstOrDefault(x => x.Id == item.ProductId);
                                int productQuantity = p.Quantity;
                                //Get Current User Balance


                                var productId = item.ProductId; // Set a user ID that you would like to retrieve

                                var dbContext = new Db(); // Your entity framework DbContext

                                // Retrieve a user from the database
                                var product = dbContext.Set<Product>().Find(productId);

                                // Update a property on your user
                                product.Quantity = productQuantity - item.Quantity;

                                // Save the new value to the database
                                dbContext.SaveChanges();


                            }


                            foreach (var item in orderDetailsDTO)
                            {

                                //Get Current User Balance
                                var p = db.Orders.FirstOrDefault(x => x.OrderId == item.OrderId);
                                string productQuantity = p.Status;
                                //Get Current User Balance

                                var orderId = item.OrderId; // Set a user ID that you would like to retrieve

                                var dbContext = new Db(); // Your entity framework DbContext

                                // Retrieve a user from the database
                                var orderr = dbContext.Set<Order>().Find(orderId);

                                // Update a property on your user
                                orderr.Status = "PROCESSING";
                                orderr.Statusnum = 2;

                                GetQuery query = new GetQuery();

                                orderr.OrderCode = query.Main();

                                // Save the new value to the database
                                dbContext.SaveChanges();
                            }


                            //Add to ordersforuserVM List
                            ordersForUser.Add(new OrdersForUserVM()
                            {
                                OrderNumber = order.OrderId,
                                Total = total,
                                ProductsAndQty = productsAndQty,
                                CreatedAt = order.CreatedAt

                            });

                        }

                        else
                        {


                            //loop through List Of OrderDetailsDTO
                            foreach (var orderDetails in orderDetailsDTO)
                            {

                                Partrequest rq = db.Partrequests.Find(orderDetails.Product2Id);

                                //Get The Product
                                Product product = db.Products.Where(x => x.Id == orderDetails.ProductId).FirstOrDefault();
                                //Get The Product Price
                                int price = rq.Price;
                                //Get The Product Name
                                string productName = rq.Partnumber;
                                //Add to Product dictionary
                                productsAndQty.Add(productName, orderDetails.Quantity);
                                //Get Total
                                total += price;

                            }



                            /////////////////////////////////////
                            ////////////////////////////////////
                            ///
                            foreach (var item in orderDetailsDTO)
                            {


                                Partrequest rq = db.Partrequests.Find(item.Product2Id);

                                rq.Status = "PAYMENT RECEIVED";
                                rq.Statusnum = 5;
                                db.SaveChanges();


                            }


                            foreach (var item in orderDetailsDTO)
                            {

                                //Get Current User Balance
                                var p = db.Orders.FirstOrDefault(x => x.OrderId == item.OrderId);
                                string productQuantity = p.Status;
                                //Get Current User Balance

                                var orderId = item.OrderId; // Set a user ID that you would like to retrieve

                                var dbContext = new Db(); // Your entity framework DbContext

                                // Retrieve a user from the database
                                var orderr = dbContext.Set<Order>().Find(orderId);

                                // Update a property on your user
                                orderr.Status = "PROCESSING";
                                orderr.Statusnum = 2;

                                GetQuery query = new GetQuery();

                                orderr.OrderCode = query.Main();

                                // Save the new value to the database
                                dbContext.SaveChanges();
                            }


                            //Add to ordersforuserVM List
                            ordersForUser.Add(new OrdersForUserVM()
                            {
                                OrderNumber = order.OrderId,
                                Total = total,
                                ProductsAndQty = productsAndQty,
                                CreatedAt = order.CreatedAt

                            });


                        }


                    }

                }







            }




            if (orderid != null)
            {
                return Redirect("/home/ActionQrCode?orderiD=" + orderid);
            }


            //Return View With List Of OrdersForUserVM

            return RedirectToAction("ActionQrCode");
        }



        [Authorize]

        public ActionResult ActionQrCode(Nullable<int> orderiD)
        {

            int wid = 0;
            //Intialize List Of OrdersForUserVM
            List<OrdersForUserVM> ordersForUser = new List<OrdersForUserVM>();

            using (Db db = new Db())
            {
                //get user id
                User user = db.Users.Where(x => x.Email == User.Identity.Name).FirstOrDefault();
                int userId = user.Id;
                //Intialize List Of OrderVM

                if (orderiD != null)
                {

                    List<OrderVM> orders = db.Orders.Where(x => x.UserId == userId && x.OrderId == orderiD).ToArray().Select(x => new OrderVM(x)).OrderByDescending(p => p.CreatedAt).Take(1).ToList();

                    //loop through List Of OrderVMx.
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

                            //Get The Product
                            Product product = db.Products.Where(x => x.Id == orderDetails.ProductId).FirstOrDefault();
                            //Get The Product Price
                            int price = product.Price;
                            //Get The Product Name
                            string productName = product.Name;
                            //Add to Product dictionary
                            productsAndQty.Add(productName, orderDetails.Quantity);
                            //Get Total
                            total += orderDetails.Quantity * price;

                            var dbContext = new Db(); // Your entity framework DbContext

                            // Retrieve a user from the database



                        }



                        /////////////////////////////////////
                        ////////////////////////////////////
                        ///
                        foreach (var item in orderDetailsDTO)
                        {
                            //Get Current User Balance
                            var p = db.Products.FirstOrDefault(x => x.Id == item.ProductId);
                            int productQuantity = p.Quantity;
                            //Get Current User Balance


                            var productId = item.ProductId; // Set a user ID that you would like to retrieve

                            var dbContext = new Db(); // Your entity framework DbContext

                            // Retrieve a user from the database
                            var product = dbContext.Set<Product>().Find(productId);

                            // Update a property on your user

                            // Save the new value to the database
                            dbContext.SaveChanges();
                        }
                        foreach (var item in orderDetailsDTO)
                        {

                            //Get Current User Balance
                            var p = db.Orders.FirstOrDefault(x => x.OrderId == item.OrderId);
                            string productQuantity = p.Status;
                            //Get Current User Balance




                            var orderId = item.OrderId; // Set a user ID that you would like to retrieve

                            var dbContext = new Db(); // Your entity framework DbContext

                            // Retrieve a user from the database
                            var orderr = dbContext.Set<Order>().Find(orderId);

                            if (3 > 2)
                            {
                                wid = orderId;
                            }

                        }


                        int orderid = orders.FirstOrDefault().OrderId;
                        /// qr code generator
                        Order ordd = db.Orders.Find(orderid);

                        string Message = ordd.OrderCode;


                        QRCodeGenerator ObjQr = new QRCodeGenerator();

                        QRCodeData qrCodeData = ObjQr.CreateQrCode(Message, QRCodeGenerator.ECCLevel.Q);

                        Bitmap bitMap = new QRCode(qrCodeData).GetGraphic(20);

                        using (MemoryStream ms = new MemoryStream())

                        {
                            bitMap.Save(ms, System.Drawing.Imaging.ImageFormat.Png);

                            byte[] byteImage = ms.ToArray();

                            var originalDirectory = new DirectoryInfo(string.Format("{0}Images\\Verify", Server.MapPath(@"\")));
                            string pathString = Path.Combine(originalDirectory.ToString(), "\\");

                            if (!Directory.Exists(pathString))
                            {
                                Directory.CreateDirectory(pathString);

                            }

                            ViewBag.Url = "data:image/png;base64," + Convert.ToBase64String(byteImage);
                            bitMap.Save(Server.MapPath("~/images/Verify/" + User.Identity.Name + wid + "qrcode.png"), System.Drawing.Imaging.ImageFormat.Png);
                        }


                        string invon = ordd.OrderCode;
                        System.IO.FileStream fs = new FileStream(Server.MapPath("~/Images/") + invon + ".pdf", FileMode.Create);

                        Document pdfDoc = new Document(PageSize.A4, 25, 25, 25, 15);
                        PdfWriter pdfWriter = PdfWriter.GetInstance(pdfDoc, fs);

                        pdfDoc.Open();

                        try
                        {

                            Order odd = db.Orders.Find(wid);

                            //Top Heading
                            Chunk chunk = new Chunk(DateTime.UtcNow.AddHours(2).ToString(), FontFactory.GetFont("Arial", 5, iTextSharp.text.Font.BOLDITALIC, BaseColor.BLACK));
                            pdfDoc.Add(chunk);

                            //Horizontal Line
                            Paragraph line = new Paragraph(new Chunk(new iTextSharp.text.pdf.draw.LineSeparator(0.0F, 100.0F, BaseColor.BLACK, Element.ALIGN_LEFT, 1)));
                            pdfDoc.Add(line);

                            //Table
                            PdfPTable table = new PdfPTable(5);
                            table.WidthPercentage = 100;
                            //0=Left, 1=Centre, 2=Right
                            table.HorizontalAlignment = 0;
                            table.SpacingBefore = 20f;
                            table.SpacingAfter = 30f;
                            ////////
                            ///

                            //Cell no 1
                            PdfPCell cell = new PdfPCell();
                            cell.Border = 0;
                            Image image = Image.GetInstance(Server.MapPath("~/images/Verify/" + User.Identity.Name + wid + "qrcode.png"));
                            image.ScaleAbsolute(100, 100);
                            cell.AddElement(image);
                            table.AddCell(cell);

                            chunk = new Chunk("ORDER NUM: " + wid + "\nDATE: \n" + odd.CreatedAt + "\nADDRESS: " + odd.Destination + "\nDELIVERY FEE: R " + odd.DeliveryFee + "\nBALANCE DUE :R 0\nTOTAL: R " + odd.TotalPrice, FontFactory.GetFont("Daytona Condensed Light", 8, iTextSharp.text.Font.NORMAL, BaseColor.BLACK));
                            cell = new PdfPCell();
                            cell.Border = 0;
                            var para3 = new Paragraph(chunk);
                            para3.Alignment = Element.ALIGN_LEFT;
                            para3.Alignment = -100;

                            cell.AddElement(para3);
                            table.AddCell(cell);



                            chunk = new Chunk("", FontFactory.GetFont("Daytona Condensed Light", 8, iTextSharp.text.Font.NORMAL, BaseColor.BLACK));
                            cell = new PdfPCell();
                            cell.Border = 0;

                            var para4 = new Paragraph(chunk);
                            para4.Alignment = Element.ALIGN_LEFT;
                            para4.Alignment = -100;

                            cell.AddElement(para4);
                            table.AddCell(cell);



                            chunk = new Chunk("", FontFactory.GetFont("Daytona Condensed Light", 8, iTextSharp.text.Font.NORMAL, BaseColor.BLACK));
                            cell = new PdfPCell();
                            cell.Border = 0;

                            var para5 = new Paragraph(chunk);
                            para5.Alignment = Element.ALIGN_LEFT;
                            para5.Alignment = -100;

                            cell.AddElement(para5);
                            table.AddCell(cell);


                            chunk = new Chunk("The Feast House" + "\n" + "info@TheFeastHouse.com" + "\n" + "Durban North, South Africa" + "\n" + "durban" + "\n" + "Kwazulunatal" + "\n", FontFactory.GetFont("Daytona Condensed Light", 8, iTextSharp.text.Font.NORMAL, BaseColor.BLACK));

                            //Cell no 2
                            cell = new PdfPCell();
                            cell.Border = 0;

                            var para1 = new Paragraph(chunk);
                            para1.Alignment = Element.ALIGN_RIGHT;

                            cell.AddElement(para1);
                            table.AddCell(cell);

                            //Add table to document
                            pdfDoc.Add(table);

                            //Horizontal Line
                            //line = new Paragraph(new Chunk(new iTextSharp.text.pdf.draw.LineSeparator(0.0F, 100.0F, BaseColor.BLACK, Element.ALIGN_LEFT, 1)));
                            //pdfDoc.Add(line);

                            //Table
                            table = new PdfPTable(5);
                            table.WidthPercentage = 100;
                            table.HorizontalAlignment = 0;
                            table.SpacingBefore = 20f;
                            table.SpacingAfter = -0f;

                            //Cell
                            cell = new PdfPCell();
                            chunk = new Chunk("ORDER ITEMS", FontFactory.GetFont("Daytona Condensed Light", 14, iTextSharp.text.Font.BOLD, BaseColor.BLACK));
                            cell.Colspan = 5;
                            var para13 = new Paragraph(chunk);
                            para13.Alignment = Element.ALIGN_CENTER;


                            cell.AddElement(para13);
                            cell.BackgroundColor = BaseColor.WHITE;
                            table.AddCell(cell);

                            table.AddCell("PRUDUCT NUMBER");
                            table.AddCell("TITLE" + Environment.NewLine);
                            table.AddCell("PRICE" + Environment.NewLine);
                            table.AddCell("QUANTITY" + Environment.NewLine);
                            table.AddCell("TOTAL" + Environment.NewLine);
                            pdfDoc.Add(table);





                            var cart = db.OrderDetails.Where(x => x.OrderId == wid);

                            table = new PdfPTable(5);
                            table.WidthPercentage = 100;
                            table.HorizontalAlignment = 0;
                            table.SpacingBefore = 0f;
                            table.SpacingAfter = 30f;




                            foreach (var item in cart)
                            {
                                line = new Paragraph(new Chunk(item.ProductId.ToString(), FontFactory.GetFont("Arial", 8, iTextSharp.text.Font.NORMAL, BaseColor.BLACK)));
                                table.AddCell(line);
                                line = new Paragraph(new Chunk(item.Product.Name.ToString(), FontFactory.GetFont("Arial", 8, iTextSharp.text.Font.NORMAL, BaseColor.BLACK)));
                                table.AddCell(line);

                                line = new Paragraph(new Chunk("R:" + item.Product.Price.ToString(), FontFactory.GetFont("Arial", 8, iTextSharp.text.Font.NORMAL, BaseColor.BLACK)));
                                table.AddCell(line);
                                line = new Paragraph(new Chunk(item.Quantity.ToString(), FontFactory.GetFont("Arial", 8, iTextSharp.text.Font.NORMAL, BaseColor.BLACK)));
                                table.AddCell(line);

                                line = new Paragraph(new Chunk("R:" + (item.Quantity * item.Product.Price).ToString(), FontFactory.GetFont("Arial", 8, iTextSharp.text.Font.NORMAL, BaseColor.BLACK)));
                                table.AddCell(line);

                            }


                            pdfDoc.Add(table);

                            Paragraph para = new Paragraph();
                            para.Add("THANK YOU");
                            pdfDoc.Add(para);

                            //Horizontal Line
                            line = new Paragraph(new Chunk(new iTextSharp.text.pdf.draw.LineSeparator(0.0F, 100.0F, BaseColor.BLACK, Element.ALIGN_LEFT, 1)));
                            pdfDoc.Add(line);

                            pdfWriter.CloseStream = false;
                            pdfDoc.Close();
                            pdfDoc.CloseDocument();
                            fs.Close();


                            return Redirect("/Account/myprofile");
                        }
                        catch (Exception e)
                        {
                            throw e;
                        }

                    }

                }


                else
                {



                    List<OrderVM> orders = db.Orders.Where(x => x.UserId == userId && x.Statusnum == 2).ToArray().Select(x => new OrderVM(x)).OrderByDescending(p => p.CreatedAt).Take(1).ToList();

                    //loop through List Of OrderVMx.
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

                            //Get The Product
                            Product product = db.Products.Where(x => x.Id == orderDetails.ProductId).FirstOrDefault();
                            //Get The Product Price
                            int price = product.Price;
                            //Get The Product Name
                            string productName = product.Name;
                            //Add to Product dictionary
                            productsAndQty.Add(productName, orderDetails.Quantity);
                            //Get Total
                            total += orderDetails.Quantity * price;

                            var dbContext = new Db(); // Your entity framework DbContext

                            // Retrieve a user from the database



                        }



                        /////////////////////////////////////
                        ////////////////////////////////////
                        ///
                        foreach (var item in orderDetailsDTO)
                        {
                            //Get Current User Balance
                            var p = db.Products.FirstOrDefault(x => x.Id == item.ProductId);
                            int productQuantity = p.Quantity;
                            //Get Current User Balance


                            var productId = item.ProductId; // Set a user ID that you would like to retrieve

                            var dbContext = new Db(); // Your entity framework DbContext

                            // Retrieve a user from the database
                            var product = dbContext.Set<Product>().Find(productId);

                            // Update a property on your user

                            // Save the new value to the database
                            dbContext.SaveChanges();
                        }
                        foreach (var item in orderDetailsDTO)
                        {

                            //Get Current User Balance
                            var p = db.Orders.FirstOrDefault(x => x.OrderId == item.OrderId);
                            string productQuantity = p.Status;
                            //Get Current User Balance




                            var orderId = item.OrderId; // Set a user ID that you would like to retrieve

                            var dbContext = new Db(); // Your entity framework DbContext

                            // Retrieve a user from the database
                            var orderr = dbContext.Set<Order>().Find(orderId);

                            if (3 > 2)
                            {
                                wid = orderId;
                            }


                        }
                        int orderid = orders.FirstOrDefault().OrderId;
                        /// qr code generator
                        Order ordd = db.Orders.Find(orderid);

                        string Message = ordd.OrderCode;


                        QRCodeGenerator ObjQr = new QRCodeGenerator();

                        QRCodeData qrCodeData = ObjQr.CreateQrCode(Message, QRCodeGenerator.ECCLevel.Q);

                        Bitmap bitMap = new QRCode(qrCodeData).GetGraphic(20);

                        using (MemoryStream ms = new MemoryStream())

                        {

                            bitMap.Save(ms, System.Drawing.Imaging.ImageFormat.Png);

                            byte[] byteImage = ms.ToArray();

                            var originalDirectory = new DirectoryInfo(string.Format("{0}Images\\Verify", Server.MapPath(@"\")));
                            string pathString = Path.Combine(originalDirectory.ToString(), "\\");

                            if (!Directory.Exists(pathString))
                            {
                                Directory.CreateDirectory(pathString);

                            }

                            ViewBag.Url = "data:image/png;base64," + Convert.ToBase64String(byteImage);
                            bitMap.Save(Server.MapPath("~/images/Verify/" + User.Identity.Name + wid + "qrcode.png"), System.Drawing.Imaging.ImageFormat.Png);
                        }


                        string invon = ordd.OrderCode;
                        System.IO.FileStream fs = new FileStream(Server.MapPath("~/Images/") + invon + ".pdf", FileMode.Create);

                        Document pdfDoc = new Document(PageSize.A4, 25, 25, 25, 15);
                        PdfWriter pdfWriter = PdfWriter.GetInstance(pdfDoc, fs);

                        pdfDoc.Open();


                        try
                        {



                            Order odd = db.Orders.Find(wid);
                           
                            //Top Heading
                            Chunk chunk = new Chunk(DateTime.UtcNow.AddHours(2).ToString(), FontFactory.GetFont("Arial", 5, iTextSharp.text.Font.BOLDITALIC, BaseColor.BLACK));
                            pdfDoc.Add(chunk);

                            //Horizontal Line
                            Paragraph line = new Paragraph(new Chunk(new iTextSharp.text.pdf.draw.LineSeparator(0.0F, 100.0F, BaseColor.BLACK, Element.ALIGN_LEFT, 1)));
                            pdfDoc.Add(line);


                            //Table
                            PdfPTable table = new PdfPTable(5);
                            table.WidthPercentage = 100;
                            //0=Left, 1=Centre, 2=Right
                            table.HorizontalAlignment = 0;
                            table.SpacingBefore = 20f;
                            table.SpacingAfter = 30f;
                            ////////
                            ///






                            //Cell no 1
                            PdfPCell cell = new PdfPCell();
                            cell.Border = 0;
                            Image image = Image.GetInstance(Server.MapPath("~/images/Verify/" + User.Identity.Name + wid + "qrcode.png"));
                            image.ScaleAbsolute(100, 100);
                            cell.AddElement(image);
                            table.AddCell(cell);




                            chunk = new Chunk("ORDER NUM: " + wid + "\nDATE: \n" + odd.CreatedAt + "\nADDRESS: " + odd.Destination + "\nDELIVERY FEE: R " + odd.DeliveryFee + "\nBALANCE DUE :R 0\nTOTAL: R " + odd.TotalPrice, FontFactory.GetFont("Daytona Condensed Light", 8, iTextSharp.text.Font.NORMAL, BaseColor.BLACK));
                            cell = new PdfPCell();
                            cell.Border = 0;
                            var para3 = new Paragraph(chunk);
                            para3.Alignment = Element.ALIGN_LEFT;
                            para3.Alignment = -100;

                            cell.AddElement(para3);
                            table.AddCell(cell);




                            chunk = new Chunk("", FontFactory.GetFont("Daytona Condensed Light", 8, iTextSharp.text.Font.NORMAL, BaseColor.BLACK));
                            cell = new PdfPCell();
                            cell.Border = 0;

                            var para4 = new Paragraph(chunk);
                            para4.Alignment = Element.ALIGN_LEFT;
                            para4.Alignment = -100;

                            cell.AddElement(para4);
                            table.AddCell(cell);



                            chunk = new Chunk("", FontFactory.GetFont("Daytona Condensed Light", 8, iTextSharp.text.Font.NORMAL, BaseColor.BLACK));
                            cell = new PdfPCell();
                            cell.Border = 0;

                            var para5 = new Paragraph(chunk);
                            para5.Alignment = Element.ALIGN_LEFT;
                            para5.Alignment = -100;
                            cell.AddElement(para5);
                            table.AddCell(cell);


                            chunk = new Chunk("The Feast House" + "\n" + "Info@TheFeastHouse.com" + "\n" + "Durban North, South Africa" + "\n" + "durban" + "\n" + "Kwazulunatal" + "\n", FontFactory.GetFont("Daytona Condensed Light", 8, iTextSharp.text.Font.NORMAL, BaseColor.BLACK));

                            //Cell no 2
                            cell = new PdfPCell();
                            cell.Border = 0;

                            var para1 = new Paragraph(chunk);
                            para1.Alignment = Element.ALIGN_RIGHT;


                            cell.AddElement(para1);
                            table.AddCell(cell);



                            //Add table to document
                            pdfDoc.Add(table);

                            //Horizontal Line
                            //line = new Paragraph(new Chunk(new iTextSharp.text.pdf.draw.LineSeparator(0.0F, 100.0F, BaseColor.BLACK, Element.ALIGN_LEFT, 1)));
                            //pdfDoc.Add(line);

                            //Table
                            table = new PdfPTable(5);
                            table.WidthPercentage = 100;
                            table.HorizontalAlignment = 0;
                            table.SpacingBefore = 20f;
                            table.SpacingAfter = -0f;

                            //Cell
                            cell = new PdfPCell();
                            chunk = new Chunk("ORDER ITEMS", FontFactory.GetFont("Daytona Condensed Light", 14, iTextSharp.text.Font.BOLD, BaseColor.BLACK));
                            cell.Colspan = 5;
                            var para13 = new Paragraph(chunk);
                            para13.Alignment = Element.ALIGN_CENTER;


                            cell.AddElement(para13);
                            cell.BackgroundColor = BaseColor.WHITE;
                            table.AddCell(cell);

                            table.AddCell("PRODUCT NUMBER");
                            table.AddCell("TITLE" + Environment.NewLine);
                            table.AddCell("PRICE" + Environment.NewLine);
                            table.AddCell("QUANTITY" + Environment.NewLine);
                            table.AddCell("TOTAL" + Environment.NewLine);
                            pdfDoc.Add(table);



                            var cart = db.OrderDetails.Where(x => x.OrderId == wid);

                            table = new PdfPTable(5);
                            table.WidthPercentage = 100;
                            table.HorizontalAlignment = 0;
                            table.SpacingBefore = 0f;
                            table.SpacingAfter = 30f;




                            foreach (var item in cart)
                            {
                                line = new Paragraph(new Chunk(item.ProductId.ToString(), FontFactory.GetFont("Arial", 8, iTextSharp.text.Font.NORMAL, BaseColor.BLACK)));
                                table.AddCell(line);
                                line = new Paragraph(new Chunk(item.Product.Name.ToString(), FontFactory.GetFont("Arial", 8, iTextSharp.text.Font.NORMAL, BaseColor.BLACK)));
                                table.AddCell(line);

                                line = new Paragraph(new Chunk("R:" + item.Product.Price.ToString(), FontFactory.GetFont("Arial", 8, iTextSharp.text.Font.NORMAL, BaseColor.BLACK)));
                                table.AddCell(line);
                                line = new Paragraph(new Chunk(item.Quantity.ToString(), FontFactory.GetFont("Arial", 8, iTextSharp.text.Font.NORMAL, BaseColor.BLACK)));
                                table.AddCell(line);

                                line = new Paragraph(new Chunk("R:" + (item.Quantity * item.Product.Price).ToString(), FontFactory.GetFont("Arial", 8, iTextSharp.text.Font.NORMAL, BaseColor.BLACK)));
                                table.AddCell(line);


                            }


                            pdfDoc.Add(table);



                            Paragraph para = new Paragraph();
                            para.Add("THANK YOU");
                            pdfDoc.Add(para);

                            //Horizontal Line
                            line = new Paragraph(new Chunk(new iTextSharp.text.pdf.draw.LineSeparator(0.0F, 100.0F, BaseColor.BLACK, Element.ALIGN_LEFT, 1)));
                            pdfDoc.Add(line);

                            pdfWriter.CloseStream = false;
                            pdfDoc.Close();
                            pdfDoc.CloseDocument();
                            fs.Close();


                            return Redirect("/Account/myprofile");
                        }
                        catch (Exception e)
                        {
                            throw e;
                        }

                    }



                }



            }

            return Redirect("/Account/myprofile");

        }










        ///Semester 2
        ///
        [Authorize, HttpGet]
        public ActionResult Requestpart()
        {
            return View();
        }




        [HttpPost, Authorize]
        public ActionResult Requestpart(Partrequest model, HttpPostedFileBase file)
        {

            string filename = "";

            if (file.ContentLength != null && file.InputStream != null)
            {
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


                        return View(model);


                    }
                }
                filename = file.FileName;

            }

            Partrequest pr = new Partrequest()
            {
                Useremail = User.Identity.Name,
                Condition = model.Condition,
                Date = DateTime.Now,
                Partcarmodel = model.Partcarmodel,
                Partimage = filename,
                Partnumber = model.Partnumber,
                Price = 0,
                Status = "REQUEST SUBMITED",
                Statusnum = 1,
            };

            db.Partrequests.Add(pr);
            db.SaveChanges();


            int id = pr.Id;





            //create necessary directories
            var originalDirectory = new DirectoryInfo(string.Format("{0}Images\\Uploads", Server.MapPath(@"\")));
            var pathString1 = Path.Combine(originalDirectory.ToString(), "Parts");
            var pathString2 = Path.Combine(originalDirectory.ToString(), "Parts\\" + id.ToString());
            var pathString3 = Path.Combine(originalDirectory.ToString(), "Parts\\" + id.ToString() + "\\Thumbs");
            var pathString4 = Path.Combine(originalDirectory.ToString(), "Parts\\" + id.ToString() + "\\Gallery");
            var pathString5 = Path.Combine(originalDirectory.ToString(), "Parts\\" + id.ToString() + "\\Gallery\\Thumbs");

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
                        return View(model);
                    }
                }
                //initilize image name
                string imageName = file.FileName;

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

            return Redirect("/home/myrequests");

        }

        [Authorize]
        public ActionResult Myrequests()
        {
            var rq = db.Partrequests.Where(x => x.Useremail == User.Identity.Name).ToList();

            return View(rq);
        }


        public ActionResult Requestdetails(int id)
        {
            Partrequest rq = db.Partrequests.Find(id);
            return View(rq);
        }


        public ActionResult Requestdeliveryoptions(int id)
        {
            Partrequest rq = db.Partrequests.Find(id);

            User user = db.Users.FirstOrDefault(x => x.Email == User.Identity.Name);

            Order ord = new Order()
            {
                CreatedAt = DateTime.Now,
                DeliveryFee = 0,
                Destination = "TOBECOLLECTED",
                OrderCode = "",
                Status = "NEW",
                Statusnum = 1,
                TotalPrice = rq.Price,
                UserId = user.Id,
                User = user,
            };
            db.Orders.Add(ord);
            db.SaveChanges();

            Partrequest rqq = db.Partrequests.Find(id);
            rqq.Orderid = ord.OrderId;
            db.SaveChanges();

            Product pr = db.Products.FirstOrDefault();

            OrderDetails det = new OrderDetails()
            {
                OrderId = ord.OrderId,
                ProductId = pr.Id,
                Producttypenum = 2,
                Quantity = 1,
                Product2Id = rq.Id,

            };

            db.OrderDetails.Add(det);
            db.SaveChanges();

            return Redirect("/home/getdeliveryadd?id=" + rq.Id);
        }




        public ActionResult Getdeliveryadd(int id)
        {
            Partrequest rq = db.Partrequests.Find(id);
            return View(rq);
        }



        public ActionResult Savedeliveryadd(int id)
        {
            var add = db.Addresses.Where(x => x.Username == User.Identity.Name).FirstOrDefault();
            if (add == null)
            {
                TempData["Error"] = "Please add delivery address";
                return Redirect("/Account/myprofile");
            }

            else
            {


                string deliveryaddress = add.Addres + " " + add.City + " " + add.Province + " " + add.Zip;


                Partrequest rq = db.Partrequests.Find(id);

                Order ord = db.Orders.Find(rq.Orderid);
                ord.Destination = deliveryaddress;
                db.SaveChanges();

                return Redirect("/home/paymentoptions");
            }
        }



        public ActionResult Updaterequestpaymentstatus(int? id)
        {
            Partrequest rq = db.Partrequests.Find(id);


            rq.Status = "Payment received";
            rq.Statusnum = 5;
            db.SaveChanges();

            Order ord = new Order()
            {
                CreatedAt = DateTime.Now,

            };

            return View();
        }



        public ActionResult viewslip(int id)
        {
            Order o = db.Orders.Find(id);

            ViewBag.S = o.OrderCode + ".pdf";

            return View();
        }


        [HttpGet, Authorize]
        public ActionResult Rateservice()
        {
            return View();
        }

        [HttpPost, Authorize]
        public ActionResult Rateservice(Servicerating model)
        {
            Servicerating sr = new Servicerating()
            {
                Comment = model.Comment,
                Usereamil = User.Identity.Name,
                Date = DateTime.UtcNow.AddHours(2),
                Rating = model.Rating,
                Servicename = model.Servicename,
            };
            db.Serviceratings.Add(sr);
            db.SaveChanges();

            var roo = db.Serviceratings.Where(x => x.Servicename == model.Servicename).ToList();

            Ratingoverview ro = db.Ratingoverviews.FirstOrDefault(x => x.Servicename == model.Servicename);

            if (ro != null)
            {
                ro.Ratingscore = roo.Average(x => x.Rating);
                db.SaveChanges();
            }

            else
            {
                Ratingoverview rro = new Ratingoverview()
                {
                    Ratingscore = model.Rating,
                    Servicename = model.Servicename
                };
                db.Ratingoverviews.Add(rro);
                db.SaveChanges();
            }

            return RedirectToAction("Thankyouforyourfeedback");
        }


        public ActionResult Thankyouforyourfeedback()
        {
            return View();
        }




        public ActionResult comments()
        {
            var c = db.Serviceratings.ToList();
            return View(c);
        }

        public ActionResult Allratings()
        {
            var r = db.Serviceratings.ToList();
            return View(r);
        }

        public ActionResult Camera()
        {
            return View();
        }

        public ActionResult del()
        {
            var d = db.Deliveries.ToList();
            return View(d);
        }

        public ActionResult o()
        {
            var o = db.Orders.Where(x => x.OrderCode == "CSPCNCFURHFVJSOQPTDB").ToList();
            return View(o);
        }

        public ActionResult Vacancies()
        {
            // If the logged-in user is an Admin, redirect them to the Admin Job Management page
            if (User.Identity.IsAuthenticated && User.IsInRole("Admin"))
            {
                return RedirectToAction("Index", "JobVacancies");
            }

            // Only show active jobs that haven’t passed the closing date
            var jobs = db.JobVacancies
                .Where(j => j.IsActive && j.ClosingDate >= DateTime.Now)
                .ToList();

            // Get the logged-in user's email (if logged in)
            var userEmail = User.Identity.IsAuthenticated ? User.Identity.Name : null;

            // Default empty list for guests
            var appliedJobIds = new List<int>();

            if (!string.IsNullOrEmpty(userEmail))
            {
                // Get the list of jobs this user has already applied for
                appliedJobIds = db.JobApplications
                    .Where(a => a.Email == userEmail)
                    .Select(a => a.JobVacancyId)
                    .ToList();
            }

            // Pass list to the View so Apply → Track can switch dynamically
            ViewBag.AppliedJobIds = appliedJobIds;

            return View(jobs);
        }



    }
}