using System;
using System.Runtime.CompilerServices;
namespace Tms1Core;
public class EnrollmentServices
{
    public EnrollmentRecord ProcessRegistration(Student? student, Course? course)
    {
        // 🛡 TODO 1: Guard Clauses (ገና በር ላይ መከላከል)
        
        // 1. ተማሪው null ከሆነ ወዲያውኑ አቁም
    if(student is null)
     throw new ArgumentNullException(nameof(student), "Student data cannot be null.");
     // 2. ኮርሱ null ከሆነ ወዲያውኑ አቁም
     if(course is null)
     throw new ArgumentNullException(nameof(course), "course data cannot be null.");
     // 3. የኮርሱ አቅም ከሞላ (የተመዘገቡት ከአቅሙ ጋር እኩል ወይም ከበለጡ)
     if(course.EnrolledCount >= course.Capacity)
     throw new InvalidOperationException($"Bussines rule violation: Course '{course.Title}' is full!");
     // 🎯 የ C# 14 Switch Expression (ደረጃን በአጭሩ መመደብ)
        // >= 3.5 Honors, >= 2.5 Good Standing, ከዛ በታች Academic Warning
       string standing = student.GPA switch
        {
            >= 3.5m => "Honors",
            >= 2.5m => "Good Standing",
            _       => "Academic Warning" // Fallback arm (ከላይ ካልተመደበ እዚህ ይገባል)
        };
        // ውጤቱን በኮንሶል ላይ እናትማለን
        Console.WriteLine($"Academic Standing Check: {student.Name} is in {standing}.");

        // 🚀 TODO 3: አዲስ የኢንሮልመንት ሪኮርድ ፈጥሮ መመለስ (Originalዱ አይነካም)
        return new EnrollmentRecord(student.Id, course.Code, DateTime.UtcNow);
        
    }
}