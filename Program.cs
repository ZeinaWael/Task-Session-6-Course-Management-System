using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_Task
{
    internal class Program
    {
        class Student
        {
            public string studentId { get; private set; }
            public string Name { get; private set; }
            public int Age { get; private set; }
            List<Course> cources = new List<Course>();


            public Student(string studentId, string name, int age, List<Course> cources)
            {
                this.studentId = studentId;
                this.Name = name;
                this.Age = age;
                this.cources = cources;
            }
            public bool Enroll(Course course)
            {
                cources.Add(course);
                return true;
            }

            public string PrintDetails()
            {
                return $"Name: {Name}\nAge: {Age}\nID: {studentId}";
            }
        }
        class Instructor
        {
            public Instructor(string instructorId, string instructorName, string specialization)
            {
                this.InstructorId = instructorId;
                this.InstructorName = instructorName;
                this.Specialization = specialization;
            }


            public string InstructorId { get; private set; }
            public string InstructorName { get; private set; }
            public string Specialization { get; set; }

            public string PrintDetails()
            {
                return $"Name: {InstructorName}\nID: {InstructorId}\nSpecialization: {Specialization}";
            }

        }
        class Course
        {
            public string CourseId { get; private set; }
            public string Title { get; private set; }
            public Instructor Instructor { get; private set; }

            public Course(string courceId, string title, Instructor instructor)
            {
                this.CourseId = courceId;
                this.Title = title;
                this.Instructor = instructor;
            }

            public string PrintDetails()
            {
                return $"Instructor: {Instructor.PrintDetails()}\nCourse ID: {CourseId}\nTitle: {Title}\n";
            }

        }
        class StudentManager
        {
            List<Student> students;
            List<Course> cources;
            List<Instructor> instructors;

            public StudentManager(List<Student> students,
                List<Course> cources, List<Instructor> instructors)
            {
                this.students = students;
                this.cources = cources;
                this.instructors = instructors;
            }
            public bool AddStudent(Student student)
            {
                students.Add(student);
                return true;
            }
            public bool AddCourse(Course course)
            {
                cources.Add(course);
                return true;
            }
            public bool AddInstructor(Instructor instructor)
            {
                instructors.Add(instructor);
                return true;
            }
            Student FindStudent(string studentId)
            {
                for (int i = 0; i < students.Count; i++)
                {
                    if (studentId == students[i].studentId)
                        return students[i];
                }
                return null;
            }
            public Instructor FindInstructor(string instructorId)
            {
                for (int i = 0; i < instructors.Count; i++)
                {
                    if (instructorId == instructors[i].InstructorId)
                        return instructors[i];
                }
                return null;
            }
            public bool EnrollStudentInCourse(string studentId, string courseId)
            {
                Student student = FindStudent(studentId);
                Course course = null;
                for (int i = 0; i < cources.Count; i++)
                {
                    if (cources[i].CourseId == courseId)
                    {
                        course = cources[i];
                        break;
                    }
                }
                if (student == null || course == null) return false;
                student.Enroll(course);
                return true;
            }

            public List<Student> GetAllStudents()
            {
                return students;
            }

            public List<Course> GetAllCourses()
            {
                return cources;
            }

            public List<Instructor> GetAllInstructors()
            {
                return instructors;
            }

            public Student FindStudentById(string studentId)
            {
                for (int i = 0; i < students.Count; i++)
                {
                    if (students[i].studentId == studentId) 
                        return students[i];
                }
                return null;
            }

            public Student FindStudentByName(string studentName)
            {  
                for (int i = 0; i < students.Count; i++)
                {
                    // This point was with a little help Chat gpt !!
                    // -> .Equals(studentName, StringComparison.OrdinalIgnoreCase)
                    if (students[i].Name.Equals(studentName, StringComparison.OrdinalIgnoreCase))
                        return students[i];
                }
                return null;
            }

            public Course FindCourseByTitle(string title)
            {
                for (int i = 0; i < cources.Count; i++)
                {
                    if (cources[i].Title.Equals(title, StringComparison.OrdinalIgnoreCase)) return cources[i];
                }
                return null;
            }

            public Course FindCourseById(string courseId)
            {
                for (int i = 0; i < cources.Count; i++)
                {
                    if (cources[i].CourseId == courseId) return cources[i];
                }
                return null;
            }
            
            public bool IsStudentEnrolledInCourse(string studentId, string courseId)
            {
                Student student = FindStudent(studentId);
                if (student == null) return false;

                for (int i = 0; i < studentCourses(student).Count; i++)
                {
                    if (studentCourses(student)[i].CourseId == courseId)
                        return true;
                }
                return false;
            } 
            private List<Course> studentCourses(Student s)
            {
                // This point was with a little help Chat gpt !! 
                var field = typeof(Student).GetField("cources");
                return (List<Course>)field.GetValue(s);
            }
             
            public string GetInstructorNameByCourseName(string courseTitle)
            {
                Course course = FindCourseByTitle(courseTitle);
                if (course == null || course.Instructor == null)
                    return "Course or Instructor not found!";
                return course.Instructor.InstructorName;
            }
        }

        
        public static void Menu()
        {
            Console.WriteLine("1. Add Student.");
            Console.WriteLine("2. Add Instructor.");
            Console.WriteLine("3. Add Course.");
            Console.WriteLine("4. Enroll Student in Course.");
            Console.WriteLine("5. Show All Students.");
            Console.WriteLine("6. Show All Cources.");
            Console.WriteLine("7. Show All Instructors.");
            Console.WriteLine("8. Find the Student by Id or Name.");
            Console.WriteLine("9. Find the Course by Id or Name.");
            Console.WriteLine("10. Check if the student enrolled in specific course.");
            Console.WriteLine("11. Return the instructor name by course name.");
            Console.WriteLine("12. Exit.");
        }
        static void Main(string[] args)
        {
            List<Student> students = new List<Student>();
            List<Course> courses = new List<Course>();
            List<Instructor> instructors = new List<Instructor>();

            StudentManager studentManager = new StudentManager(students, courses, instructors);

            do
            {
                Menu();

                Console.Write("Enter your choice:");
                int choice = int.Parse(Console.ReadLine());

                switch (choice)
                {
                    //1. Add Student.
                    case 1:
                        Console.Write("Enter your name:");
                        string stuName = Console.ReadLine();

                        //Console.Write("Enter your ID:");
                        string id = Guid.NewGuid().ToString().Substring(0, 7);

                        Console.Write("Enter your age:");
                        int age = int.Parse(Console.ReadLine());

                        Student st = new Student(id, stuName, age, new List<Course>());
                        studentManager.AddStudent(st);
                        Console.WriteLine();
                        Console.WriteLine("Student added successfully!");
                        Console.WriteLine();
                        break;

                    //2. Add Instructor.
                    case 2:
                        Console.Write("Enter instructor name:");
                        string insName = Console.ReadLine();

                        //Console.Write("Enter instructor ID:");
                        string insId = Guid.NewGuid().ToString().Substring(0, 7);

                        Console.Write("Enter instructor Specialization:");
                        string insSpec = Console.ReadLine();

                        Instructor ins = new Instructor(insId,insName,insSpec);
                        studentManager.AddInstructor(ins);
                        Console.WriteLine(ins.PrintDetails());

                        Console.WriteLine();
                        Console.WriteLine("Instructor added successfully!");
                        Console.WriteLine();
                        break;

                    //3. Add Course. 
                    case 3:
                        Console.Write("Enter the course ID:");
                        string couId = Console.ReadLine();
                        Console.WriteLine();

                        Console.Write("Enter the course title:");
                        string couTitle = Console.ReadLine();
                        Console.WriteLine();
                         
                        Console.Write("Enter the instructor ID");
                        string couInsId = Console.ReadLine();
                        Console.WriteLine();

                        Instructor findIns = studentManager.FindInstructor(couInsId);
                        if (findIns == null)
                        {
                            Console.WriteLine("Instructor not found!");
                            break;
                        }

                        Course course = new Course(couId, couTitle,findIns);
                        studentManager.AddCourse(course);
                        Console.WriteLine("Course Added Successfully");
                        break;

                    //4. Enroll Student in Course.
                    case 4:
                        if(students.Count == 0 || courses.Count == 0)
                        {
                            Console.WriteLine("There is no students or courses!!");
                            break;
                        }
                        
                        Console.Write("Enter student ID: ");
                        string stuId = Console.ReadLine();
                        Console.WriteLine();

                        Console.Write("Enter course ID: ");
                        string coId = Console.ReadLine();
                        Console.WriteLine();

                        bool enrolled = studentManager.EnrollStudentInCourse(stuId, coId);
                        if (enrolled) Console.WriteLine("Enrollment successful!");
                        else Console.WriteLine("Enrollment failed. Check IDs.");
                        break;

                    //5. Show All Students.
                    case 5:
                        List<Student> allStudents = studentManager.GetAllStudents();

                        if (allStudents.Count == 0)
                        {
                            Console.WriteLine("No students found!");
                            break;
                        }

                        Console.WriteLine("<-- All Students -->");
                        foreach (Student s in allStudents)
                        {
                            Console.WriteLine(s.PrintDetails());
                            Console.WriteLine("------------------------------");
                        }
                        break;

                    //6. Show All Cources.
                    case 6:
                        List<Course> allCources = studentManager.GetAllCourses();

                        if (allCources.Count == 0)
                        {
                            Console.WriteLine("No Cources available!");
                            break;
                        }
                        else
                        {
                            Console.WriteLine("<-- All Cources -->");
                            for (int i = 0; i < allCources.Count; i++)
                            {
                                Console.WriteLine(allCources[i].PrintDetails());
                                Console.WriteLine("------------------------------");
                            }
                        }
                        break;

                    //7. Show All Instructors.
                    case 7:
                        List<Instructor> allInstructors = studentManager.GetAllInstructors();

                        if (allInstructors.Count == 0)
                        {
                            Console.WriteLine("No instructors found!"); 
                            break;
                        }
                        else
                        {
                            Console.WriteLine("<-- All Instructors -->");
                            for (int i = 0; i < allInstructors.Count; i++)
                            {
                                Console.WriteLine(allInstructors[i].PrintDetails());
                                Console.WriteLine("------------------------------");
                            }
                        }
                        break;

                    //8. Find the Student by Id or Name.
                    case 8:
                        Console.WriteLine("Find by :");
                        Console.WriteLine("a) ID.\nb) Name.");
                        char option = Convert.ToChar(Console.ReadLine());
                        if (option == 'a')
                        {
                            Console.Write("Enter student ID: ");
                            string Id = Console.ReadLine();
                            Student findById = studentManager.FindStudentById(Id);

                            if (findById == null)
                                Console.WriteLine("Student not found.");
                            else
                                Console.WriteLine(findById.PrintDetails());
                        }
                        else if (option == 'b')
                        {
                            Console.Write("Enter student name: ");
                            string searchName = Console.ReadLine();

                            Student foundByName = studentManager.FindStudentByName(searchName);

                            if (foundByName == null)
                                Console.WriteLine("Student not found.");
                            else
                                Console.WriteLine(foundByName.PrintDetails());
                        }
                        else
                        {
                            Console.WriteLine("Invalid Option!");
                            break;
                        }
                        break;

                    //9. Find the Course by Id or Name.
                    case 9:
                        Console.WriteLine("Find by :");
                        Console.WriteLine("a) ID.\nb) Name.");
                        char option2 = Convert.ToChar(Console.ReadLine()); 

                        if (option2 == 'a')
                        {
                            Console.Write("Enter course ID: ");
                            string searchCourseId = Console.ReadLine();
                            Course foundCourse = studentManager.FindCourseById(searchCourseId);
                            if (foundCourse == null) Console.WriteLine("Course not found.");
                            else Console.WriteLine(foundCourse.PrintDetails());
                        }
                        else if (option2 == 'b')
                        {
                            Console.Write("Enter course title: ");
                            string searchCourseTitle = Console.ReadLine();
                            Course foundCourse = studentManager.FindCourseByTitle(searchCourseTitle);
                            if (foundCourse == null) Console.WriteLine("Course not found.");
                            else Console.WriteLine(foundCourse.PrintDetails());
                        }
                        else
                        {
                            Console.WriteLine("Invalid Option!");
                            break;
                        }
                        break;

                    // 10. Check if the student enrolled in specific course.
                    case 10:
                        Console.Write("Enter student ID: ");
                        string checkStuId = Console.ReadLine();
                        Console.Write("Enter course ID: ");
                        string checkCoId = Console.ReadLine();
                        bool isEnrolled = studentManager.IsStudentEnrolledInCourse(checkStuId, checkCoId);
                        if (isEnrolled)
                            Console.WriteLine("Student is enrolled in the course.");
                        else
                            Console.WriteLine("Student is not enrolled in the course.");
                        break; 

                    //11. Return the instructor name by course name.
                    case 11:
                        Console.Write("Enter course title: ");
                        string courseTitle = Console.ReadLine();
                        string instructorName = studentManager.GetInstructorNameByCourseName(courseTitle);
                        Console.WriteLine($"Instructor: {instructorName}");
                        break;

                    //Exit.
                    case 12:
                        return;

                    default:
                        Console.WriteLine("Invalid choice.\nTry again.");
                        break;
                }
            } while (true); 
        }
    }
}