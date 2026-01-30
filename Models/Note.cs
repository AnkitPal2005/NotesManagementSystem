namespace NotesManagementSystem.Models
{
    public class Note
    {
        public string Email { get; set; }
        public int Id { get; set; }
        public string Description { get; set; }
        public string UserId { get; set; }
        public DateTime CreatedAt { get; set; }
       
        }
}
