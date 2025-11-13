using ElectricVManagement.MVCWebApp.BaoTDQ.Models;
using ElectricVManagement.Repositories.BaoTDQ.DatabaseContext;
using ElectricVManagement.Repositories.BaoTDQ.Models;
using ElectricVManagement.Repositories.BaoTDQ.Models.ModelsExtensions;
using ElectricVManagement.Services.BaoTDQ.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Drawing.Printing;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace ElectricVManagement.MVCWebApp.BaoTDQ.Controllers
{
    public class CustomersBaoTdqsController : Controller
    {
        private HttpClient _client;
        public CustomersBaoTdqsController(IHttpClientFactory httpClientFactory, IHttpContextAccessor httpContextAccessor)
        {
            _client = httpClientFactory.CreateClient("EVApi");

            var tokenString = httpContextAccessor.HttpContext.Request.Cookies["TokenString"];
            if (!string.IsNullOrEmpty(tokenString))
            {
                _client.DefaultRequestHeaders.Authorization =
                    new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", tokenString);
            }
        }

        // GET: CustomersBaoTdqs
        public async Task<IActionResult> Index(string? fullName, int? salesConsultant, int page = 1, int pageSize = 3, bool? isVip = null)

        {
            try
            {
                TempData.Clear();

                //using (var response = await _client.GetAsync("/api/customer"))
                var query = new Dictionary<string, string>();


                if (!string.IsNullOrEmpty(fullName))
                    query["fullname"] = fullName;

                //query["isVip"] = isVip.HasValue ? isVip.Value.ToString() : null;

                if (isVip.HasValue)
                {
                    query["isVip"] = isVip.Value.ToString().ToLower();
                }

                if (salesConsultant.HasValue)
                    query["salesConsultant"] = salesConsultant.Value.ToString();


                query["pageSize"] = pageSize.ToString();
                query["currentPage"] = page.ToString();

                var url = QueryHelpers.AddQueryString("/api/customer/search-paging", query);

                using (var response = await _client.GetAsync(url))
                {
                    if (response.IsSuccessStatusCode)
                    {
                        var content = await response.Content.ReadAsStringAsync();

                        var result = JsonConvert.DeserializeObject<ApiResponse<PaginationResult<CustomersBaoTdq>>>(content);

                        ViewBag.TotalPages = result.Data.TotalPages;
                        ViewBag.CurrentPage = result.Data.CurrentPage;

                        await LoadConsultantsAsync();

                        ViewBag.Fullname = fullName;
                        ViewBag.IsVip = isVip;
                        ViewBag.SaleConsultant = salesConsultant;

                        var customers = result.Data.Items.Select(c => new CustomerVm
                        {
                            CustomerBaoTdqid = c.CustomerBaoTdqid,
                            FullName = c.FullName,
                            PhoneNumber = c.PhoneNumber,
                            Email = c.Email,
                            Address = c.Address,
                            //DateOfBirth = c.DateOfBirth,
                            //DateOfBirthDisplay = c.DateOfBirth.HasValue ? ConvertIntToDate(c.DateOfBirth.Value) : null,
                            IsVip = c.IsVip,
                            TotalSpent = c.TotalSpent,
                            SalesConsultantId = c.SalesConsultantId,
                            SalesConsultantName = c.SalesConsultant.FullName
                        }).ToList();

                        if (result != null)
                        {
                            return View(customers);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
            return View();
        }

        // GET: CustomersBaoTdqs/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return RedirectToAction(nameof(Index));
            }

            try
            {
                using (var res = await _client.GetAsync($"/api/customer/{id}"))
                {
                    if (res.IsSuccessStatusCode)
                    {
                        var content = await res.Content.ReadAsStringAsync();

                        var result = JsonConvert.DeserializeObject<ApiResponse<CustomersBaoTdq>>(content);

                        if (result != null)
                            return View(result.Data);
                    }
                    else if (res.StatusCode == System.Net.HttpStatusCode.Forbidden)
                    {
                        TempData["ErrorMessage"] = "You are not authorized to delete this customer.";
                        return RedirectToAction("Forbidden", "Account");
                    }
                }

            }
            catch (Exception ex)
            {
                return View(ex.Message);
            }

            return NotFound();
        }

        // GET: CustomersBaoTdqs/Create
        public async Task<IActionResult> Create()
        {
            try
            {
                using (var res = await _client.GetAsync("/api/consultant"))
                {
                    if (res.IsSuccessStatusCode)
                    {
                        var content = await res.Content.ReadAsStringAsync();

                        var result = JsonConvert.DeserializeObject<ApiResponse<List<SalesConsultantBaoTdq>>>(content);
                        ViewData["Sales"] = new SelectList(result.Data, "SalesConsultantId", "FullName");
                    }
                }
            }
            catch (Exception ex)
            {
                return View(ex.Message);
            }

            return View();
        }

        // POST: CustomersBaoTdqs/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind(
            "FullName,",
            "PhoneNumber,",
            "Email,",
            "Address,",
            "DateOfBirth,",
            "IsVip,",
            "SalesConsultantId"
            //)] CustomersBaoTdq customersBaoTdq)
            )] CustomerCreateVm customersBaoTdq)
        {
            if (!ModelState.IsValid)
            {
                await LoadConsultantsAsync();
                return View(customersBaoTdq);
            }

            try
            {
                var dateInt = int.Parse(customersBaoTdq.DateOfBirth.ToString("yyyyMMdd"));

                var payload = new
                {
                    customersBaoTdq.FullName,
                    customersBaoTdq.PhoneNumber,
                    customersBaoTdq.Email,
                    customersBaoTdq.Address,
                    DateOfBirth = dateInt,
                    customersBaoTdq.IsVip,
                    customersBaoTdq.SalesConsultantId
                };
                //var json = JsonConvert.SerializeObject(customersBaoTdq);
                var json = JsonConvert.SerializeObject(payload);

                var content = new StringContent(json, Encoding.UTF8, "application/json");

                using (var res = await _client.PostAsync("/api/customer", content))
                {
                    if (res.IsSuccessStatusCode)
                    {
                        var resContent = await res.Content.ReadAsStringAsync();

                        var result = JsonConvert.DeserializeObject<ApiResponse<int>>(resContent);

                        if (result != null && result.Success)
                        {
                            TempData["SuccessMessage"] = result.Message;

                            return RedirectToAction(nameof(Index));
                        }

                        return RedirectToAction(nameof(Index));
                    }
                    else if (res.StatusCode == System.Net.HttpStatusCode.Forbidden)
                    {
                        TempData["ErrorMessage"] = "You are not authorized to delete this customer.";
                        return RedirectToAction("Forbidden", "Account");
                    }
                    else
                    {
                        ModelState.AddModelError("", "Error creating customer.");
                    }
                }
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", ex.Message);
            }

            return View(customersBaoTdq);
        }

        // GET: CustomersBaoTdqs/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return RedirectToAction(nameof(Index));
            }

            try
            {
                CustomersBaoTdq customer = null;


                List<SalesConsultantBaoTdq> consultants = new();

                // Get customer
                using (var res = await _client.GetAsync($"/api/customer/{id}"))
                {
                    if (res.IsSuccessStatusCode)
                    {
                        var content = await res.Content.ReadAsStringAsync();
                        var result = JsonConvert.DeserializeObject<ApiResponse<CustomersBaoTdq>>(content);
                        customer = result?.Data;
                    }
                    else if (res.StatusCode == System.Net.HttpStatusCode.Forbidden)
                    {
                        return RedirectToAction("Forbidden", "Account");
                    }
                }

                // Get consultants
                using (var res = await _client.GetAsync("/api/consultant"))
                {
                    if (res.IsSuccessStatusCode)
                    {
                        var content = await res.Content.ReadAsStringAsync();
                        var result = JsonConvert.DeserializeObject<ApiResponse<List<SalesConsultantBaoTdq>>>(content);
                        consultants = result?.Data ?? new();
                        ViewData["Sales"] = new SelectList(consultants, "SalesConsultantId", "FullName", customer.SalesConsultantId);
                    }
                }

                CustomerUpdateVm vm = new CustomerUpdateVm();

                if (customer != null)
                {
                    vm.Address = customer.Address;
                    vm.PhoneNumber = customer.PhoneNumber;
                    vm.CustomerBaoTdqid = customer.CustomerBaoTdqid;
                    vm.IsVip = customer.IsVip;
                    vm.SalesConsultantId = customer.SalesConsultantId;
                    vm.CreatedAt = customer.CreatedAt;
                    vm.UpdatedAt = customer.UpdatedAt;
                    vm.Email = customer.Email;
                    vm.FullName = customer.FullName;
                    vm.TotalSpent = customer.TotalSpent;

                    if (customer.DateOfBirth.HasValue)
                    {
                        vm.DateOfBirth = ConvertIntToDate(customer.DateOfBirth.Value);
                    }
                }


                return View(vm);
            }
            catch (Exception ex)
            {
                return View(ex.Message);
            }

            return RedirectToAction(nameof(Index));
        }
        private DateTime ConvertIntToDate(int yyyymmdd)
        {
            var year = yyyymmdd / 10000;
            var month = (yyyymmdd / 100) % 100;
            var day = yyyymmdd % 100;
            return new DateTime(year, month, day);
        }

        // POST: CustomersBaoTdqs/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id,
            [Bind(
                "CustomerBaoTdqid,",
                "FullName,",
                "PhoneNumber,",
                "Email,",
                "Address,",
                "DateOfBirth,",
                "IsVip,",
                "TotalSpent,",
                "CreatedAt",
                "UpdatedAt",
                "SalesConsultantId"
            //)] CustomersBaoTdq customersBaoTdq)
            )] CustomerUpdateVm customersBaoTdq)
        {
            if (id == 0)
            {
                return RedirectToAction(nameof(Index));
            }

            if (!ModelState.IsValid)
            {
                await LoadConsultantsAsync();
                return View(customersBaoTdq);
            }

            try
            {
                var dateInt = int.Parse(customersBaoTdq.DateOfBirth.ToString("yyyyMMdd"));

                var payload = new
                {
                    customersBaoTdq.CustomerBaoTdqid,
                    customersBaoTdq.CreatedAt,
                    customersBaoTdq.UpdatedAt,
                    customersBaoTdq.FullName,
                    customersBaoTdq.PhoneNumber,
                    customersBaoTdq.Email,
                    customersBaoTdq.Address,
                    DateOfBirth = dateInt,
                    customersBaoTdq.IsVip,
                    customersBaoTdq.SalesConsultantId,
                    customersBaoTdq.TotalSpent
                };
                //var json = JsonConvert.SerializeObject(customersBaoTdq);
                var json = JsonConvert.SerializeObject(payload);

                //var json = JsonConvert.SerializeObject(customersBaoTdq);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                using (var res = await _client.PutAsync("/api/customer", content))
                {
                    if (res.IsSuccessStatusCode)
                    {
                        var resContent = await res.Content.ReadAsStringAsync();

                        var result = JsonConvert.DeserializeObject<ApiResponse<int>>(resContent);

                        if (result != null && result.Success)
                        {
                            TempData["SuccessMessage"] = result.Message;

                            return RedirectToAction(nameof(Index));
                        }
                        else
                        {
                            ModelState.AddModelError(string.Empty, result?.Message ?? "Something went wrong.");
                            return View(customersBaoTdq);
                        }
                    }
                    else if (res.StatusCode == System.Net.HttpStatusCode.Forbidden)
                    {
                        TempData["ErrorMessage"] = "You are not authorized to delete this customer.";
                        return RedirectToAction("Forbidden", "Account");
                    }
                }
            }
            catch (Exception ex)
            {
                return View(ex.Message);
            }

            return RedirectToAction(nameof(Index));
        }

        // GET: CustomersBaoTdqs/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return RedirectToAction(nameof(Index));
            }

            try
            {
                using (var res = await _client.GetAsync($"/api/customer/{id}"))
                {
                    if (res.IsSuccessStatusCode)
                    {
                        var content = await res.Content.ReadAsStringAsync();

                        var result = JsonConvert.DeserializeObject<ApiResponse<CustomersBaoTdq>>(content);

                        if (result != null)
                            return View(result.Data);
                    }
                    else if (res.StatusCode == System.Net.HttpStatusCode.Forbidden)
                    {
                        return RedirectToAction("Forbidden", "Account");
                    }
                }
            }
            catch (Exception ex)
            {
                return View(ex.Message);
            }

            return RedirectToAction(nameof(Index));
        }

        // POST: CustomersBaoTdqs/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id, [Bind(
                "CustomerBaoTdqid," +
                "FullName," +
                "PhoneNumber," +
                "Email," +
                "Address," +
                "DateOfBirth," +
                "IsVip," +
                "TotalSpent," +
                "SalesConsultantId"
            )] CustomersBaoTdq customersBaoTdq)
        {
            try
            {
                var request = new HttpRequestMessage
                {
                    Method = HttpMethod.Delete,
                    RequestUri = new Uri($"/api/customer/{id}", UriKind.Relative),

                };


                using (var res = await _client.SendAsync(request))
                {
                    if (res.IsSuccessStatusCode)
                    {
                        var resContent = await res.Content.ReadAsStringAsync();

                        var result = JsonConvert.DeserializeObject<ApiResponse<bool>>(resContent);

                        if (result != null && result.Success)
                        {
                            TempData["SuccessMessage"] = result.Message;

                            return RedirectToAction(nameof(Index));
                        }
                        else
                        {
                            ModelState.AddModelError(string.Empty, result?.Message ?? "Something went wrong.");
                            return View(customersBaoTdq);
                        }
                    }
                    else if (res.StatusCode == System.Net.HttpStatusCode.Forbidden)
                    {
                        TempData["ErrorMessage"] = "You are not authorized to delete this customer.";
                        return RedirectToAction("Forbidden", "Account");
                    }
                }
            }
            catch (Exception ex)
            {
                return View(ex.Message);
            }

            return RedirectToAction(nameof(Index));
        }

        //private async bool CustomersBaoTdqExists(int id)
        //{
        //    using (var res = await _client.GetAsync($"/api/customer/{id}"))
        //    {
        //        if (res.IsSuccessStatusCode)
        //        {
        //            var content = await res.Content.ReadAsStringAsync();

        //            var result = JsonConvert.DeserializeObject<ApiResponse<CustomersBaoTdq>>(content);

        //            if (result != null)
        //                return true;
        //        }
        //    }
        //    return false;
        //}

        private async Task LoadConsultantsAsync()
        {
            using var res = await _client.GetAsync("/api/consultant");
            if (res.IsSuccessStatusCode)
            {
                var content = await res.Content.ReadAsStringAsync();
                var result = JsonConvert.DeserializeObject<ApiResponse<List<SalesConsultantBaoTdq>>>(content);
                ViewData["Sales"] = new SelectList(result.Data, "SalesConsultantId", "FullName");
                //ViewBag.SaleConsultants = result.Data.Select(c => c.FullName);
                ViewBag.SaleConsultants = result.Data;
            }
        }

    }
}
