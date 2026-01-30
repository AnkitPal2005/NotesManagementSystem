//using Microsoft.AspNetCore.Mvc;
//using Microsoft.AspNetCore.Authorization;
//using Microsoft.AspNetCore.Identity;
//using NotesManagementSystem.Models;
//using NotesManagementSystem.Repositories;
//using System.Security.Claims;
//namespace NotesManagementSystem.Controllers
//{
//    [Authorize]
//    public class NotesController : Controller
//    {
//        private readonly INotesRepository _notesRepo;
//        private readonly UserManager<IdentityUser> _userManager;
//        public NotesController(INotesRepository notesRepo, UserManager<IdentityUser> userManager)
//        {
//            _notesRepo = notesRepo;
//            _userManager = userManager;

//        }
//        //User Dashboard
//        public IActionResult Index()
//        {
//            return View();
//        }
//        public IActionResult AddNote()
//        {
//            return PartialView("AddNote");
//        }
//        //Load User Notes
//        [Authorize]
//        public async Task<IActionResult> GetMyNotes()
//        {
//            var user = await _userManager.GetUserAsync(User);
//            var notes = _notesRepo.GetNotesByUser(user.Id);
//            return PartialView("GetMyNotes", notes);
//        }
//        [Authorize]
//        [HttpPost]
//        public async Task<IActionResult> AddNote(Note model)
//        {
//            //var user = await _userManager.GetUserAsync(User);
//            //note.UserId = user.Id;
//            //var result = _notesRepo.AddNote(note);
//            //return Json(result);
//            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

//            model.UserId = userId;
//            model.CreatedAt = DateTime.Now;

//            var result = _notesRepo.AddNote(model);

//            return Json(result);
//        }
//        //[Authorize(Roles = "Admin")]
//        public IActionResult GetNote(int id)
//        {
//            var loginUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);

//            var note = _notesRepo.GetNoteById(id);

//            if (note == null)
//                return BadRequest();


//            if (User.IsInRole("Admin"))
//                return PartialView(note);


//            if (note.UserId != loginUserId)
//                return Unauthorized();

//            return PartialView(note);
//        }
//        //[Authorize(Roles = "Admin")]
//        [Authorize]
//        [HttpPost]
//        public IActionResult UpdateNote(Note model)
//        {
//            var loginUserId=User.FindFirstValue(ClaimTypes.NameIdentifier);
//            var note=_notesRepo.GetNoteById(model.Id);
//            if (note == null)
//            {
//                return Json(false);
//            }
//            if (User.IsInRole("Admin"))
//            {
//                var result = _notesRepo.UpdateNote(model);
//                return Json(result);
//            }
//            if(note.UserId != loginUserId)
//            {
//                return Unauthorized();
//            }
//            var success = _notesRepo.UpdateNote(model);
//            return Json(success);
//        }
//        //[Authorize(Roles = "Admin")]
//        [HttpPost]
//        public IActionResult DeleteNote(int id)
//        {
//            var loginUserId=User.FindFirstValue(ClaimTypes.NameIdentifier);
//            var note = _notesRepo.GetNoteById(id);
//            if (note == null)
//            {
//                return Json(false);
//            }
//            if (User.IsInRole("Admin"))
//            {
//                var result = _notesRepo.DeleteNote(id);
//                return Json(result);
//            }
//            if (note.UserId != loginUserId)
//            {
//                return Unauthorized();   
//            }
//            var success = _notesRepo.DeleteNote(id);
//            return Json(success);
//        }
//    }
//}
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NotesManagementSystem.Models;
using NotesManagementSystem.Repositories;
using System.Security.Claims;
namespace NotesManagementSystem.Controllers
{
    [Authorize]
    public class NotesController : Controller
    {
        private readonly INotesRepository _notesRepo;

        public NotesController(INotesRepository notesRepo)
        {
            _notesRepo = notesRepo;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult AddNote()
        {
            return PartialView("AddNote");
        }

        // ======================
        // GET MY NOTES
        // ======================

        //[Authorize]
        //public IActionResult GetMyNotes()
        //{
        //    var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        //    var notes = _notesRepo.GetNotesByUser(userId);

        //    return PartialView("GetMyNotes", notes);
        //}

        // ======================
        // ADD NOTE
        // ======================

        [Authorize]
        [HttpPost]
        public IActionResult AddNote(Note model)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
           
            model.UserId = userId;
            model.CreatedAt = DateTime.Now;

            var result = _notesRepo.AddNote(model);

            return Json(result);
        }

        // ======================
        // GET NOTE (EDIT)
        // ======================

        [Authorize]
        [HttpGet]
        public IActionResult GetNote(int id)
        {
            var loginUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var note = _notesRepo.GetNoteById(id);

            if (note == null)
                return BadRequest();

            if (User.IsInRole("Admin"))
                return PartialView(note);

            if (note.UserId != loginUserId)
                return BadRequest("Unauthorized");

            return PartialView(note);
        }

        // ======================
        // UPDATE NOTE
        // ======================

        [Authorize]
        [HttpPost]
        public IActionResult UpdateNote(Note model)
        {
            var loginUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var note = _notesRepo.GetNoteById(model.Id);

            if (note == null)
                return Json(false);

            if (User.IsInRole("Admin"))
                return Json(_notesRepo.UpdateNote(model));

            if (note.UserId != loginUserId)
                return Unauthorized();

            return Json(_notesRepo.UpdateNote(model));
        }

        // ======================
        // DELETE NOTE
        // ======================

        [Authorize]
        [HttpPost]
        public IActionResult DeleteNote(int id)
        {
            var loginUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var note = _notesRepo.GetNoteById(id);
           
            if (note == null)
                return Json(new { success = false, message = "Note not found" });
            var isAdmin = User.IsInRole("Admin");
            if (!isAdmin && note.UserId != loginUserId)
                return Json(new { success = false, message = "Unauthorized" });

            var result = _notesRepo.DeleteNote(id, loginUserId, isAdmin);

            return Json(new { success = result });

        }
    }
}