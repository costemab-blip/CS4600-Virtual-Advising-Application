namespace AdvisingApp.Server;

public static class CourseData
{
    public static readonly List<UNICourseItem> RequiredCsCourses = new()
    {
        new UNICourseItem { CourseTopic = "CS", CourseCode = "1410", Title = "Computer Organization", Units = 3.0, Term = "FALL/SPRING", Grade = "N" },
        new UNICourseItem { CourseTopic = "CS", CourseCode = "1510", Title = "Introduction to Computing", Units = 4.0, Term = "FALL/SPRING", Grade = "N" },
        new UNICourseItem { CourseTopic = "CS", CourseCode = "1520", Title = "Data Structures", Units = 4.0, Term = "FALL/SPRING", Grade = "N" },
        new UNICourseItem { CourseTopic = "CS", CourseCode = "1800", Title = "Discrete Structures", Units = 3.0, Term = "FALL/SPRING", Grade = "N" },
        new UNICourseItem { CourseTopic = "CS", CourseCode = "2530", Title = "Intermediate Computing", Units = 3.0, Term = "FALL/SPRING", Grade = "N" },
        new UNICourseItem { CourseTopic = "CS", CourseCode = "3730", Title = "Project Management", Units = 1.0, Term = "FALL/SPRING", Grade = "N" },
        new UNICourseItem { CourseTopic = "CS", CourseCode = "4800", Title = "Undergraduate Research in Computer Science", Units = 1.0, Term = "FALL/SPRING", Grade = "N" },
    };

    public static readonly List<UNICourseItem> FoundationsCourses = new()
    {
        new UNICourseItem { CourseTopic = "CS", CourseCode = "3530", Title = "Design and Analysis of Algorithms", Units = 3.0, Term = "FALL", Grade = "N" },
        new UNICourseItem { CourseTopic = "CS", CourseCode = "3540", Title = "Programming Languages and Paradigms", Units = 3.0, Term = "SPRG", Grade = "N" },
        new UNICourseItem { CourseTopic = "CS", CourseCode = "3810", Title = "Theory of Computation", Units = 3.0, Term = "SPRG", Grade = "N" },
        //new UNICourseItem { CourseTopic = "CS", CourseCode = "5810", Title = "Theory of Computation", Units = 3.0, Term = "SPRG", Grade = "N" },
        new UNICourseItem { CourseTopic = "CS", CourseCode = "4550", Title = "Translation of Programming Languages", Units = 3.0, Term = "FALL", Grade = "N" },
        //new UNICourseItem { CourseTopic = "CS", CourseCode = "5550", Title = "Translation of Programming Languages", Units = 3.0, Term = "FALL", Grade = "N" },
        new UNICourseItem { CourseTopic = "CS", CourseCode = "4880", Title = "Topics in Computer Science", Units = 3.0, Term = "", Grade = "N" },
        //new UNICourseItem { CourseTopic = "CS", CourseCode = "5880", Title = "Topics in Computer Science", Units = 3.0, Term = "", Grade = "N" },
    };

    public static readonly List<UNICourseItem> MathElectives = new()
    {
        new UNICourseItem { CourseTopic = "MATH", CourseCode = "1420", Title = "Calculus I", Units = 4.0, Term = "Fall", Grade = "N" },
        new UNICourseItem { CourseTopic = "MATH", CourseCode = "1421", Title = "Calculus II", Units = 4.0, Term = "SPRG", Grade = "N" },
        new UNICourseItem { CourseTopic = "MATH", CourseCode = "2500", Title = "Linear Algebra for Applications", Units = 4.0, Term = "", Grade = "N" },
        new UNICourseItem { CourseTopic = "MATH", CourseCode = "3440", Title = "Numerical Analysis", Units = 4.0, Term = "", Grade = "N" },
        //new UNICourseItem { CourseTopic = "MATH", CourseCode = "5440", Title = "Numerical Analysis", Units = 4.0, Term = "", Grade = "N" },
        new UNICourseItem { CourseTopic = "MATH", CourseCode = "3530", Title = "Combinatorics", Units = 4.0, Term = "", Grade = "N" },
        new UNICourseItem { CourseTopic = "MATH", CourseCode = "3752", Title = "Introduction to Probability", Units = 4.0, Term = "", Grade = "N" },
        //new UNICourseItem { CourseTopic = "MATH", CourseCode = "5752", Title = "Introduction to Probability", Units = 4.0, Term = "", Grade = "N" },
        new UNICourseItem { CourseTopic = "STAT", CourseCode = "1772", Title = "Introduction to Statistical Method", Units = 4.0, Term = "", Grade = "N" },
        new UNICourseItem { CourseTopic = "STAT", CourseCode = "4784", Title = "Introduction to Machine Learning", Units = 4.0, Term = "", Grade = "N" },
        //new UNICourseItem { CourseTopic = "STAT", CourseCode = "5784", Title = "Introduction to Machine Learning", Units = 4.0, Term = "", Grade = "N" },
    };

    public static readonly List<UNICourseItem> SoftwareEngineeringCourses = new()
    {
        new UNICourseItem { CourseTopic = "CS", CourseCode = "2720", Title = "Software Engineering", Units = 3.0, Term = "", Grade = "N" },
        new UNICourseItem { CourseTopic = "CS", CourseCode = "3120", Title = "User Interface Design", Units = 3.0, Term = "Spring", Grade = "N" },
        new UNICourseItem { CourseTopic = "CS", CourseCode = "5120", Title = "User Interface Design", Units = 3.0, Term = "Spring", Grade = "N" },
        new UNICourseItem { CourseTopic = "CS", CourseCode = "3750", Title = "Software Verification and Validation", Units = 3.0, Term = "Spring", Grade = "N" },
        //new UNICourseItem { CourseTopic = "CS", CourseCode = "5750", Title = "Software Verification and Validation", Units = 3.0, Term = "Spring", Grade = "N" },
        new UNICourseItem { CourseTopic = "CS", CourseCode = "4740", Title = "Real-Time Embedded Systems", Units = 3.0, Term = "Fall", Grade = "N" },
        //new UNICourseItem { CourseTopic = "CS", CourseCode = "5740", Title = "Real-Time Embedded Systems", Units = 3.0, Term = "Fall", Grade = "N" },
        new UNICourseItem { CourseTopic = "CS", CourseCode = "4880", Title = "Topics in Computer Science", Units = 3.0, Term = "Fall", Grade = "N" },
        //new UNICourseItem { CourseTopic = "CS", CourseCode = "5880", Title = "Topics in Computer Science", Units = 3.0, Term = "Fall", Grade = "N" },

    };

    public static readonly List<UNICourseItem> SystemsCourses = new()
    {
        new UNICourseItem { CourseTopic = "CS", CourseCode = "2420", Title = "Computer Architecture and Parallel Programming", Units = null, Term = "", Grade = "N" },
        new UNICourseItem { CourseTopic = "CS", CourseCode = "2470", Title = "Networking", Units = 3.0, Term = "", Grade = "N" },
        new UNICourseItem { CourseTopic = "CS", CourseCode = "3430", Title = "Operating Systems", Units = 3.0, Term = "", Grade = "N" },
        //new UNICourseItem { CourseTopic = "CS", CourseCode = "5430", Title = "Operating Systems", Units = 3.0, Term = "", Grade = "N" },
        new UNICourseItem { CourseTopic = "CS", CourseCode = "4400", Title = "System Administration", Units = 3.0, Term = "", Grade = "N" },
        //new UNICourseItem { CourseTopic = "CS", CourseCode = "5400", Title = "System Administration", Units = 3.0, Term = "", Grade = "N" },
        new UNICourseItem { CourseTopic = "CS", CourseCode = "4410", Title = "System Security", Units = 3.0, Term = "", Grade = "N" },
        //new UNICourseItem { CourseTopic = "CS", CourseCode = "5410", Title = "System Security", Units = 3.0, Term = "", Grade = "N" },
        new UNICourseItem { CourseTopic = "CS", CourseCode = "4420", Title = "Applied Systems Forensics", Units = 3.0, Term = "", Grade = "N" },
        new UNICourseItem { CourseTopic = "CS", CourseCode = "4880", Title = "Topics in Computer Science", Units = 3.0, Term ="", Grade = "N" },
        //new UNICourseItem { CourseTopic = "CS", CourseCode = "5880", Title = "Topics in Computer Science", Units = 3.0  , Term ="", Grade = "N" },
    };

    public static readonly List<UNICourseItem> DataApplicationsCourses = new()
    {
        new UNICourseItem { CourseTopic = "CS", CourseCode = "3140", Title = "Database Systems", Units = 3.0, Term = "", Grade = "N" },
        //new UNICourseItem { CourseTopic = "CS", CourseCode = "5140", Title = "Database Systems", Units = 3.0, Term = "", Grade = "N" },
        new UNICourseItem { CourseTopic = "CS", CourseCode = "3150", Title = "Information Storage and Retrieval", Units = 3.0, Term = "", Grade = "N" },
        //new UNICourseItem { CourseTopic = "CS", CourseCode = "5150", Title = "Information Storage and Retrieval", Units = 3.0, Term = "", Grade = "N" },
        new UNICourseItem { CourseTopic = "CS", CourseCode = "3610", Title = "Artificial Intelligence", Units = 3.0, Term = "", Grade = "N" },
        //new UNICourseItem { CourseTopic = "CS", CourseCode = "5610", Title = "Artificial Intelligence", Units = 3.0, Term = "", Grade = "N" },
        new UNICourseItem { CourseTopic = "CS", CourseCode = "3650", Title = "Computational Biology", Units = 3.0, Term = "", Grade = "N" },
        //new UNICourseItem { CourseTopic = "CS", CourseCode = "5650", Title = "Computational Biology", Units = 3.0, Term = "", Grade = "N" },
    };
}
