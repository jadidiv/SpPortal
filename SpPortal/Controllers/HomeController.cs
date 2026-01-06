using Newtonsoft.Json;
using SpPortal.Models;
using SpPortal.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace SpPortal.Controllers
{
    public class HomeController : Controller
    {
        //Sharepoint Service
        private readonly SpNewsService _spNewsService = new SpNewsService();
        public async Task<ActionResult> Index()
        {
            var json = await _spNewsService.GetNewsAsync();
            var data = JsonConvert.DeserializeObject<SpResponse<News>>(json);
            var news = data.d.results;

            return View(news);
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
    }
}