using Microsoft.AspNetCore.Mvc;
using AdManagementMVC.Models;
using AdManagementMVC.Services;
using Microsoft.EntityFrameworkCore;
using AdManagementMVC.Data;
using AdManagementMVC.DTOs;

namespace AdManagementMVC.Controllers
{
    public class AdController : Controller
    {
        private readonly SubscriberService _subscriberService;
        private readonly ApplicationDbContext _context;

        public AdController(SubscriberService subscriberService, ApplicationDbContext context)
        {
            _subscriberService = subscriberService;
            _context = context;
        }

        public IActionResult Index()
        {
            var ads = _context.Ads.ToList();
            return View(ads);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View(new AdCreationViewModel());
        }

        [HttpPost]
        public async Task<IActionResult> FetchSubscriber(AdCreationViewModel model)
        {
            var subscriber = await _subscriberService.GetSubscriberAsync(model.SubscriptionNumber);
            if (subscriber != null)
            {
                model.SubscriptionNumber = subscriber.SubscriptionNumber;
                model.FirstName = subscriber.FirstName;
                model.LastName = subscriber.LastName;
                model.PhoneNumber = subscriber.PhoneNumber;
                model.Address = subscriber.Address;
                model.PostalCode = subscriber.PostalCode;
                model.City = subscriber.City;
            }
            return View("Create", model);
        }

        [HttpPost]
        public async Task<IActionResult> UpdateSubscriber([FromBody] SubscriberDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var success = await _subscriberService.UpdateSubscriberAsync(dto.SubscriptionNumber, dto);
            return success ? Ok() : StatusCode(500, "Uppdateringen misslyckades.");
        }

        [HttpPost]
        public IActionResult SubmitAd(AdCreationViewModel model)
        {
            if (model.UserType == "company")
            {
                if (string.IsNullOrWhiteSpace(model.OrganizationNumber))
                    ModelState.AddModelError(nameof(model.OrganizationNumber), "Org.nr krävs för företag.");

                if (string.IsNullOrWhiteSpace(model.InvoiceAddress))
                    ModelState.AddModelError(nameof(model.InvoiceAddress), "Fakturaadress krävs för företag.");
            }

            if (model.UserType == "subscriber")
            {
                if (string.IsNullOrWhiteSpace(model.SubscriptionNumber))
                    ModelState.AddModelError(nameof(model.SubscriptionNumber), "Prenumerationsnummer krävs för prenumeranter.");
            }

            if (!ModelState.IsValid)
            {
                return View("Create", model);
            }

            var newAd = new Ad
            {
                Title = model.Title,
                Content = model.Content,
                ItemPrice = model.ItemPrice,
                AdPrice = model.UserType == "company" ? 40 : 0,
                AdvertiserName = model.FirstName,
                PhoneNumber = model.PhoneNumber,
                Address = model.Address,
                PostalCode = model.PostalCode,
                City = model.City,
                IsCompany = model.UserType == "company",
                OrganizationNumber = model.OrganizationNumber,
                InvoiceAddress = model.InvoiceAddress
            };


            _context.Ads.Add(newAd);
            _context.SaveChanges();

            return RedirectToAction("Index");
        }



        public IActionResult Success()
        {
            return View();
        }
    }
}
