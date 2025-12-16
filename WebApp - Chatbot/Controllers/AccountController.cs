using System.Web.Mvc;
using RestSharp;
using Newtonsoft.Json;

namespace WebApp_Chatbot.Controllers
{
    public class AccountController : Controller
    {
        private string registerUrl = "https://zzmlno9c3c.execute-api.eu-west-2.amazonaws.com/registerfunction";
        private string loginUrl = "https://0m0opv3bvh.execute-api.eu-west-2.amazonaws.com/login";

        public ActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Register(string email, string password)
        {
            var client = new RestClient(registerUrl);
            var request = new RestRequest();
            request.Method = Method.Post;
            request.AddHeader("Content-Type", "application/json");
            request.AddStringBody(JsonConvert.SerializeObject(new { email, password }), DataFormat.Json);

            var response = client.Execute(request);

            if (response.IsSuccessful)
            {
                TempData["Success"] = "Registration successful!";
                return RedirectToAction("Login");
            }
            else
            {
                ViewBag.Error = "Registration failed. Please try again.";
                return View();
            }
        }

        public ActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Login(string email, string password)
        {
            var client = new RestClient(loginUrl); // ✅ Corrected to use the login URL
            var request = new RestRequest();
            request.Method = Method.Post;
            request.AddHeader("Content-Type", "application/json");
            request.AddStringBody(JsonConvert.SerializeObject(new { email, password }), DataFormat.Json);

            var response = client.Execute(request);

            if (response.IsSuccessful)
            {
                var user = JsonConvert.DeserializeObject<dynamic>(response.Content);
                Session["user_id"] = user.user_id.ToString();
                return RedirectToAction("Chat", "Dashboard");  // ✅ Ensure this exists
            }
            else
            {
                ViewBag.Error = "Invalid login.";
                return View();
            }
        }

    }
}
