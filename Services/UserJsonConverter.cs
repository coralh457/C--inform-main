using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Serialization;
using UniversityWinForms.Models;

namespace UniversityWinForms.Services
{
    public class UserJsonConverter : JsonConverter<UserBase>
    {
        public override UserBase Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            using var doc = JsonDocument.ParseValue(ref reader);
            var root = doc.RootElement;
            
            var role = Enum.Parse<Role>(root.GetProperty("Role").GetString()!);
            
            return role switch
            {
                Role.Student => new Student
                {
                    Id = root.GetProperty("Id").GetString() ?? "",
                    Username = root.GetProperty("Username").GetString() ?? "",
                    Email = root.GetProperty("Email").GetString() ?? "",
                    Role = role,
                    PicturePath = root.TryGetProperty("PicturePath", out var pic) && pic.ValueKind != JsonValueKind.Null ? pic.GetString() : null,
                    LastLogin = root.GetProperty("LastLogin").GetDateTime(),
                    PasswordHash = root.GetProperty("PasswordHash").GetString() ?? "",
                    PhoneNumber = root.TryGetProperty("PhoneNumber", out var phone) ? phone.GetString() ?? "" : "",
                    Age = root.TryGetProperty("Age", out var age) ? age.GetInt32() : 0,
                    ProgramId = root.TryGetProperty("ProgramId", out var programId) ? programId.GetString() ?? "" : "",
                    Specialization = root.TryGetProperty("Specialization", out var spec) ? spec.GetString() ?? "" : "",
                    TotalCredits = root.TryGetProperty("TotalCredits", out var credits) ? credits.GetInt32() : 0,
                    CoursesTeaching = root.TryGetProperty("CoursesTeaching", out var coursesTeaching) && coursesTeaching.ValueKind == JsonValueKind.Array 
                        ? coursesTeaching.EnumerateArray().Select(x => x.GetString() ?? "").ToList() 
                        : new List<string>()
                },
                Role.TA => new TA
                {
                    Id = root.GetProperty("Id").GetString() ?? "",
                    Username = root.GetProperty("Username").GetString() ?? "",
                    Email = root.GetProperty("Email").GetString() ?? "",
                    Role = role,
                    PicturePath = root.TryGetProperty("PicturePath", out var pic) && pic.ValueKind != JsonValueKind.Null ? pic.GetString() : null,
                    LastLogin = root.GetProperty("LastLogin").GetDateTime(),
                    PasswordHash = root.GetProperty("PasswordHash").GetString() ?? "",
                    CoursesAssisting = root.TryGetProperty("CoursesAssisting", out var coursesAssisting) && coursesAssisting.ValueKind == JsonValueKind.Array 
                        ? coursesAssisting.EnumerateArray().Select(x => x.GetString() ?? "").ToList() 
                        : new List<string>(),
                    AssignedStudentIds = root.TryGetProperty("AssignedStudentIds", out var assigned) && assigned.ValueKind == JsonValueKind.Array 
                        ? assigned.EnumerateArray().Select(x => x.GetString() ?? "").ToList() 
                        : new List<string>(),
                    Specialization = root.TryGetProperty("Specialization", out var spec) ? spec.GetString() ?? "" : ""
                },
                Role.HeadOfDepartment => new HeadOfDepartment
                {
                    Id = root.GetProperty("Id").GetString() ?? "",
                    Username = root.GetProperty("Username").GetString() ?? "",
                    Email = root.GetProperty("Email").GetString() ?? "",
                    Role = role,
                    PicturePath = root.TryGetProperty("PicturePath", out var pic) && pic.ValueKind != JsonValueKind.Null ? pic.GetString() : null,
                    LastLogin = root.GetProperty("LastLogin").GetDateTime(),
                    PasswordHash = root.GetProperty("PasswordHash").GetString() ?? "",
                    ProgramIds = root.TryGetProperty("ProgramIds", out var prog) && prog.ValueKind == JsonValueKind.Array 
                        ? prog.EnumerateArray().Select(x => x.GetString() ?? "").ToList() 
                        : new List<string>(),
                    TAIds = root.TryGetProperty("TAIds", out var ta) && ta.ValueKind == JsonValueKind.Array 
                        ? ta.EnumerateArray().Select(x => x.GetString() ?? "").ToList() 
                        : new List<string>(),
                    StudentIds = root.TryGetProperty("StudentIds", out var stud) && stud.ValueKind == JsonValueKind.Array 
                        ? stud.EnumerateArray().Select(x => x.GetString() ?? "").ToList() 
                        : new List<string>()
                },
                _ => throw new NotSupportedException($"Role {role} is not supported")
            };
        }

        public override void Write(Utf8JsonWriter writer, UserBase value, JsonSerializerOptions options)
        {
            writer.WriteStartObject();
            
            // Base properties
            writer.WriteString("Id", value.Id);
            writer.WriteString("Username", value.Username);
            writer.WriteString("Email", value.Email);
            writer.WriteString("Role", value.Role.ToString());
            writer.WriteString("PicturePath", value.PicturePath);
            writer.WriteString("LastLogin", value.LastLogin);
            writer.WriteString("PasswordHash", value.PasswordHash);
            
            // Role-specific properties
            switch (value)
            {
                case Student student:
                    writer.WriteString("PhoneNumber", student.PhoneNumber);
                    writer.WriteNumber("Age", student.Age);
                    writer.WriteString("ProgramId", student.ProgramId);
                    writer.WriteString("Specialization", student.Specialization);
                    writer.WriteNumber("TotalCredits", student.TotalCredits);
                    writer.WritePropertyName("CoursesTeaching");
                    JsonSerializer.Serialize(writer, student.CoursesTeaching, options);
                    break;
                    
                case TA ta:
                    writer.WritePropertyName("CoursesAssisting");
                    JsonSerializer.Serialize(writer, ta.CoursesAssisting, options);
                    writer.WritePropertyName("AssignedStudentIds");
                    JsonSerializer.Serialize(writer, ta.AssignedStudentIds, options);
                    writer.WriteString("Specialization", ta.Specialization);
                    break;
                    
                    
                case HeadOfDepartment hod:
                    writer.WritePropertyName("ProgramIds");
                    JsonSerializer.Serialize(writer, hod.ProgramIds, options);
                    writer.WritePropertyName("TAIds");
                    JsonSerializer.Serialize(writer, hod.TAIds, options);
                    writer.WritePropertyName("StudentIds");
                    JsonSerializer.Serialize(writer, hod.StudentIds, options);
                    break;
            }
            
            writer.WriteEndObject();
        }
    }
}

