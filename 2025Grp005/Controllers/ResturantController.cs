using _2025Grp005.Models;
using iTextSharp.text;
using iTextSharp.text.pdf;
using QRCoder;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net.Mail;
using System.Web;
using System.Web.Mvc;
using Image = iTextSharp.text.Image;

namespace _2025Grp005.Controllers
{
    [Authorize]
    public class ResturantController : Controller
    {
        // GET: Resturant

        Db db = new Db();

        public ActionResult Index()
        {
            return View();
        }



        public ActionResult EventsCalender()
        {
            using (Db dc = new Db())
            {
                var events = dc.EventBookings.ToList();
                return new JsonResult { Data = events, JsonRequestBehavior = JsonRequestBehavior.AllowGet };
            }
        }


        public ActionResult Startbooking(string Eventdatetime)
        {

            EventBooking model = new EventBooking();
            model.Eventdatetime = DateTime.Parse(Eventdatetime);
            model.Languages = new SelectList(db.Languages.ToList(), "Languagename", "Languagename");
            return View(model);
        }

        [HttpPost]
        public ActionResult Startbooking(EventBooking model)
        {
            DateTime originalDate = model.Eventdatetime;

            TimeSpan newTime = new TimeSpan(model.Eventtime.Hour, model.Eventtime.Minute, model.Eventtime.Second);

            var evt = originalDate.Date.ToString("yyyy-MM-dd") + " " + newTime;

            DateTime tt = DateTime.Parse(evt);

            var evlent = model.End - tt;

            if (evlent.Hours > 6)
            {
                model.Languages = new SelectList(db.Languages.ToList(), "Languagename", "Languagename");
                ModelState.AddModelError("", "Invalid Event Length, We Only Accomodate Events of Up To 6 Hours");
                return View(model);
            }

            if (model.NumberofGuests < 8)
            {
               
                model.Languages = new SelectList(db.Languages.ToList(), "Languagename", "Languagename");
                ModelState.AddModelError("", "Invalid Number, We Only Allow  Between 8 To 50 Number of Guests");
                return View(model);
            }

            if (model.End < DateTime.UtcNow.AddHours(2))
            {
                model.Languages = new SelectList(db.Languages.ToList(), "Languagename", "Languagename");
                ModelState.AddModelError("", "Invalid Event End Date and Time");
                return View(model);
            }

            if (model.End < tt)
            {
                model.Languages = new SelectList(db.Languages.ToList(), "Languagename", "Languagename");
                ModelState.AddModelError("", "Invalid Event End Date and Time");
                return View(model);
            }

            if (model.NumberofGuests > 50 || model.NumberofGuests < 8)
            {
                model.Languages = new SelectList(db.Languages.ToList(), "Languagename", "Languagename");
                ModelState.AddModelError("", "Invalid Number, We Only Allow  Between 8 To 50 Number of Guests");
                return View(model);
            }


            EventBooking eb = new EventBooking()
            {
                Email = User.Identity.Name,
                Date = DateTime.UtcNow.AddHours(2),
                Description = model.Description,
                Eventdatetime = tt,
                Eventtime = model.Eventtime,
                IsFullDay = false,
                NumberofGuests = model.NumberofGuests,
                ThemeColor = "Red",
                Status = "Booked",
                End = model.End,
                Statusnum = 1,
                Language = model.Language,
                Trackingstatus = "Booking initiated"
            };
            db.EventBookings.Add(eb);
            db.SaveChanges();

            return Redirect($"/Resturant/EventManu?evid={eb.Id}");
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
                var p = db.Products.Where(x => x.Quantity > 0).ToList();
                return View(p);
            }

        }



        public ActionResult EventbookingRequests()
        {
            var evb = db.EventBookings.Where(x => x.Email == User.Identity.Name).ToList();

            return View(evb);
        }

        public ActionResult EventManu(int evid)
        {
            ViewBag.evid = evid;
            ViewBag.ms = db.EventMenus.Where(x => x.EventId == evid).ToList().Count;
            return View();
        }

        public ActionResult EventMenus(int evid)
        {
            var evs = db.EventMenus.Where(x => x.EventId == evid).ToList();
            return View(evs);
        }




        public ActionResult Addtoeventmenu(int pid, int evid)
        {
            EventBooking eb = db.EventBookings.Find(evid);
            Product p = db.Products.Find(pid);
            EventMenu em = new EventMenu()
            {
                EventId = evid,
                ProductId = pid,
                Qty = eb.NumberofGuests,
                Price = p.Price
            };
            db.EventMenus.Add(em);

            eb.MenuCost = eb.MenuCost + p.Price * eb.NumberofGuests;
            db.SaveChanges();

            return Redirect($"/Resturant/EventManu?evid={evid}");
        }


        public ActionResult Addmenuinfo(int evid, int id)
        {
            EventMenu em = db.EventMenus.Find(id);
            em.EventId = evid;
            return View(em);
        }

        [HttpPost]
        public ActionResult Addmenuinfo(EventMenu model)
        {
            EventMenu em = db.EventMenus.Find(model.Id);
            em.Qty = model.Qty;
            em.Moreinfo = model.Moreinfo;
            em.doesItApplyToAll = model.doesItApplyToAll;
            em.ApplyToQty = model.doesItApplyToAll ? em.Qty : model.ApplyToQty;
            db.SaveChanges();

            EventBooking evb = db.EventBookings.Find(model.EventId);
            evb.MenuCost = (evb.MenuCost - (em.Product.Price * evb.NumberofGuests)) + em.Product.Price * em.Qty;


            return Redirect($"/Resturant/EventManu?evid={em.EventId}");
        }

        public ActionResult Sendeventbooking(int evid)
        {
            EventBooking eb = db.EventBookings.Find(evid);
            eb.Statusnum = 3;
            eb.Trackingstatus = "Event Booking Initiation sent";
            db.SaveChanges();
            return RedirectToAction("EventbookingRequests");
        }


        public ActionResult AddGuestList(int evid, GuestList model)
        {
            model.EventId = evid;
            return View(model);
        }


        [HttpPost]
        public ActionResult AddGuestList(GuestList model)
        {

            GuestList gl = new GuestList()
            {
                Email = model.Email,
                EventId = model.EventId,
                Name = model.Name,
                WhatsAppnumber = model.WhatsAppnumber,
            };
            db.GuestLists.Add(gl);
            db.SaveChanges();

            GuestList ll = db.GuestLists.Find(gl.Id);
            ll.ThicketCode = gl.Id.ToString() + ".pdf";
            db.SaveChanges();

            return Redirect("/Resturant/AddGuestList?evid=" + model.EventId);
        }

        public ActionResult GuestLists(int evid)
        {
            var gl = db.GuestLists.Where(x => x.EventId == evid).ToList();
            return View(gl);
        }


        public ActionResult ProductDetails(int id, int evid)
        {

            Product model;
            using (Db db = new Db())
            {
                model = db.Products.FirstOrDefault(x => x.Id == id);
            }

            return View("ProductDetails", model);
        }

        public ActionResult Sendeventinvitation(int evid)
        {
            var gl = db.GuestLists.Where(x => x.EventId == evid).ToList();

            foreach (var item in gl)
            {
                EventBooking ev = db.EventBookings.Find(evid);
                ev.Statusnum = 2;
                ev.Trackingstatus = "Event invintation sent";
                db.SaveChanges();

                string qr = item.Id.ToString();

                QRCodeGenerator ObjQr = new QRCodeGenerator();

                QRCodeData qrCodeData = ObjQr.CreateQrCode(qr, QRCodeGenerator.ECCLevel.Q);

                Bitmap bitMap = new QRCode(qrCodeData).GetGraphic(20);

                using (MemoryStream ms = new MemoryStream())

                {

                    bitMap.Save(ms, System.Drawing.Imaging.ImageFormat.Png);

                    byte[] byteImage = ms.ToArray();

                    ViewBag.Url = "data:image/png;base64," + Convert.ToBase64String(byteImage);
                    bitMap.Save(Server.MapPath("~/Images/" + item.Id.ToString() + ".png"), System.Drawing.Imaging.ImageFormat.Png);
                }

                string invon = item.Id.ToString();
                System.IO.FileStream fs = new FileStream(Server.MapPath("~/Images/") + invon + ".pdf", FileMode.Create);

                Document pdfDoc = new Document(PageSize.A6, 25, 25, 25, 15);
                PdfWriter pdfWriter = PdfWriter.GetInstance(pdfDoc, fs);

                pdfDoc.Open();

                try
                {
                    //Top Heading
                    Chunk chunk = new Chunk(DateTime.UtcNow.AddHours(2).ToString(), FontFactory.GetFont("Arial", 5, iTextSharp.text.Font.BOLDITALIC, BaseColor.BLACK));
                    pdfDoc.Add(chunk);

                    //Horizontal Line
                    Paragraph line = new Paragraph(new Chunk(new iTextSharp.text.pdf.draw.LineSeparator(0.0F, 100.0F, BaseColor.BLACK, Element.ALIGN_LEFT, 1)));
                    pdfDoc.Add(line);

                    //Table
                    PdfPTable table = new PdfPTable(2);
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
                    Image image = Image.GetInstance(Server.MapPath("~/images/" + item.Id.ToString() + ".png"));
                    image.ScaleAbsolute(100, 100);
                    cell.AddElement(image);
                    table.AddCell(cell);


                    chunk = new Chunk("TICKET NUM: " + item.Id + "\nEVENT DATE: \n" + ev.Eventdatetime + "\n: " + ev.Description + "\nWCODE :" + item.WhatsAppnumber, FontFactory.GetFont("Daytona Condensed Light", 8, iTextSharp.text.Font.NORMAL, BaseColor.BLACK));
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



                    //Cell no 2
                    chunk = new Chunk("TICKET TYPE :\n" + "GENERAL", FontFactory.GetFont("Daytona Condensed Light", 8, iTextSharp.text.Font.NORMAL, BaseColor.BLACK));
                    cell = new PdfPCell();
                    cell.Border = 0;

                    var para1 = new Paragraph(chunk);
                    para1.Alignment = Element.ALIGN_RIGHT;


                    cell.AddElement(para1);
                    table.AddCell(cell);

                    pdfDoc.Add(table);

                    Paragraph para = new Paragraph();
                    para.Add("Please keep This Ticket Safe");
                    pdfDoc.Add(para);

                    //Horizontal Line
                    line = new Paragraph(new Chunk(new iTextSharp.text.pdf.draw.LineSeparator(0.0F, 100.0F, BaseColor.BLACK, Element.ALIGN_LEFT, 1)));
                    pdfDoc.Add(line);

                    pdfWriter.CloseStream = true;
                    pdfDoc.Close();
                    pdfDoc.CloseDocument();
                    fs.Close();
                    fs.Close();


                    string sender = "zuzokuhlembhele1@gmail.com";
                    string password = "vyaomayninzrmxej";


                    string recipient = item.Email;
                    SmtpClient client = new SmtpClient("smtp.gmail.com");

                    client.Port = 587;
                    client.DeliveryMethod = SmtpDeliveryMethod.Network;
                    client.UseDefaultCredentials = false;
                    System.Net.NetworkCredential credentials = new System.Net.NetworkCredential(sender, password);
                    client.EnableSsl = true;
                    client.Credentials = credentials;
                    Attachment data = new Attachment(Server.MapPath("~/Images/" + invon + ".pdf"));

                    var mail = new MailMessage(sender.Trim(), recipient.Trim());

                    mail.Subject = "YOUR EVENT TICKET";
                    mail.Body = $"Goodday {ev.Email} please note you have been invited for {ev.Description}";
                    mail.Attachments.Add(data);
                    mail.Priority = MailPriority.High;

                    client.Send(mail);

                }
                catch (Exception ex)
                {
                    pdfWriter.CloseStream = true;
                    pdfDoc.Close();
                    pdfDoc.CloseDocument();
                    fs.Close();
                    fs.Close();
                    throw ex;
                }

            }
            return Redirect("/resturant/EventbookingRequests");

        }


        public ActionResult AddEventExtras()
        {
            return View();
        }

        [HttpPost]
        public ActionResult AddEventExtras(EventBooking model)
        {
            model.Trackingstatus = "Event Extras updated";
            model.Statusnum = 5;


            db.SaveChanges();
            return RedirectToAction("EventbookingRequests");
        }


        public ActionResult Eventcheckin()
        {
            return View();
        }


        public ActionResult CheckIn(string qr)
        {

            var evg = db.GuestLists.FirstOrDefault(x => x.Id.ToString() == qr);

            if (evg != null)
            {
                evg.IsCheckedIn = true;
                db.SaveChanges();
                return RedirectToAction("CheckedIn");
            }
            else
            {
                return RedirectToAction("CheckinFailed");

            }

        }

        public ActionResult CheckedIn()
        {
            return View();
        }

        public ActionResult CheckinFailed()
        {
            return View();
        }

        public ActionResult ViewCheckedinGuestLists(int evid)
        {
            var gl = db.GuestLists.Where(x => x.EventId == evid && x.IsCheckedIn == true).ToList();
            return View(gl);
        }


        public ActionResult CancelEvent(int evid)
        {
            EventBooking ev = db.EventBookings.Find(evid);
            return View(ev);
        }


        public ActionResult ModifyItemIgres(int evid, int id)
        {

            if (db.CustomMenuItemIngres.Any(x => x.EventMenu.EventId == evid))
            {

            }
            else
            {
                EventMenu em = db.EventMenus.Find(id);

                var pingr = db.ProductIngredients.Where(x => x.ProductId == em.ProductId && x.isOptional == true).ToList();

                foreach (var item in pingr)
                {
                    CustomMenuItemIngre cmii = new CustomMenuItemIngre()
                    {
                        EventMenuId = id,
                        IngredientId = item.IngredientId
                    };
                    db.CustomMenuItemIngres.Add(cmii);
                    db.SaveChanges();
                }

            }
            var mingr = db.CustomMenuItemIngres.Where(x => x.EventMenuId == id && x.IsRemoved == false).ToList();
            return View(mingr);
        }

        public ActionResult RemoveMenuIngr(int evid, int cmiiid)
        {
            CustomMenuItemIngre cmii = db.CustomMenuItemIngres.Find(cmiiid);
            cmii.IsRemoved = true;
            cmii.EventMenu.Price = cmii.EventMenu.Price - cmii.Ingredient.Price;
            db.SaveChanges();

            return Redirect($"/Resturant/Addmenuinfo?evid={evid}&id={cmii.EventMenuId}");
        }


        public ActionResult EventExtras(int evid)
        {

            List<String> l = new List<string>();
            l.Add("Basic");
            l.Add("Premium");
            l.Add("Luxury");
            EventExtra ee = new EventExtra();

            if (db.EventExtras.Any(x => x.EventId == evid))
            {
                ee = db.EventExtras.FirstOrDefault(x => x.EventId == evid);
            }

            ee.Trasportpackages = new SelectList(l);
            ee.EventId = evid;

            return View(ee);
        }


        [HttpPost]
        public ActionResult EventExtras(EventExtra model)
        {

            if (!db.EventExtras.Any(x => x.EventId == model.EventId))
            {
                EventExtra ee = new EventExtra()
                {
                    EventId = model.EventId,
                    EnableExtraOrders = model.EnableExtraOrders,
                    WantsCustomSitting = model.WantsCustomSitting,
                    WantsCustomWaitressCustumeColor = model.WantsCustomWaitressCustumeColor,
                    WantsMusic = model.WantsMusic,
                    Eventthemevehicledecoration = model.Eventthemevehicledecoration,
                    ExtraOrdersMaxBudget = model.ExtraOrdersMaxBudget,
                    Numberofguesttopickup = model.Numberofguesttopickup,
                    PickUploactionorAddress = model.PickUploactionorAddress,
                    Transportpickuptime = model.Transportpickuptime,
                    PlaylistorGenreorArtist = model.PlaylistorGenreorArtist,
                    TransportPackegeId = model.TransportPackegeId,
                    WantsTransport = model.WantsTransport,
                    Transportfee =  (model.WantsTransport && model.Numberofguesttopickup > 0 ? model.Numberofguesttopickup * 10 : 0) +    ((model.WantsTransport && model.Numberofguesttopickup > 0 ? model.Numberofguesttopickup * 20 : 0) > 0 &&model.Eventthemevehicledecoration ?  5 * model.Numberofguesttopickup :0  )

                };
                db.EventExtras.Add(ee);
                db.SaveChanges();
            }
            else
            {
                EventExtra ee = db.EventExtras.FirstOrDefault(x => x.EventId == model.EventId);
                
                ee.EventId = model.EventId;
                ee.EnableExtraOrders = model.EnableExtraOrders;
                ee.WantsCustomSitting = model.WantsCustomSitting;
                ee.WantsCustomWaitressCustumeColor = model.WantsCustomWaitressCustumeColor;
                ee.WantsMusic = model.WantsMusic;
                ee.Eventthemevehicledecoration = model.Eventthemevehicledecoration;
                ee.ExtraOrdersMaxBudget = model.ExtraOrdersMaxBudget;
                ee.Numberofguesttopickup = model.Numberofguesttopickup;
                ee.PickUploactionorAddress = model.PickUploactionorAddress;
                ee.Transportpickuptime = model.Transportpickuptime;
                ee.PlaylistorGenreorArtist = model.PlaylistorGenreorArtist;
                ee.TransportPackegeId = model.TransportPackegeId;
                ee.WantsTransport = model.WantsTransport;
                ee.Transportfee = model.WantsTransport && model.Numberofguesttopickup > 0 ? model.Numberofguesttopickup * 10 : 0;
                db.SaveChanges();
            }
           

            return Redirect($"/Resturant/BookingSummary?evid={model.EventId}");
        }


        public ActionResult BookingSummary(int evid)
        {

            EventBooking eba = db.EventBookings.Find(evid);

            EventExtra ee = db.EventExtras.FirstOrDefault(x => x.EventId == evid);

            var tm = eba.End - eba.Eventdatetime;

            eba.BookingFee = eba.NumberofGuests * 10 + (tm.Hours * 10);
            eba.EventCost = (eba.MenuCost + eba.NumberofGuests * 10 + (tm.Hours * 10)) + ee.Transportfee;
            eba.ExtrasFee = ee.Transportfee;
            db.SaveChanges();

            EventBooking eb = db.EventBookings.Find(evid);

            string Message = eb.Id.ToString();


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
                bitMap.Save(Server.MapPath("~/images/Verify/" + User.Identity.Name + eb.Id + "ebqrcode.png"), System.Drawing.Imaging.ImageFormat.Png);
            }


            string invon = eb.Id.ToString();
            System.IO.FileStream fs = new FileStream(Server.MapPath("~/Images/") + invon + "eb.pdf", FileMode.Create);

            Document pdfDoc = new Document(PageSize.A4, 25, 25, 25, 15);
            PdfWriter pdfWriter = PdfWriter.GetInstance(pdfDoc, fs);

            pdfDoc.Open();

            try
            {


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
                Image image = Image.GetInstance(Server.MapPath("~/images/Verify/" + User.Identity.Name + eb.Id.ToString() + "ebqrcode.png"));
                image.ScaleAbsolute(100, 100);
                cell.AddElement(image);
                table.AddCell(cell);

                chunk = new Chunk("BOOKING NUM: " + eb.Id.ToString() + "\nDATE: \n" + eb.Date + "\nEvent Date: " + eb.Eventdatetime + $"\nVAT  :R { eb.EventCost * 0.015}\nTOTAL: R " + ( eb.EventCost + (double.Parse(eb.EventCost.ToString() )* 0.015) ).ToString(), FontFactory.GetFont("Daytona Condensed Light", 8, iTextSharp.text.Font.NORMAL, BaseColor.BLACK));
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
                chunk = new Chunk("ORDER MENU ITEMS", FontFactory.GetFont("Daytona Condensed Light", 14, iTextSharp.text.Font.BOLD, BaseColor.BLACK));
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
                

                var cart = db.EventMenus.Where(x => x.EventId == eb.Id);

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
                    line = new Paragraph(new Chunk(item.Qty.ToString(), FontFactory.GetFont("Arial", 8, iTextSharp.text.Font.NORMAL, BaseColor.BLACK)));
                    table.AddCell(line);

                    line = new Paragraph(new Chunk("R:" + (item.Qty * item.Price).ToString(), FontFactory.GetFont("Arial", 8, iTextSharp.text.Font.NORMAL, BaseColor.BLACK)));
                    table.AddCell(line);

                }


                pdfDoc.Add(table);

                Paragraph para = new Paragraph();
                para.Add("THANK YOU");
                pdfDoc.Add(para);

                //Horizontal Line
                line = new Paragraph(new Chunk(new iTextSharp.text.pdf.draw.LineSeparator(0.0F, 100.0F, BaseColor.BLACK, Element.ALIGN_LEFT, 1)));
                pdfDoc.Add(line);

                pdfWriter.CloseStream = true;
                pdfDoc.Close();
                pdfDoc.CloseDocument();
                fs.Close();


                pdfWriter.CloseStream = true;
                pdfDoc.Close();
                pdfDoc.CloseDocument();
                fs.Close();
                fs.Close();


                string sender = "zuzokuhlembhele1@gmail.com";
                string password = "vyaomayninzrmxej";


                string recipient = (User.Identity.Name == "Test@gmail.com" ? "zuzokuhlembhele1@gmail.com" : User.Identity.Name);
                SmtpClient client = new SmtpClient("smtp.gmail.com");

                client.Port = 587;
                client.DeliveryMethod = SmtpDeliveryMethod.Network;
                client.UseDefaultCredentials = false;
                System.Net.NetworkCredential credentials = new System.Net.NetworkCredential(sender, password);
                client.EnableSsl = true;
                client.Credentials = credentials;
                Attachment data = new Attachment(Server.MapPath("~/Images/" + invon + "eb.pdf"));

                var mail = new MailMessage(sender.Trim(), recipient.Trim());

                mail.Subject = "Your Event Ticket – Booking Summary";

                mail.Body = $@"
<!DOCTYPE html>
<html>
<head>
  <style>
    body {{
      font-family: Arial, sans-serif;
      background-color: #ffffff;
      color: #000000;
      margin: 0;
      padding: 0;
    }}
    .container {{
      max-width: 600px;
      margin: 0 auto;
      padding: 20px;
      background-color: #f5f5f5;
      border: 1px solid #ddd;
    }}
    .header {{
      background-color: #000000;
      color: #ffffff;
      padding: 20px;
      text-align: center;
      font-size: 22px;
      font-weight: bold;
    }}
    .content {{
      padding: 20px;
      color: #333333;
    }}
    .footer {{
      text-align: center;
      font-size: 12px;
      color: #777777;
      padding: 15px;
    }}
  </style>
</head>
<body>
  <div class='container'>
    <div class='header'>Your Event Ticket</div>
    <div class='content'>
      <p>Good day {eb.Email},</p>
      <p>Thank you for booking with us. Please find your event ticket summary attached to this email.</p>
      <p>We look forward to seeing you at the event!</p>
      <p>If you have any questions, feel free to contact us.</p>
      <p>Best regards,<br/>Event Team</p>
    </div>
    <div class='footer'>
      &copy; {DateTime.Now.Year} The Feast House. All rights reserved.
    </div>
  </div>
</body>
</html>";

                mail.Attachments.Add(data);
                mail.IsBodyHtml = true;
                mail.Priority = MailPriority.High;


                client.Send(mail);


            }
            catch (Exception e)
            {
                pdfWriter.CloseStream = true;
                pdfDoc.Close();
                pdfDoc.CloseDocument();
                fs.Close();
                fs.Close();
                throw e;
            }


            return View(eb);
        }



        public ActionResult EventExtra(int evid)
        {
            EventExtra ee = db.EventExtras.FirstOrDefault(x => x.EventId == evid);
            return View(ee);
        }


        public ActionResult EventBookingPayment(int evid)
        {
            EventBooking eb = db.EventBookings.Find(evid);
            return View(eb);
        }

        public ActionResult EventBookingPayed(int evid)
        {
            EventBooking eb = db.EventBookings.Find(evid);
            eb.isPaymentReceived = true;
            eb.Trackingstatus = "Payment Received";
            eb.Statusnum = 3;
            db.SaveChanges();
            return View();
        }




        public ActionResult Paynow(int evid)
        {
            EventBooking eb = db.EventBookings.Find(evid);
            string returnurl = $"{Request.Url.Scheme}://{Request.Url.Authority}/Resturant/EventBookingPayed?evid={evid}";
            string cancelurl = $"{Request.Url.Scheme}://{Request.Url.Authority}/Resturant/EventBookingPayment?evid={evid}";

            return Redirect($"https://www.payfast.co.za/eng/process?cmd=_paynow&receiver=16128159&return_url={returnurl}&cancel_url={cancelurl}&amount=" + 5 + "&item_description=Event Booking Fee ,Booking Id:" + eb.Id + "&item_name=Booking Fee" + "_" + "Booking-No:" + eb.Id + "&email_address=" + (User.Identity.Name == "Test@gmail.com" ? "zuzokuhlembhele1@gmail.com" : User.Identity.Name ) );
        }

        public ActionResult PayRealAmountnow(int evid)
        {
            EventBooking eb = db.EventBookings.Find(evid);

            string returnurl = $"{Request.Url.Scheme}://{Request.Url.Authority}/Resturant/EventBookingPayed?evid={evid}";
            string cancelurl = $"{Request.Url.Scheme}://{Request.Url.Authority}/Resturant/EventBookingPayment?evid={evid}";

            return Redirect($"https://www.payfast.co.za/eng/process?cmd=_paynow&receiver=16128159&return_url={returnurl}&cancel_url={cancelurl}&amount=" + (eb.EventCost + (double.Parse(eb.EventCost.ToString()) * 0.015)).ToString() + "&item_description=Event Booking Fee ,Booking Id:" + eb.Id + "&item_name=Booking Fee" + "_" + "Booking-No:" + eb.Id + "&email_address=" + (User.Identity.Name == "Test@gmail.com" ? "zuzokuhlembhele1@gmail.com" : User.Identity.Name));
        }


        public ActionResult Cancelbooking(int evid)
        {
            EventBooking eb = db.EventBookings.Find(evid);

            var t = eb.Eventdatetime - DateTime.UtcNow.AddHours(2);

            eb.IsEligibleforRefung = true;
            if (t.TotalDays < 7)
            {
                eb.AmounttobeRefunded =  eb.ExtrasFee + eb.BookingFee;
            }
            else
            {
                eb.AmounttobeRefunded = int.Parse((eb.EventCost - (eb.EventCost * t.TotalDays * 0.02)).ToString());
            }

            return View(eb);
        }

        [HttpPost]
        public ActionResult Cancelbooking(EventBooking model)
        {
            EventBooking eb = db.EventBookings.Find(model.Id);
            eb.CancelationReason = model.CancelationReason;

            var t = eb.Eventdatetime - DateTime.UtcNow.AddHours(2);

            eb.IsEligibleforRefung = true;
            if (t.TotalDays < 7)
            {
                eb.AmounttobeRefunded = eb.ExtrasFee + eb.BookingFee;
            }
            else
            {
                eb.AmounttobeRefunded = int.Parse((eb.EventCost - (eb.EventCost * t.TotalDays * 0.02)).ToString());
            }

            db.SaveChanges();

            return Redirect("/Resturant/AddRefundInfo?evid="+model.Id);
        }


        public ActionResult AddRefundInfo(int evid)
        {
            EventBooking eb = db.EventBookings.Find(evid);

            BookingRefund br = new BookingRefund();
            br.EventId = evid;
            br.RefundAmound = eb.AmounttobeRefunded;
            br.CancelationReason = eb.CancelationReason;
            return View(br);
        }

        [HttpPost]
        public ActionResult AddRefundInfo(BookingRefund model)
        {
            EventBooking eb = db.EventBookings.Find(model.EventId);
            eb.Trackingstatus = "Refund Requested";
            eb.Statusnum = -1;
            BookingRefund br = new BookingRefund();
            br.EventId = model.EventId;
            br.RefundAmound = eb.AmounttobeRefunded;
            br.CancelationReason = eb.CancelationReason;
            br.RefundBank = model.RefundBank;
            br.RefundAccountNumber = model.RefundAccountNumber;
            br.RefundBranchcode = model.RefundBranchcode;
            db.BookingRefunds.Add(br);
            db.SaveChanges();

            string sender = "zuzokuhlembhele1@gmail.com";
            string password = "vyaomayninzrmxej";


            string recipient = (User.Identity.Name == "Test@gmail.com" ? "zuzokuhlembhele1@gmail.com" : User.Identity.Name);
            SmtpClient client = new SmtpClient("smtp.gmail.com");

            client.Port = 587;
            client.DeliveryMethod = SmtpDeliveryMethod.Network;
            client.UseDefaultCredentials = false;
            System.Net.NetworkCredential credentials = new System.Net.NetworkCredential(sender, password);
            client.EnableSsl = true;
            client.Credentials = credentials;
            //Attachment data = new Attachment(Server.MapPath("~/Images/" + invon + "eb.pdf"));

            var mail = new MailMessage(sender.Trim(), recipient.Trim());


            mail.Subject = "Refund Request Received";

            mail.Body = $@"
<!DOCTYPE html>
<html>
<head>
  <style>
    body {{
      font-family: Arial, sans-serif;
      background-color: #ffffff;
      color: #000000;
      margin: 0;
      padding: 0;
    }}
    .container {{
      max-width: 600px;
      margin: 0 auto;
      padding: 20px;
      background-color: #f5f5f5;
      border: 1px solid #ddd;
    }}
    .header {{
      background-color: #000000;
      color: #ffffff;
      padding: 20px;
      text-align: center;
      font-size: 22px;
      font-weight: bold;
    }}
    .content {{
      padding: 20px;
      color: #333333;
    }}
    .footer {{
      text-align: center;
      font-size: 12px;
      color: #777777;
      padding: 15px;
    }}
  </style>
</head>
<body>
  <div class='container'>
    <div class='header'>Refund Request Received</div>
    <div class='content'>
      <p>Good day {eb.Email},</p>
      <p>We have received your refund request and our team is currently reviewing it.</p>
      <p>Your request will be processed within the next <strong>24 hours</strong>.</p>
      <p>Thank you for your patience and for contacting us.</p>
      <p>If you have any questions or need further assistance, feel free to reach out.</p>
      <p>Best regards,<br/>Support Team</p>
    </div>
    <div class='footer'>
      &copy; {DateTime.Now.Year} The Feast House. All rights reserved.
    </div>
  </div>
</body>
</html>";

            mail.IsBodyHtml = true;
            mail.Priority = MailPriority.High;
            client.Send(mail);

            return RedirectToAction("RefundRequested");
        }

        public ActionResult RefundRequested()
        {
            return View();
        }




    }
}