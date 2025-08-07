using ApplicationCore.Entities;
using ApplicationCore.Interfaces;
using BidApi.Models.Store.StoreDTO;
using BidApi.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace BidApi.Controllers
{
    public class HomeController : Controller
    {
        private readonly StoreService _storeService;
        private readonly ProductService _storeProductService;
   


        public HomeController( StoreService storeService, ProductService storeProductService)
        {
            _storeService = storeService;
            _storeProductService = storeProductService;

        }

        public async Task<ActionResult> Index()
        {

            


            return View();
        }

    }
}
