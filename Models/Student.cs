namespace StudentRegister.Models
{
    public enum Gender
    {
        Male,
        Female
    }
    public class Student
    {
        public int Id { get; set; }
        public string firstname { get; set; }
        public string lastname { get; set; }
        public string course { get; set; }
        public Gender Gender { get; set; }
        public int age { get; set; }
        public int year { get; set; }
    }
}
