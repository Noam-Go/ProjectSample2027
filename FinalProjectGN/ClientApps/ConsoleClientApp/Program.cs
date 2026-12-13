using Model;
using System;
using System.Text;
using System.Text.RegularExpressions;
using System.Linq;
using ViewModel;

namespace ConsoleClientApp
{


    namespace ConsoleClientApp
    {
        public class Program
        {
            static void Main(string[] args)
            {
                //// תמיכה בהצגת עברית תקינה בחלון ה-Console
                //Console.OutputEncoding = Encoding.UTF8;

                //Console.WriteLine("=========================================================");
                //Console.WriteLine("   מערכת Campus - הדגמת שכבת Model, פולימורפיזם ו-LINQ   ");
                //Console.WriteLine("=========================================================\n");

                //// =========================================================================
                //// שלב 1: יצירת טבלאות העזר (Lookups) - תואם לסקריפט ה-SQL
                //// =========================================================================
                //City c1 = new City { Id = 1, CityName = "תל אביב" };
                //City c2 = new City { Id = 2, CityName = "ירושלים" };
                //City c3 = new City { Id = 3, CityName = "חיפה" };
                //City c4 = new City { Id = 4, CityName = "ראשון לציון" };
                //CitiesList cities = new CitiesList { c1, c2, c3, c4 };

                //Role rAdmin = new Role { Id = 1, RoleName = "Admin" };
                //Role rTeacher = new Role { Id = 2, RoleName = "Teacher" };
                //Role rStudent = new Role { Id = 3, RoleName = "Student" };

                //Degree degBA = new Degree { Id = 1, DegreeName = "B.A." };
                //Degree degBSc = new Degree { Id = 2, DegreeName = "B.Sc." };

                //AcademicRank rankAssocProf = new AcademicRank { Id = 3, RankName = "Associate Professor" };

                //StudentStatus statusCandidate = new StudentStatus { Id = 1, StatusName = "מועמד" };
                //StudentStatus statusActive = new StudentStatus { Id = 2, StatusName = "מן המניין" };

                //AcademicYear year2025 = new AcademicYear { Id = 6, AcademicYearName = "2025-2026" };
                //Semester semFall = new Semester { Id = 1, SemesterName = "סמסטר סתיו" };
                //Semester semWinter = new Semester { Id = 2, SemesterName = "סמסטר חורף" };

                //SemesterInAYear fall2025 = new SemesterInAYear { Id = 1, Semester = semFall, Year = year2025 };
                //SemesterInAYear winter2025 = new SemesterInAYear { Id = 2, Semester = semWinter, Year = year2025 };

                //// =========================================================================
                //// שלב 2: יצירת הישויות היורשות מ-Person (תואם לרשומות 1–4 ב-PersonTBL)
                //// =========================================================================

                //// Id 1: מנהל מערכת - אבי כהן
                //Admin adminAvi = new Admin
                //{
                //    Id = 1,
                //    FirstName = "אבי",
                //    LastName = "כהן",
                //    City = c1,
                //    Phone = "050-1111111",
                //    Birthday = new DateTime(1980, 5, 15),
                //    Street = "הרצל",
                //    HouseNumber = 10,
                //    ZipCode = "6511101",
                //    AppointmentDate = new DateTime(2020, 9, 1),
                //    Department = "הנהלת הקמפוס ומערכות מידע"
                //};

                //// Id 2: מרצה - דנה לוי
                //Teacher teacherDana = new Teacher
                //{
                //    Id = 2,
                //    FirstName = "דנה",
                //    LastName = "לוי",
                //    City = c2,
                //    Phone = "052-2222222",
                //    Birthday = new DateTime(1978, 11, 20),
                //    Street = "יפו",
                //    HouseNumber = 45,
                //    ZipCode = "9414201",
                //    HireDate = new DateTime(2018, 9, 1),
                //    AcademicRank = rankAssocProf
                //};

                //// Id 3: סטודנט מן המניין - עומר מזרחי
                //Student studentOmer = new Student
                //{
                //    Id = 3,
                //    FirstName = "עומר",
                //    LastName = "מזרחי",
                //    City = c3,
                //    Phone = "054-3333333",
                //    Birthday = new DateTime(2001, 3, 10),
                //    Street = "הנשיא",
                //    HouseNumber = 12,
                //    ZipCode = "3464201",
                //    LearnToDegree = degBSc,
                //    StudentStatus = statusActive,
                //    RegistrationDate = new DateTime(2023, 10, 15)
                //};

                //// Id 4: סטודנטית מועמדת - נועה גולן (ללא מיקוד - לבדיקת NULL בכתובת)
                //Student studentNoa = new Student
                //{
                //    Id = 4,
                //    FirstName = "נועה",
                //    LastName = "גולן",
                //    City = c4,
                //    Phone = "053-4444444",
                //    Birthday = new DateTime(2002, 8, 25),
                //    Street = "רוטשילד",
                //    HouseNumber = 8,
                //    ZipCode = null,
                //    LearnToDegree = degBA,
                //    StudentStatus = statusCandidate,
                //    RegistrationDate = new DateTime(2025, 5, 1)
                //};

                //StudentsList allStudents = new StudentsList { studentOmer, studentNoa };
                //TeachersList allTeachers = new TeachersList { teacherDana };

                //// =========================================================================
                //// שלב 3: יצירת קורסים, שיעורים (Lesson) וקישור לאוספים הפנימיים
                //// =========================================================================
                //Course courseOOP = new Course { Id = 1, CourseName = "תכנות מונחה עצמים", Description = "C# ו-OOP מתקדם", Credits = 4 };
                //Course courseDB = new Course { Id = 2, CourseName = "מסדי נתונים", Description = "SQL ותכנון רלציוני", Credits = 3 };
                //Course courseWeb = new Course { Id = 3, CourseName = "פיתוח אפליקציות רשת", Description = "ארכיטקטורת שכבות", Credits = 5 };

                //Lesson l1 = new Lesson { Id = 1, Student = studentOmer, Teacher = teacherDana, Course = courseOOP, Grade = 92, SemesterInAYear = fall2025 };
                //Lesson l2 = new Lesson { Id = 2, Student = studentOmer, Teacher = teacherDana, Course = courseDB, Grade = 84, SemesterInAYear = fall2025 };
                //Lesson l3 = new Lesson { Id = 3, Student = studentOmer, Teacher = teacherDana, Course = courseWeb, Grade = null, SemesterInAYear = winter2025 }; // טרם הוזן ציון
                //Lesson l4 = new Lesson { Id = 4, Student = studentNoa, Teacher = teacherDana, Course = courseOOP, Grade = 78, SemesterInAYear = fall2025 };

                //LessonsList allLessons = new LessonsList { l1, l2, l3, l4 };

                //// שיוך השיעורים לאוספים הפנימיים של הסטודנטים והמרצה (יחס 1:N)
                //studentOmer.LessonsList = allLessons.FilterByStudentId(studentOmer.Id);
                //studentNoa.LessonsList = allLessons.FilterByStudentId(studentNoa.Id);
                //teacherDana.LessonsList = allLessons.FilterByTeacherId(teacherDana.Id);

                //// =========================================================================
                //// שלב 4: יצירת משתמשי מערכת והדגמת פולימורפיזם ב-User.Person
                //// =========================================================================
                //UsersList users = new UsersList
                //{
                //new User { Id = 1, Username = "avi_admin", Role = rAdmin, Person = adminAvi, IsActive = true },
                //new User { Id = 2, Username = "dana_t", Role = rTeacher, Person = teacherDana, IsActive = true },
                //new User { Id = 3, Username = "omer_s", Role = rStudent, Person = studentOmer, IsActive = true },
                //new User { Id = 4, Username = "noa_s", Role = rStudent, Person = studentNoa, IsActive = false } // משתמש לא פעיל
                //};

                //Console.WriteLine("--- 1. הדגמת פולימורפיזם ושדות מחושבים על משתמשים פעילים ---");
                //UsersList activeUsers = users.FilterActiveUsers(); // שימוש ב-LINQ Where מתוך UsersList

                //foreach (User u in activeUsers)
                //{
                //    // גישה לתכונות המשותפות דרך הפולימורפיזם של מחלקת האב האבסטרקטית Person
                //    Console.Write($"שם משתמש: {u.Username} | שם מלא: {u.Person.FullName} | גיל: {u.Person.Age} | כתובת: {u.Person.FullAddress}");

                //    // זיהוי הטיפוס הקונקרטי בזמן ריצה בעזרת is
                //    if (u.Person is Admin adm)
                //    {
                //        Console.WriteLine($" -> [מנהל: {adm.Department}, ותק: {adm.ManagementYears} שנים]");
                //    }
                //    else if (u.Person is Teacher tch)
                //    {
                //        Console.WriteLine($" -> [מרצה: {tch.AcademicRank.RankName}, סטודנטים ייחודיים: {tch.TotalUniqueStudents}]");
                //    }
                //    else if (u.Person is Student std)
                //    {
                //        Console.WriteLine($" -> [סטודנט: {std.LearnToDegree.DegreeName}, ממוצע משוקלל: {std.WeightedAverage:F2}, נ\"ז: {std.TotalCredits}]");
                //    }
                //}

                //// =========================================================================
                //// שלב 5: הדגמת סינון ומיון באוספים (LINQ) ופעולת Action (ForEach)
                //// =========================================================================
                //Console.WriteLine("\n--- 2. סינון סטודנטים 'מן המניין' ומיון לפי שם מלא ---");
                //StudentsList activeStudents = allStudents.FilterByStatus(2).OrderByFullName();
                //activeStudents.ForEach(s =>
                //    Console.WriteLine($"סטודנט: {s.FullName} | תואר: {s.LearnToDegree.DegreeName} | קורסים שהושלמו: {s.FinishedCourses.Count}")
                //);

                //Console.WriteLine("\n--- 3. רשימת ציונים ממוינת מהגבוה לנמוך (כולל NULL בסוף) ---");
                //LessonsList sortedLessons = allLessons.OrderByGradeDescending();
                //sortedLessons.ForEach(l =>
                //    Console.WriteLine($"קורס: {l.Course.CourseName} | סטודנט: {l.Student.FullName} | סמסטר: {l.SemesterInAYear.FullSemesterDisplay} | ציון: {(l.Grade.HasValue ? l.Grade.ToString() : "טרם הוזן")} ({l.GradeStatus})")
                //);

                //Console.WriteLine("\n--- 4. הפעלת פקטור של 5 נקודות לכל השיעורים (הדגמת Action<Lesson>) ---");

                //allLessons.GiveBonus(5);
                //Console.WriteLine($"הממוצע המשוקלל החדש של {studentOmer.FullName} לאחר הפקטור: {studentOmer.WeightedAverage:F2}");
                //Console.WriteLine("\nלחץ על מקש כלשהו לסיום...");
                //Console.ReadKey();


                // הגדרת קידוד UTF-8 כדי שעברית תוצג כראוי בחלון ה-Console
                Console.OutputEncoding = Encoding.UTF8;
                PrintHeader("בדיקת שכבת ה-ViewModel (שלב האִחזור - Select) | פרויקט Campus");

                // =========================================================================
                // 1. בדיקת טבלאות עזר ו-Cache סטטי (CityDB)
                // =========================================================================
                PrintSection("1. טבלאות עזר ו-Cache בזיכרון (CityDB)");
                CityDB cityDB = new CityDB();
                CitiesList cities = cityDB.SelectAll();
                WriteHebrew($"נמצאו {cities.Count} ערים במערכת:");
                foreach (City c in cities)
                {
                    WriteHebrew($"  - [{c.Id}] {c.CityName}");
                }

                City city3 = CityDB.SelectById(3);
                WriteHebrew($"בדיקת SelectById(3) מתוך ה-Cache: {(city3 != null ? city3.CityName : "לא נמצא")}");

                // =========================================================================
                // 2. בדיקת שליפת סטודנטים (INNER JOIN, יחסי הכלה וטיפול ב-NULL)
                // =========================================================================
                PrintSection("2. שליפת כל הסטודנטים (StudentDB.SelectAll)");
                StudentDB studentDB = new StudentDB();
                StudentsList students = studentDB.SelectAll();
                WriteHebrew($"נמצאו {students.Count} סטודנטים:");
                foreach (Student s in students)
                {
                    string zipDisplay = string.IsNullOrEmpty(s.ZipCode) ? "ללא מיקוד (NULL)" : s.ZipCode;
                    WriteHebrew($"  - מזהה: {s.Id} | שם: {s.FirstName} {s.LastName} | עיר: {s.City?.CityName} | מיקוד: {zipDisplay}");
                    WriteHebrew($"    תואר: {s.LearnToDegree?.DegreeName} | סטטוס: {s.StudentStatus?.StatusName} | תאריך רישום: {s.RegistrationDate:dd/MM/yyyy}");
                }

                // בדיקת SelectByName
                PrintSection("2ב. בדיקת חיפוש סטודנט לפי שם (StudentDB.SelectByName)");
                StudentsList byName = studentDB.SelectByName("נועה", "גולן");
                WriteHebrew($"תוצאות חיפוש עבור 'נועה גולן': {byName.Count}");

                // =========================================================================
                // 3. בדיקת מרצים ומנהלי מערכת (TeacherDB & AdminDB)
                // =========================================================================
                PrintSection("3. שליפת מרצים ומנהלי מערכת (TeacherDB & AdminDB)");
                TeacherDB teacherDB = new TeacherDB();
                TeachersList teachers = teacherDB.SelectAll();
                foreach (Teacher t in teachers)
                {
                    WriteHebrew($"  [מרצה] {t.FirstName} {t.LastName} | דרגה אקדמית: {t.AcademicRank?.RankName} | תחילת העסקה: {t.HireDate:dd/MM/yyyy}");
                }

                AdminDB adminDB = new AdminDB();
                AdminsList admins = adminDB.SelectAll();
                foreach (Admin a in admins)
                {
                    WriteHebrew($"  [מנהל] {a.FirstName} {a.LastName} | מחלקה: {a.Department} | תאריך מינוי: {a.AppointmentDate:dd/MM/yyyy}");
                }

                // =========================================================================
                // 4. בדיקת משתמשים ופולימורפיזם של User.Person (UserDB)
                // =========================================================================
                PrintSection("4. בדיקת משתמשי מערכת ופולימורפיזם (UserDB)");
                UserDB userDB = new UserDB();
                UsersList users = userDB.SelectAll();
                foreach (User u in users)
                {
                    string actualType = u.Person != null ? u.Person.GetType().Name : "Unknown";
                    string fullName = u.Person != null ? $"{u.Person.FirstName} {u.Person.LastName}" : "ללא שיוך";
                    WriteHebrew($"  - משתמש: {u.Username} | תפקיד: {u.Role?.RoleName} | בעלים: {fullName} | טיפוס מחלקה: {actualType}");
                }

                // =========================================================================
                // 5. בדיקת שיעורים, ציונים (כולל NULL) וטעינת אוסף פנימי לסטודנט (LessonDB)
                // =========================================================================
                PrintSection("5. בדיקת שיעורים וטעינת LessonsList לסטודנט (LessonDB)");
                LessonDB lessonDB = new LessonDB();
                LessonsList allLessons = lessonDB.SelectAll();
                WriteHebrew($"סה\"כ רישומים ב-LessonTBL: {allLessons.Count}");
                foreach (Lesson l in allLessons)
                {
                    string gradeText = l.Grade.HasValue ? l.Grade.Value.ToString() : "טרם הוזן ציון (NULL)";
                    WriteHebrew($"  - קורס: {l.Course?.CourseName} | סטודנט: {l.Student?.FirstName} {l.Student?.LastName} | " +
                                $"מרצה: {l.Teacher?.FirstName} {l.Teacher?.LastName} | סמסטר: {l.SemesterInAYear?.Semester?.SemesterName} ({l.SemesterInAYear?.Year?.AcademicYearName}) | ציון: {gradeText}");
                }

                // טעינת האוסף הפנימי של עומר מזרחי (Id = 3)
                Student omer = studentDB.SelectById(3);
                if (omer != null)
                {
                    studentDB.LoadLessons(omer);
                    WriteHebrew($"\nהשיעורים של הסטודנט {omer.FirstName} {omer.LastName} (נטענו לתוך omer.LessonsList): {omer.LessonsList.Count} קורסים.");
                }

                PrintHeader("הבדיקה הסתיימה בהצלחה! לחץ על מקש כלשהו ליציאה...");
                Console.ReadKey();
            }

            // =========================================================================
            // פונקציות עזר להדפסת עברית תקינה בחלון Console הקלאסי (F5)
            // =========================================================================
            private static void WriteHebrew(string text)
            {
                string[] lines = text.Split('\n');
                foreach (string line in lines)
                {
                    // הופך רק רצפים בעברית ומותיר מילים באנגלית, מספרים וסימני פיסוק בכיוון תקין
                    string reversed = Regex.Replace(line, @"[\u0590-\u05FF][\u0590-\u05FF\s""'\-]*[\u0590-\u05FF]|[\u0590-\u05FF]",
                        m => new string(m.Value.Reverse().ToArray()));
                    Console.WriteLine(reversed);
                }
            }

            private static void PrintHeader(string title)
            {
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("\n======================================================================");
                WriteHebrew($"  {title}");
                Console.WriteLine("======================================================================");
                Console.ResetColor();
            }

            private static void PrintSection(string title)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                WriteHebrew($"\n--- {title} ---");
                Console.ResetColor();
            }
        }
    }
}