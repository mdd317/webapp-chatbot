using System;
using System.IO;
using System.Web;
using System.Web.Mvc;
using RestSharp;
using Newtonsoft.Json;

namespace WebApp___Chatbot.Controllers
{
    public class DashboardController : Controller
    {
        public ActionResult Index()
        {
            return RedirectToAction("Chat");
        }

        public ActionResult Chat()
        {
            if (Session["user_id"] == null)
            {
                return RedirectToAction("Login", "Account");
            }

            return View();
        }

        [HttpPost]
        public ActionResult Upload(HttpPostedFileBase file)
        {
            string userId = Session["user_id"]?.ToString();
            if (string.IsNullOrEmpty(userId))
                return RedirectToAction("Login", "Account");

            try
            {
                if (file != null && file.ContentLength > 0)
                {
                    using (var reader = new StreamReader(file.InputStream))
                    {
                        string csvContent = reader.ReadToEnd();

                        string fileNameWithoutExt = Path.GetFileNameWithoutExtension(file.FileName);
                        string tableName = fileNameWithoutExt.Replace(" ", "_").ToLower();

                        var uploadClient = new RestClient($"https://zjutcw3cdj.execute-api.eu-west-2.amazonaws.com/upload_csv?user_id={userId}&table_name={tableName}");
                        var uploadRequest = new RestRequest();
                        uploadRequest.Method = Method.Post;
                        uploadRequest.AddHeader("Content-Type", "text/plain");
                        uploadRequest.AddParameter("text/plain", csvContent, ParameterType.RequestBody);

                        var uploadResponse = uploadClient.Execute(uploadRequest);

                        ViewBag.UploadStatus = uploadResponse.IsSuccessful
                            ? $"✅ File uploaded to table '{tableName}'."
                            : $"❌ Upload failed: {uploadResponse.Content}";
                    }
                }
                else
                {
                    ViewBag.UploadStatus = "❌ No file selected.";
                }
            }
            catch (Exception ex)
            {
                ViewBag.UploadStatus = $"❌ Error during upload: {ex.Message}";
            }

            return View("Chat");
        }

        [HttpPost]
        public ActionResult Ask(string query)
        {
            string userId = Session["user_id"]?.ToString();
            if (string.IsNullOrEmpty(userId))
                return RedirectToAction("Login", "Account");

            try
            {
                var queryClient = new RestClient("https://x94qmi2xm2.execute-api.eu-west-2.amazonaws.com/queryfunction");
                var queryRequest = new RestRequest();
                queryRequest.Method = Method.Post;
                queryRequest.AddHeader("Content-Type", "application/json");
                queryRequest.AddStringBody(JsonConvert.SerializeObject(new
                {
                    query = query,
                    user_id = userId
                }), DataFormat.Json);

                var queryResponse = queryClient.Execute(queryRequest);

                // Set raw result for your existing view
                ViewBag.Result = queryResponse.Content;

                if (queryResponse.IsSuccessful)
                {
                    dynamic parsed = JsonConvert.DeserializeObject(queryResponse.Content);
                    ViewBag.Query = parsed.query;
                    ViewBag.Sql = parsed.sql;
                    ViewBag.Insight = parsed.insight;
                    ViewBag.Results = parsed.results;
                }
                else
                {
                    ViewBag.Result = $"❌ Query failed: {queryResponse.ErrorMessage ?? queryResponse.Content}";
                }
            }
            catch (Exception ex)
            {
                ViewBag.Result = $"❌ Unexpected error: {ex.Message}";
            }

            return View("Chat");
        }
    }
}
