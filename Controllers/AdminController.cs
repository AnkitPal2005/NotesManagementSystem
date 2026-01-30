using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using NotesManagementSystem.Repositories;
using System.Security.Claims;

namespace NotesManagementSystem.Controllers
{
    public class AdminController : Controller
    {
        private readonly INotesRepository _notesRepo;
       
        public AdminController(INotesRepository notesRepo)
        {
            _notesRepo = notesRepo;
            
        }
        //Admin Dashboard
        [Authorize(Roles = "Admin")]
        public IActionResult Index()
        {
            return View();
        }
        //Load All User Notes
        public IActionResult GetAllUsersNotes()
        {
            string? userId = null;

            // If NOT admin → treat as user
             if(!User.IsInRole("Admin"))
            {
                userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            }

            var data = _notesRepo.GetAllNotes(userId);

            return PartialView("GetAllUsersNotes", data);
        }



        public IActionResult GetUserList()
        {
            var adminId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            var data = _notesRepo.GetAllNotes().Where(x => x.UserId != "user1@test.com")
        .GroupBy(x => x.UserId)
        .Select(x => x.First())
        .ToList(); 

            return PartialView("GetUserList", data);
        }


        public IActionResult GetUsersCount()
        {
            var count = _notesRepo.GetAllNotes().Select(x => x.UserId).Distinct().Count();
            return Json(count-1);
        }



    }
}
