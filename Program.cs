using System;
using System.Collections.Generic;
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
// ክላስን መፈተሽ (አድራሻ ያወዳድራል -> False)
var class1 = new StudentClass("ABEBE", "CS-401");
var class2 = new StudentClass("ABEBE", "CS-401");
Console.WriteLine($"\nClass Equality: {class1 == class2}"); // ✅ እዚህ ጋር የነበረው ስፔስ ተስተካክሏል

// ሪኮርድን መፈተሽ (ዳታ ያወዳድራል -> True)
var record1 = new StudentRecord("ABEBE", "CS-401");
var record2 = new StudentRecord("ABEBE", "CS-401");
Console.WriteLine($"Record Equality: {record1 == record2}");

// ==========================================
// Exercise 3 - Part 2: Immutability Pipeline
// ==========================================
var enrollment = new EnrollmentRecord("STU-001", "CS-401", DateTime.UtcNow);
Console.WriteLine($"Original:{enrollment}");

// 'with' በመጠቀም አዲስ ኮፒ መሥራት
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

return; // የቶፕ-ሌቨል ስቴትመንት ማቆሚያ

// ሪፖርት ማውጫ ዘዴ (Method)
void PrintGradeReport(IEnumerable<IGradable> assessments)
{
    Console.WriteLine("--- Generating End-of-Semester Review ---");
    foreach(var item in assessments)
    {
        Console.WriteLine($"Assessment: {item.Title} | Final Grade: {item.CalculateGrade():F2}%");
    }
}