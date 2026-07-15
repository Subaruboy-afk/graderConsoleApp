using System.Collections.Immutable;

namespace Final;

public static class GradeStudents
{
    public static void Assignment(string name, ImmutableDictionary<string, int> scores)
    {
        int scoreSum = 0;

        int subjectCount = scores.Count;

        double totalCreditPoints = 0;

        System.Console.WriteLine($"{name}'s Profile");
        System.Console.WriteLine("\nSubject\t\tGrade");

        foreach (var item in scores.OrderBy(item => item.Key))
        {
            string currentSubject = item.Key;
            int studentScore = item.Value;
            scoreSum += item.Value;
            string grades = studentScore switch
            {
                >= 97 => "A+",
                >= 93 => "A",
                >= 90 => "A-",
                >= 87 => "B+",
                >= 83 => "B",
                >= 80 => "B-",
                >= 77 => "C+",
                >= 73 => "C",
                >= 70 => "C-",
                >= 67 => "D+",
                >= 63 => "D",
                >= 60 => "D-",
                _ => "F"
            };

            Console.WriteLine($"{currentSubject}\t\t{grades}");

            int credit = grades switch
            {
                "A+" or "A" or "A-" => 5,
                "B+" or "B" or "B-" => 4,
                "C+" or "C" or "C-" => 3,
                "D+" or "D" or "D-" => 2,
                "F" or "F-" => 1,
                _ => 0
            };
            totalCreditPoints += credit;
        }

        double CGPA = totalCreditPoints / subjectCount;
        System.Console.WriteLine($"\nCGPA for {name} is: {CGPA:F2}");
        int average = scoreSum / subjectCount;
        System.Console.WriteLine($"\n{name}'s average:[{average}%]\n\n\n");
    }
}