using System;

namespace Tms1Core;

// ====== Exercise 3B: IGradable Contract ======
public interface IGradable
{
    string Title { get; }
    decimal CalculateGrade();
}

public class Quiz : IGradable
{
    public required string Title { get; init; }
    public required int CorrectAnswers { get; init; }
    public required int TotalQuestions { get; init; }
    
    public decimal CalculateGrade()
    {
        if (TotalQuestions == 0) return 0m;
        return (decimal)CorrectAnswers / TotalQuestions * 100m;
    }
}

public class LabAssignment : IGradable
{
    public required string Title { get; init; }
    public required decimal FunctionalityScore { get; init; }
    public required decimal CodeQualityScore { get; init; }
    
    public decimal CalculateGrade()
    {
        return (FunctionalityScore * 0.7m) + (CodeQualityScore * 0.3m);
    }
}

// ====== Exercise 3 & 4: Core Data Models ======

// ⚠️ ለክፍል 1 እና 2 ማነጻጸሪያ የነበረው የድሮው ክላስ
public class StudentClass
{
    public string Name { get; }
    public string Course { get; }
    
    public StudentClass(string name, string course)
    {
        Name = name;
        Course = course;  
    }
}

public record StudentRecord(string Name, string Course);

public record EnrollmentRecord(string StudentId, string CourseCode, DateTime EnrolledAt);

// 🚀 የ Exercise 4 ዋና የተማሪ (Student) ክላስ ከቅድመ ሁኔታ ማረጋገጫ ጋር
public class Student
{
    public required string Id { get; init; }
    public required string Name { get; set; }
    public required int Age { get; set; }
    public decimal GPA { get; set; }
}

public class Course
{
    public required string Code { get; init; }
    
    public required string Title
    {
        get;
        set => field = !string.IsNullOrWhiteSpace(value)
            ? value 
            : throw new ArgumentException("Title cannot be empty or whitespace.", nameof(value));
    }

    public int Capacity
    {
        get;
        set => field = value > 0
            ? value
            : throw new ArgumentOutOfRangeException(nameof(value), "System constraint: Capacity must be greater than zero.");
    }
    
    public int EnrolledCount { get; set; }
}

// ====== Exercise 4: Business Rules Logic (Guard Clauses) ======
public class EnrollmentService
{
    public EnrollmentRecord ProcessRegistration(Student student, Course course)
    {
        // Guard Clause 1: የገባው ተማሪ መኖሩን ማረጋገጥ
        if (student == null)
            throw new ArgumentNullException(nameof(student), "Student data cannot be null.");

        // Guard Clause 2: የገባው ኮርስ መኖሩን ማረጋገጥ
        if (course == null)
            throw new ArgumentNullException(nameof(course), "Course data cannot be null.");

        // Guard Clause 3: የኮርሱን አቅም ማረጋገጥ (የቢዝነስ ሕግ)
        if (course.EnrolledCount >= course.Capacity)
            throw new InvalidOperationException($"Course {course.Code} has no available seats.");

        // ሁሉም ቅድመ ሁኔታዎች ካለፉ ምዝገባው ይጸድቃል
        course.EnrolledCount++;
        return new EnrollmentRecord(student.Id, course.Code, DateTime.UtcNow);
    }
}