using AdvisingApp.Server;
using System.Linq;
using System.Reflection;
public class InputReader
{
    public static List<UNICourseItem> GetRemainingCourses(List<UNICourseItem> completedCourses, string specialty)
    {
        List<UNICourseItem> CoreCourses = CourseData.RequiredCsCourses.ToList();
        List<UNICourseItem> foundationsCourses = CourseData.FoundationsCourses.ToList();
        List<UNICourseItem> mathCourses = CourseData.MathElectives.ToList();
        List<UNICourseItem> softwareEngineeringCourses = CourseData.SoftwareEngineeringCourses.ToList();
        List<UNICourseItem> systemsCourses = CourseData.SystemsCourses.ToList();
        List<UNICourseItem> dataCourses = CourseData.DataApplicationsCourses.ToList();
        List<UNICourseItem> remainingCourses = new List<UNICourseItem>();

        int coreCourseCount = 0;
        int foundationsCourseCount = 0;
        int mathCoursecount = 0;
        int swCourseCount = 0;
        int systemsCourseCount = 0;
        int dataCourseCount = 0;
        double creditsCompleted = 0;
        //checks completed courses and removes them from remaining courses. it also counts how many courses have been completed in each category.
        foreach (var course in completedCourses)
        {
            creditsCompleted += course.Units ?? 0;
            if (softwareEngineeringCourses.Any(c => c.CourseCode == course.CourseCode && c.CourseTopic == course.CourseTopic))
            {
                swCourseCount++;
                RemoveCourse(course, softwareEngineeringCourses);
            }
            if (mathCourses.Any(c => c.CourseCode == course.CourseCode && c.CourseTopic == course.CourseTopic))
            {
                mathCoursecount++;
                RemoveCourse(course, mathCourses);
            }
            if (foundationsCourses.Any(c => c.CourseCode == course.CourseCode && c.CourseTopic == course.CourseTopic))
            {
                foundationsCourseCount++;
                RemoveCourse(course, foundationsCourses);
            }
            if (CoreCourses.Any(c => c.CourseCode == course.CourseCode && c.CourseTopic == course.CourseTopic))
            {
                coreCourseCount++;
                RemoveCourse(course, CoreCourses);
            }
            if (dataCourses.Any(c => c.CourseCode == course.CourseCode && c.CourseTopic == course.CourseTopic))
            {
                dataCourseCount++;
                RemoveCourse(course, dataCourses);
            }
        }
        var random = new Random();

        // add all remaining core courses to the remaining courses list
        foreach (var course in CoreCourses)
        {
            remainingCourses.Add(course);
        }

        //add math courses to the remaining courses list until 4 math courses have been completed
        while (mathCoursecount < 4)
        {
            remainingCourses.Add(mathCourses[random.Next(mathCourses.Count)]);
            mathCoursecount++;
        }

        //add specialty courses from foundations area until 3 courses have been completed.
        while (foundationsCourseCount < 3)
        {
            remainingCourses.Add(foundationsCourses[random.Next(foundationsCourses.Count)]);
            foundationsCourseCount++;
        }

        if (specialty == "Software Engineering")
        {
            while (swCourseCount < 3)
            {
                remainingCourses.Add(softwareEngineeringCourses[random.Next(softwareEngineeringCourses.Count)]);
                swCourseCount++;
            }

            while (systemsCourseCount < 1)
            {
                remainingCourses.Add(systemsCourses[random.Next(systemsCourses.Count)]);
                systemsCourseCount++;
            }

            while (dataCourseCount < 1)
            {
                remainingCourses.Add(dataCourses[random.Next(dataCourses.Count)]);
                dataCourseCount++;
            }
        }
    
        else if (specialty == "Systems")
        {
            while (systemsCourseCount < 3)
            {
                remainingCourses.Add(systemsCourses[random.Next(systemsCourses.Count)]);
                systemsCourseCount++;
            }

            while (swCourseCount < 1)
            {
                remainingCourses.Add(softwareEngineeringCourses[random.Next(softwareEngineeringCourses.Count)]);
                swCourseCount++;
            }

            while (dataCourseCount < 1)
            {
                remainingCourses.Add(dataCourses[random.Next(dataCourses.Count)]);
                dataCourseCount++;
            }
        }

        else if (specialty == "Data Applications")
        {
            while (dataCourseCount < 3)
            {
                remainingCourses.Add(dataCourses[random.Next(dataCourses.Count)]);
                dataCourseCount++;
            }
            while (swCourseCount < 1)
            {
                remainingCourses.Add(softwareEngineeringCourses[random.Next(softwareEngineeringCourses.Count)]);
                swCourseCount++;
            }
            while (systemsCourseCount < 1)
            {
                remainingCourses.Add(systemsCourses[random.Next(systemsCourses.Count)]);
                systemsCourseCount++;
            }
        }
        return remainingCourses;
    }

    public static List<UNICourseItem> GetCourses(string filePath)
    {
        List<UNICourseItem> courses = new List<UNICourseItem>();
        var fileContent = File.ReadLines(filePath);
        foreach (var line in fileContent)
        {
            List<string> tempList = GetListFromLine(line);
            UNICourseItem Course = MapListToUNICourseItem(tempList);
            courses.Add(Course);
        }
        return courses;
    }

    public static List<UNICourseItem> GetCompletedCourses(string filePath)
    {
        List<UNICourseItem> completedCourses = new List<UNICourseItem>();
        var fileContent = File.ReadLines(filePath);

        foreach (var line in fileContent)
        {
            List<string> tempList = GetListFromLine(line);
            UNICourseItem Course = MapListToUNICourseItem(tempList);

            if (Course.Grade == "W" || Course.Grade == "F" || Course.Grade == "D" || Course.Grade == "D+" || Course.Grade == "D-")
            {
                continue;
            }
            completedCourses.Add(Course);
        }
        return completedCourses;
    }

    public static void RemoveCourse(UNICourseItem course, List<UNICourseItem> courseList)
    {
        foreach (var item in courseList)
        {
            if (item.CourseCode == course.CourseCode && item.CourseTopic == course.CourseTopic)
            {
                courseList.Remove(item);
                break;
            }
        }
    }


    public static UNICourseItem MapListToUNICourseItem(List<string> wordList)
    {
        string title = "";
        for( int i = 2; i < wordList.Count-5;   i ++ )
        {
            title += wordList[i] + " ";
        }
        UNICourseItem courseItem = new UNICourseItem
        {
            CourseTopic = wordList[0],
            CourseCode = wordList[1],
            Title = title.Trim(),
            Grade = wordList[wordList.Count - 2],
            Term = wordList[wordList.Count - 3],
            Units = double.TryParse(wordList[wordList.Count - 5], out double units) ? units : null,
        };
        return courseItem;
    }

    public static List<string> GetListFromLine(string line)
    {
        List<string> outputList = new List<string>();
        string[] words = line.Split(new[] { ' ', '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries);

        foreach (var word in words)
        {
            outputList.Add(word);
        }
        return outputList;
    }

    public static List<UNICourseItem> TrimList(List<UNICourseItem> course_list, List<UNICourseItem> completedCourses)
    {
        foreach (UNICourseItem course in course_list)
        {
            if (course.CourseCode == null || course.CourseTopic == null || course.Title == null || course.Units == null || course.Term == null || course.Grade == null)
            {
                course_list.Remove(course);
            }

            if (course.CourseCode == "Course" || course.CourseTopic == "Topic" || course.Title == "Title" || course.Term == "Term" || course.Grade == "Grade")
            {
                course_list.Remove(course);
            }

            if (completedCourses.Any(c => c.CourseCode == course.CourseCode && c.CourseTopic == course.CourseTopic))
            {
                course_list.Remove(course);
            }
        }
        return course_list;
    }
}