using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Serialization;
using UniversityWinForms.Models;

namespace UniversityWinForms.Services
{
    public static class DataService
    {
        public static string DataDir => Path.Combine(AppContext.BaseDirectory, "Data");
        public static string ImagesDir => Path.Combine(DataDir, "Images");
        public static string UsersPath => Path.Combine(DataDir, "users.json");
        public static string CoursesPath => Path.Combine(DataDir, "courses.json");
        public static string MessagesPath => Path.Combine(DataDir, "messages.json");
        public static string ProgramsPath => Path.Combine(DataDir, "programs.json");

        public static void EnsureDataFiles()
        {
            Directory.CreateDirectory(DataDir);
            Directory.CreateDirectory(ImagesDir);
            if (!File.Exists(UsersPath)) File.WriteAllText(UsersPath, "[]");
            if (!File.Exists(CoursesPath)) File.WriteAllText(CoursesPath, "[]");
            if (!File.Exists(MessagesPath)) File.WriteAllText(MessagesPath, "[]");
            if (!File.Exists(ProgramsPath)) File.WriteAllText(ProgramsPath, "[]");
        }

        public static List<UserBase> LoadUsers()
        {
            try
            {
                if (!File.Exists(UsersPath) || File.ReadAllText(UsersPath).Trim() == "[]")
                {
                    return new List<UserBase>();
                }

                var json = File.ReadAllText(UsersPath);
                var options = new JsonSerializerOptions 
                { 
                    Converters = { new UserJsonConverter(), new JsonStringEnumConverter() }
                };
                
                var users = System.Text.Json.JsonSerializer.Deserialize<List<UserBase>>(json, options) ?? new List<UserBase>();
                return users;
            }
            catch (Exception ex)
            {
                throw new Exception("שגיאה בטעינת משתמשים: " + ex.Message);
            }
        }

        public static void SaveUsers(IEnumerable<UserBase> users)
        {
            try
            {
                var options = new JsonSerializerOptions 
                { 
                    WriteIndented = true,
                    Converters = { new UserJsonConverter(), new JsonStringEnumConverter() }
                };
                var json = System.Text.Json.JsonSerializer.Serialize(users, options);
                File.WriteAllText(UsersPath, json);
            }
            catch (Exception ex)
            {
                throw new Exception("שגיאה בשמירת משתמשים: " + ex.Message);
            }
        }

        public static List<Course> LoadCourses()
        {
            try
            {
                var json = File.ReadAllText(CoursesPath);
                return System.Text.Json.JsonSerializer.Deserialize<List<Course>>(json) ?? new();
            }
            catch (Exception ex)
            {
                throw new Exception("שגיאה בטעינת קורסים: " + ex.Message);
            }
        }

        public static void SaveCourses(IEnumerable<Course> courses)
        {
            try
            {
                var json = System.Text.Json.JsonSerializer.Serialize(courses, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(CoursesPath, json);
            }
            catch (Exception ex)
            {
                throw new Exception("שגיאה בשמירת קורסים: " + ex.Message);
            }
        }

        public static List<MessageItem> LoadMessages()
        {
            try
            {
                var json = File.ReadAllText(MessagesPath);
                return System.Text.Json.JsonSerializer.Deserialize<List<MessageItem>>(json) ?? new();
            }
            catch (Exception ex)
            {
                throw new Exception("שגיאה בטעינת הודעות: " + ex.Message);
            }
        }

        public static void SaveMessages(IEnumerable<MessageItem> messages)
        {
            try
            {
                var json = System.Text.Json.JsonSerializer.Serialize(messages, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(MessagesPath, json);
            }
            catch (Exception ex)
            {
                throw new Exception("שגיאה בשמירת הודעות: " + ex.Message);
            }
        }

        public static List<ProgramModel> LoadPrograms()
        {
            try
            {
                var json = File.ReadAllText(ProgramsPath);
                return System.Text.Json.JsonSerializer.Deserialize<List<ProgramModel>>(json) ?? new();
            }
            catch (Exception ex)
            {
                throw new Exception("שגיאה בטעינת תכניות לימוד: " + ex.Message);
            }
        }

        public static void SavePrograms(IEnumerable<ProgramModel> programs)
        {
            try
            {
                var json = System.Text.Json.JsonSerializer.Serialize(programs, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(ProgramsPath, json);
            }
            catch (Exception ex)
            {
                throw new Exception("שגיאה בשמירת תכניות לימוד: " + ex.Message);
            }
        }

        public static string SaveUserImage(string sourceImagePath, string userId)
        {
            try
            {
                EnsureDataFiles();
                
                var extension = Path.GetExtension(sourceImagePath);
                var fileName = $"{userId}{extension}";
                var destinationPath = Path.Combine(ImagesDir, fileName);
                
                // Copy the image to the images directory
                File.Copy(sourceImagePath, destinationPath, true);
                
                return destinationPath;
            }
            catch (Exception ex)
            {
                throw new Exception("שגיאה בשמירת תמונה: " + ex.Message);
            }
        }
    }
}
