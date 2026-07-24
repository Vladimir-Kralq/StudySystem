namespace StudySystem.Entity
{
    public class Student
    {
        public int Id { get; set; }

        public string Name { get; set; }

        public ICollection<Course>Courses{ get; set; } = new List<Course>();

    }
}
