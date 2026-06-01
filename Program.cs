using System;
using System.Collections.Generic;
using System.Linq; // 👈 LINQ በትክክል እንዲሠራ 
using Tms1Core;

// ==========================================
// Exercise 1: Null Safety Flows
// ==========================================
string? region = null;
string? upperRegion = region?.ToUpper();
Console.WriteLine($"Region(conditional):'{upperRegion}' (ባዶ መሆኑን ልብ በል)");

string displayRegion = region ?? "Unassigned";
Console.WriteLine($"Region (coalesced): {displayRegion}");

region ??= "Addis Ababa";
Console.WriteLine($"Region (assigned): {region}");

// ==========================================
// Step 3: Declare Your First TMS Variables
// ==========================================
string studentName = "Abeba";
string studentId  = "STU-001";
int enrollmentCount = 3;
decimal grantAmount = 1999.99m;
DateTime enrolledAt = DateTime.UtcNow;
string? campusRegion  = null;

Console.WriteLine($"\nStudent:{studentName} ({studentId})");
Console.WriteLine($"Courses: {enrollmentCount}");
Console.WriteLine($"Grant: {grantAmount:F2}");
Console.WriteLine($"Enrolled: {enrolledAt:yyyy-MM-dd}");
Console.WriteLine($"Campus: {campusRegion ?? "Not assigned"}");

// ==========================================
// Exercise 2: The Ministry Audit Failure
// ==========================================
decimal grantPerStudent = 1999.99m;
decimal totalAllocation = grantPerStudent * 100_000m;
Console.WriteLine($"\nTotal allocated (decimal): {totalAllocation}");
Console.WriteLine($"Total allocated (formatted): {totalAllocation:F2}");

// ==========================================
// Exercise 3 - Part 1: Class vs Record Equality
// ==========================================
var class1 = new StudentClass("ABEBE", "CS-401");
var class2 = new StudentClass("ABEBE", "CS-401");
Console.WriteLine($"\nClass Equality: {class1 == class2}");

var record1 = new StudentRecord("ABEBE", "CS-401");
var record2 = new StudentRecord("ABEBE", "CS-401");
Console.WriteLine($"Record Equality: {record1 == record2}");

// ==========================================
// Exercise 3 - Part 2: Immutability Pipeline
// ==========================================
var enrollment = new EnrollmentRecord("STU-001", "CS-401", DateTime.UtcNow);
Console.WriteLine($"Original:{enrollment}");

var corrected = enrollment with { CourseCode = "CS-402" };
Console.WriteLine($"Corrected: {corrected}");

var duplicate = new EnrollmentRecord("STU-001", "CS-401", enrollment.EnrolledAt);
Console.WriteLine($"Same data? {enrollment == duplicate}"); 
  
// ==========================================
// Exercise 3 - Part 3: Course Capacity (field keyword)
// ==========================================
Console.WriteLine("\n=== Exercise 3 - Part 2: Course Capacity ===");
var course = new Course { Code = "CS-401", Title = "Advanced C#", Capacity = 30 };
Console.WriteLine($"Course Created:{course.Title} (Capacity: {course.Capacity})");

try
{
    Console.WriteLine("Trying to set invalid capacity (-5)...");
    course.Capacity = -5; 
}
catch(ArgumentOutOfRangeException ex)
{
    Console.WriteLine($"✅ Blocked! Captured Exception: {ex.Message}");
}

try
{
    Console.WriteLine("Trying to set empty title...");
    course.Title = ""; 
}
catch(ArgumentException ex)
{
    Console.WriteLine($"✅ Blocked! Captured Exception: {ex.Message}");
}

// ==========================================
// Exercise 3B: Interface Contract Wiring
// ==========================================
Console.WriteLine("\n=== Exercise 3B: Interface Grade Report ===");

IGradable[] studentAssessments = [
    new Quiz { Title = "C# Basics Quiz", CorrectAnswers = 18, TotalQuestions = 20 },
    new LabAssignment { Title = "Database API Lab", FunctionalityScore = 90m, CodeQualityScore = 85m }
];

PrintGradeReport(studentAssessments);

// ==========================================
// Exercise 4: Enrollment Service Testing
// ==========================================
Console.WriteLine("\n=== Exercise 4: Testing Guard Clauses ===");

var service = new EnrollmentService();
var validStudent = new Student { Id = "S1", Name = "Abeba", Age = 20, GPA = 3.8m };
var validCourse = new Course { Code = "CS-401", Title = "Advanced C#", Capacity = 30 };

var regResult = service.ProcessRegistration(validStudent, validCourse);
Console.WriteLine($"🎉 Success! Enrolled: {regResult.StudentId} in {regResult.CourseCode}");

try
{
    Console.WriteLine("\nTesting Guard: Passing null student...");
    service.ProcessRegistration(null, validCourse);
}
catch (ArgumentNullException ex)
{
    Console.WriteLine($"✅ Guard caught missing parameter: {ex.ParamName}");
}

var fullCourse = new Course { Code = "CS-402", Title = "Full Course", Capacity = 1 };
fullCourse.EnrolledCount = 1; 

try
{
    Console.WriteLine("\nTesting Guard: Passing a full course...");
    service.ProcessRegistration(validStudent, fullCourse);
}
catch (InvalidOperationException ex)
{
    Console.WriteLine($"✅ Business rule caught: {ex.Message}");
}

// ==========================================
// 🚀 🚀 እዚህ ጋ ነው የሚገባው! 🚀 🚀
// Exercise 5: LINQ & Modern Collection Expression
// ==========================================
Console.WriteLine("\n=== Exercise 5: LINQ Leaderboard & Collections ===");

// 1. የሊስት ዳታ ማዘጋጀት
List<Student> students = [
    new Student { Id = "S1", Name = "Abeba", Age = 22, GPA = 3.8m }, 
    new Student { Id = "S2", Name = "Kidane", Age = 21, GPA = 2.4m }, 
    new Student { Id = "S3", Name = "Dawit", Age = 20, GPA = 3.1m }, 
    new Student { Id = "S4", Name = "Sara", Age = 23, GPA = 3.9m }, 
    new Student { Id = "S5", Name = "Frehiwot", Age = 19, GPA = 2.0m }, 
    new Student { Id = "S6", Name = "Yonas", Age = 24, GPA = 3.5m }, 
    new Student { Id = "S7", Name = "Meron", Age = 22, GPA = 1.8m }, 
    new Student { Id = "S8", Name = "Tesfaye", Age = 21, GPA = 2.9m }
];

// honors leaderbord  be LINQ ማጣራት
var leaderbord = students 
.Where(s => s.GPA >= 3.5m)
.OrderByDescending(s => s.GPA)
.Select(s => s.Name)
.ToList();

Console.WriteLine($"Found {leaderbord.Count} Honors Student:");
foreach (var name in leaderbord)
{
    Console.WriteLine($" - {name}");
}
//Average GPA
decimal averageGpa = students.Count > 0 ? students.Average(s => s.GPA):0m;
Console.WriteLine($"\nClass Average GPA: {averageGpa:F2}");
// 4. በደረጃ መቧደን (GroupBy)
var standingGroups = students.GroupBy(s => s.GPA switch 
{ 
    >= 3.5m => "Honors", 
    >= 2.5m => "Good Standing", 
    >= 2.0m => "Probation", 
    _       => "Academic Warning" 
});
Console.WriteLine("\n--- Academic Standing Report ---");
foreach (var group in standingGroups)
{
    Console.WriteLine($"\n{group.Key} ({group.Count()}):");
    foreach(var s in group)
    {
        Console.WriteLine($" {s.Name} GPA: {s.GPA}");
    }
}
// 5 spread operator 
string[] backendCourses = ["C#", "ASP.NET Core"];
string[] frontendCourses = ["TypeScript", "Angular"];
string[] allCourses  = [.. backendCourses, ..frontendCourses, "Capstone"];
Console.WriteLine($"\nFull Curriculem: {string.Join(",", allCourses)}");

//መለማመጃ
List<int> numbers = [ 2, 5, 12, 8, 20, 3, 15 ];
var bigNumbers = numbers.Where(n => n > 10).ToList();

var minNumbers = numbers.Where(n => n < 10).ToList();
Console.WriteLine("--- ከ 10 በላይ የሆኑት ቁጥሮች ዝርዝር ---");
foreach(var num in bigNumbers)
{
    Console.WriteLine(num);
}
//print less than 10 numbers
Console.WriteLine("\n list less tha 10 numbers");
foreach(var num1 in minNumbers)
{
    Console.WriteLine(num1);
}

//ተጨማሪ list Examples
List<int> numbers1 = [100, 20,10,30,40,50,70,3,7,8];
List<int> finalResult = numbers1
.Where(n => n > 10)
.OrderByDescending(n => n)
.Select(n => n*2)
.ToList();
Console.WriteLine("--- የሁሉንም LINQ ጥምረት ውጤት ---");
foreach(var num2 in finalResult)
{
    Console.WriteLine(num2);
}
//4. 📊 የሊንክ አጠቃላይ ስሌቶች (Aggregates)
 int totalSum = numbers1.Sum();
 double averageValue = numbers1.Average();
 int maxNumbers = numbers1.Max();

 Console.WriteLine($"\n የመጀመሪያዎቹ ቁጥሮች ድምር (Sum): {totalSum}");
 Console.WriteLine($"የቁጥሮቹ አማካይ (Average): {averageValue:F2}");
Console.WriteLine($"ትልቁ ቁጥር (Max): {maxNumbers}");
return; // 👈 የሁሉም የሚሄዱ ኮዶች ማቆሚያ መስመር!


// ==========================================
// የሪፖርት ማውጫ ዘዴ (Methods ከ return በታች መሆን አለባቸው)
// ==========================================
void PrintGradeReport(IEnumerable<IGradable> assessments)
{
    Console.WriteLine("--- Generating End-of-Semester Review ---");
    foreach(var item in assessments)
    {
        Console.WriteLine($"Assessment: {item.Title} | Final Grade: {item.CalculateGrade():F2}%");
    }
}