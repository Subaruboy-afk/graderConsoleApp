using Final;
using System.Collections.Immutable;

var sophia = new Student(
    "Sophia",
    ImmutableDictionary.CreateRange(new Dictionary<string, int>
    {
        ["Math"] = 95,
        ["Science"] = 86,
        ["Grammar"] = 87,
        ["History"] = 98,
        ["Ecnmcs"] = 100,
        ["Arts"] = 94,
        ["Music"] = 90
    })
);

var andrew = new Student(
"Andrew",
    ImmutableDictionary.CreateRange(new Dictionary<string, int>
    {
        ["Math"] = 92,
        ["Science"] = 89,
        ["Grammar"] = 81,
        ["History"] = 96,
        ["Ecnmcs"] = 90,
        ["Arts"] = 89,
        ["Music"] = 90
    })
);

var emma = new Student(
"Emma",
    ImmutableDictionary.CreateRange(new Dictionary<string, int>
    {
        ["Math"] = 90,
        ["Science"] = 85,
        ["Grammar"] = 87,
        ["History"] = 98,
        ["Ecnmcs"] = 68,
        ["Arts"] = 89,
        ["Music"] = 89
    })
);

var logan = new Student(
"Logan",
    ImmutableDictionary.CreateRange(new Dictionary<string, int>
    {
        ["Math"] = 90,
        ["Science"] = 95,
        ["Grammar"] = 87,
        ["History"] = 88,
        ["Ecnmcs"] = 96,
        ["Arts"] = 96,
        ["Music"] = 9
    })
);

GradeStudents.Assignment(logan.Name, logan.Scores);
GradeStudents.Assignment(emma.Name, emma.Scores);
GradeStudents.Assignment(andrew.Name, andrew.Scores);
GradeStudents.Assignment(sophia.Name, sophia.Scores);



