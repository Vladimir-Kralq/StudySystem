namespace StudySystem.Entity
{
    public class Course
    {
         public int Id { get; set; }
        public string Tittle { get; set; }

        public ICollection<Student> Students { get; set; } = new List<Student>();


    }
}
