using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace UniversityWinForms.Models
{
    public abstract class UserBase
    {
        public string Id { get; set; } = "";
        public string Username { get; set; } = "";
        public string Email { get; set; } = "";
        public string PhoneNumber { get; set; } = "";
        public int Age { get; set; } = 18;
        public Role Role { get; set; }
        public string? PicturePath { get; set; }
        public DateTime LastLogin { get; set; }
        public string PasswordHash { get; set; } = "";
    }

    public class Student : UserBase
    {
        public string ProgramId { get; set; } = "";
        public string Specialization { get; set; } = "";
        public int TotalCredits { get; set; }
        public List<string> CoursesTeaching { get; set; } = new(); // Courses assigned to teach by Head of Department
        public Student() { Role = Role.Student; }
    }

    public class TA : UserBase
    {
        public List<string> CoursesAssisting { get; set; } = new();
        public List<string> AssignedStudentIds { get; set; } = new();
        public string Specialization { get; set; } = "";
        public TA() { Role = Role.TA; }
    }


    public class HeadOfDepartment : UserBase
    {
        public List<string> ProgramIds { get; set; } = new();
        public List<string> TAIds { get; set; } = new();
        public List<string> StudentIds { get; set; } = new();
        public HeadOfDepartment() { Role = Role.HeadOfDepartment; }
    }

    public class Course
    {
        public string Code { get; set; } = "";
        public string Name { get; set; } = "";
        public int Credits { get; set; }
    }

    public class ProgramModel
    {
        public string ProgramId { get; set; } = "";
        public string Name { get; set; } = "";
        public List<string> CourseCodes { get; set; } = new();
    }

    public class MessageItem
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string FromUserId { get; set; } = "";
        public string ToUserId { get; set; } = "";
        public DateTime SentAt { get; set; } = DateTime.Now;
        public string Text { get; set; } = "";
        public bool Favorite { get; set; }
        public Importance Importance { get; set; } = Importance.Medium;
    }
}
