using System;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using UniversityWinForms.Models;

namespace UniversityWinForms.Services
{
    public static class AuthService
    {
        public static UserBase? Login(string username, string password)
        {
            try
            {
                DataService.EnsureDataFiles();
                var users = DataService.LoadUsers();
                var passwordHash = HashPassword(password);
                
                return users.FirstOrDefault(u => 
                    u.Username.Equals(username, StringComparison.OrdinalIgnoreCase) && 
                    u.PasswordHash == passwordHash);
            }
            catch (Exception ex)
            {
                throw new Exception("שגיאה בהתחברות: " + ex.Message);
            }
        }

        public static UserBase Register(string username, string email, string password, Role role)
        {
            return Register(username, email, password, role, null);
        }

        public static UserBase Register(string username, string email, string password, Role role, string? customId)
        {
            try
            {
                DataService.EnsureDataFiles();
                var users = DataService.LoadUsers();
                
                // Check if username already exists
                if (users.Any(u => u.Username.Equals(username, StringComparison.OrdinalIgnoreCase)))
                {
                    throw new Exception("שם משתמש כבר קיים במערכת.");
                }
                
                // Check if email already exists
                if (users.Any(u => u.Email.Equals(email, StringComparison.OrdinalIgnoreCase)))
                {
                    throw new Exception("כתובת אימייל כבר קיימת במערכת.");
                }

                // Check if custom ID already exists (if provided)
                if (!string.IsNullOrWhiteSpace(customId) && users.Any(u => u.Id.Equals(customId, StringComparison.OrdinalIgnoreCase)))
                {
                    throw new Exception("ת.ז כבר קיימת במערכת.");
                }

                UserBase newUser = role switch
                {
                    Role.Student => new Student 
                    { 
                        Username = username, 
                        Email = email, 
                        PhoneNumber = "",
                        Age = 18, // Default age
                        Specialization = "",
                        ProgramId = "",
                        TotalCredits = 0,
                        CoursesTeaching = new List<string>()
                    },
                    Role.TA => new TA 
                    { 
                        Username = username, 
                        Email = email,
                        CoursesAssisting = new List<string>(),
                        AssignedStudentIds = new List<string>(),
                        Specialization = ""
                    },
                    Role.HeadOfDepartment => new HeadOfDepartment 
                    { 
                        Username = username, 
                        Email = email,
                        ProgramIds = new List<string>(),
                        TAIds = new List<string>(),
                        StudentIds = new List<string>()
                    },
                    _ => throw new Exception("תפקיד לא תקין.")
                };

                // Use custom ID if provided, otherwise generate GUID
                newUser.Id = !string.IsNullOrWhiteSpace(customId) ? customId : Guid.NewGuid().ToString();
                newUser.PasswordHash = HashPassword(password);
                newUser.LastLogin = DateTime.Now;

                users.Add(newUser);
                DataService.SaveUsers(users);
                
                return newUser;
            }
            catch (Exception ex)
            {
                throw new Exception("שגיאה ברישום: " + ex.Message);
            }
        }

        private static string HashPassword(string password)
        {
            using var sha256 = SHA256.Create();
            var hashedBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
            return Convert.ToBase64String(hashedBytes);
        }
    }
}
