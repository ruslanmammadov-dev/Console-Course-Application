using System;
using System.Collections.Generic;
using System.Linq;
using ServiceLayer.Services.İnterfaces;
using ServiceLayer.Services.İmplementations;
using ConsoleApp.Helpers;
using DomainLayer.Entities;

namespace ConsoleApp.Controllers
{
    public class StudentController
    {
        private readonly IStudentServices _studentService;
        private readonly ICourseGroupServices _groupService;

        public StudentController()
        {
            _studentService = new StudentService();
            _groupService = new CourseGroupService();
        }

        public void Create()
        {
            Console.Clear();
            Helper.WriteHeader("\n ___                                        _____                \n(  _`\\                                     (  _  )               \n| ( (_)   _    _   _  _ __   ___    __      | (_) | _ _    _ _   \n| |  _  /'_`\\ ( ) ( )( '__)/',__) /'__`\\   |  _  |( '_`\\ ( '_`\\ \n| (_( )( (_) )| (_) || |   \\__, \\(  ___/   | | | || (_) )| (_) )\n(____/'`\\___/'`\\___/'(_)   (____/`\\____)   (_) (_)| ,__/'| ,__/'\n                                                  | |     | |    \n                                                  (_)     (_)    ");

            Helper.WriteHeader("Yeni Tələbə Yarat");

        EnterName: Helper.WriteInfo("Tələbənin adını daxil edin: ");
            string name = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(name))
            {
                Helper.WriteError("Xəta: Ad boş ola bilməz!");
                goto EnterName;
            }
            if (name.Any(char.IsDigit))
            {
                Helper.WriteError("Xəta: Ad daxilində rəqəm ola bilməz!");
                goto EnterName;
            }

        EnterSurname: Helper.WriteInfo("Tələbənin soyadını daxil edin: ");
            string surname = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(surname))
            {
                Helper.WriteError("Xəta: Soyad boş ola bilməz!");
                goto EnterSurname;
            }
            if (surname.Any(char.IsDigit))
            {
                Helper.WriteError("Xəta: Soyad daxilində rəqəm ola bilməz!");
                goto EnterSurname;
            }

        EnterAge: Helper.WriteInfo("Tələbənin yaşını daxil edin: ");
            if (!int.TryParse(Console.ReadLine(), out int age) || age < 0 || age > 100)
            {
                Helper.WriteError("Xəta: Yaş düzgün formatda deyil (0-100 arası rəqəm olmalıdır)!");
                goto EnterAge;
            }

        EnterGroupId: Helper.WriteInfo("Qrup ID-sini daxil edin: ");
            if (!int.TryParse(Console.ReadLine(), out int groupId))
            {
                Helper.WriteError("Xəta: Qrup ID rəqəm olmalıdır!");
                goto EnterGroupId;
            }

            var group = _groupService.GetById(groupId);
            if (group == null)
            {
                Helper.WriteError($"Xəta: {groupId} ID-li qrup tapılmadı!");
                goto EnterGroupId;
            }

            Student newStudent = new Student
            {
                Name = name.Trim(),
                Surname = surname.Trim(),
                Age = age,
                GroupId = groupId
            };

            _studentService.Create(newStudent);
            Helper.WriteSuccess($"Tələbə uğurla yaradıldı! [ ID: {newStudent.Id} | Ad: {newStudent.Name} | Soyad: {newStudent.Surname} | Qrup: {group.Name} ]");

            Console.WriteLine("\nDavam etmək üçün hər hansı bir düyməyə basın...");
            Console.ReadKey();
            Console.Clear();
        }

        public void GetAll()
        {
            Console.Clear();
            Helper.WriteHeader("\n ___                                        _____                \n(  _`\\                                     (  _  )               \n| ( (_)   _    _   _  _ __   ___    __      | (_) | _ _    _ _   \n| |  _  /'_`\\ ( ) ( )( '__)/',__) /'__`\\   |  _  |( '_`\\ ( '_`\\ \n| (_( )( (_) )| (_) || |   \\__, \\(  ___/   | | | || (_) )| (_) )\n(____/'`\\___/'`\\___/'(_)   (____/`\\____)   (_) (_)| ,__/'| ,__/'\n                                                  | |     | |    \n                                                  (_)     (_)    ");

            Helper.WriteHeader("Bütün Tələbələrin Siyahısı");

            var students = _studentService.GetAll();
            if (students.Count == 0)
            {
                Helper.WriteError("Sistemdə hər hansı bir tələbə mövcud deyil.");
            }
            else
            {
                foreach (var item in students)
                {
                    Helper.WriteSuccess($"[ ID: {item.Id} | Ad: {item.Name} | Soyad: {item.Surname} | Yaş: {item.Age} | Qrup ID: {item.GroupId} ]");
                }
            }

            Helper.WriteInfo("\nMenyuya qayıtmaq üçün bir düyməyə basın...");
            Console.ReadKey();
            Console.Clear();
        }

        public void Update()
        {
            Console.Clear();
            Helper.WriteHeader("\n ___                                        _____                \n(  _`\\                                     (  _  )               \n| ( (_)   _    _   _  _ __   ___    __      | (_) | _ _    _ _   \n| |  _  /'_`\\ ( ) ( )( '__)/',__) /'__`\\   |  _  |( '_`\\ ( '_`\\ \n| (_( )( (_) )| (_) || |   \\__, \\(  ___/   | | | || (_) )| (_) )\n(____/'`\\___/'`\\___/'(_)   (____/`\\____)   (_) (_)| ,__/'| ,__/'\n                                                  | |     | |    \n                                                  (_)     (_)    ");

            Helper.WriteHeader("Tələbə Məlumatlarını Yenilə");

        EnterId: Helper.WriteInfo("Yenilənəcək tələbənin ID-sini daxil edin: ");
            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Helper.WriteError("Xəta: ID rəqəm olmalıdır!");
                goto EnterId;
            }

            var existStudent = _studentService.GetById(id);
            if (existStudent == null)
            {
                Helper.WriteError("Xəta: Tələbə tapılmadı!");
            }
            else
            {
            EnterNewName: Helper.WriteInfo($"Yeni ad (Köhnə: {existStudent.Name}): ");
                string name = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(name) && name.Any(char.IsDigit))
                {
                    Helper.WriteError("Xəta: Ad rəqəm ehtiva edə bilməz!");
                    goto EnterNewName;
                }

            EnterNewSurname: Helper.WriteInfo($"Yeni soyad (Köhnə: {existStudent.Surname}): ");
                string surname = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(surname) && surname.Any(char.IsDigit))
                {
                    Helper.WriteError("Xəta: Soyad rəqəm ehtiva edə bilməz!");
                    goto EnterNewSurname;
                }

            EnterNewAge: Helper.WriteInfo($"Yeni yaş (Köhnə: {existStudent.Age}): ");
                string ageInput = Console.ReadLine();
                int age = existStudent.Age;
                if (!string.IsNullOrWhiteSpace(ageInput))
                {
                    if (!int.TryParse(ageInput, out age) || age < 0)
                    {
                        Helper.WriteError("Xəta: Yaş düzgün rəqəm olmalıdır!");
                        goto EnterNewAge;
                    }
                }

                Student updatedData = new Student
                {
                    Name = string.IsNullOrWhiteSpace(name) ? existStudent.Name : name.Trim(),
                    Surname = string.IsNullOrWhiteSpace(surname) ? existStudent.Surname : surname.Trim(),
                    Age = age,
                    GroupId = existStudent.GroupId
                };

                _studentService.Update(id, updatedData);
                Helper.WriteSuccess("Məlumatlar uğurla yeniləndi!");
            }

            Console.ReadKey();
            Console.Clear();
        }

        public void GetById()
        {
            Console.Clear();
            Helper.WriteHeader("\n ___                                        _____                \n(  _`\\                                     (  _  )               \n| ( (_)   _    _   _  _ __   ___    __      | (_) | _ _    _ _   \n| |  _  /'_`\\ ( ) ( )( '__)/',__) /'__`\\   |  _  |( '_`\\ ( '_`\\ \n| (_( )( (_) )| (_) || |   \\__, \\(  ___/   | | | || (_) )| (_) )\n(____/'`\\___/'`\\___/'(_)   (____/`\\____)   (_) (_)| ,__/'| ,__/'\n                                                  | |     | |    \n                                                  (_)     (_)    ");

            Helper.WriteHeader("ID-yə görə Axtarış");

        EnterId: Helper.WriteInfo("Tələbə ID-sini daxil edin: ");
            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Helper.WriteError("Xəta: ID rəqəm olmalıdır!");
                goto EnterId;
            }

            var student = _studentService.GetById(id);
            if (student != null)
            {
                Helper.WriteSuccess($"[ ID: {student.Id} | Ad: {student.Name} | Soyad: {student.Surname} | Yaş: {student.Age} ]");
            }
            else
            {
                Helper.WriteError("Xəta: Tələbə tapılmadı.");
            }

            Console.ReadKey();
            Console.Clear();
        }

        public void Delete()
        {
            Console.Clear();
            Helper.WriteHeader("\n ___                                        _____                \n(  _`\\                                     (  _  )               \n| ( (_)   _    _   _  _ __   ___    __      | (_) | _ _    _ _   \n| |  _  /'_`\\ ( ) ( )( '__)/',__) /'__`\\   |  _  |( '_`\\ ( '_`\\ \n| (_( )( (_) )| (_) || |   \\__, \\(  ___/   | | | || (_) )| (_) )\n(____/'`\\___/'`\\___/'(_)   (____/`\\____)   (_) (_)| ,__/'| ,__/'\n                                                  | |     | |    \n                                                  (_)     (_)    ");

            Helper.WriteHeader("Tələbə Sil");

        EnterId: Helper.WriteInfo("Silinəcək tələbənin ID-sini daxil edin: ");
            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Helper.WriteError("Xəta: ID rəqəm olmalıdır!");
                goto EnterId;
            }

            var student = _studentService.GetById(id);
            if (student == null)
            {
                Helper.WriteError("Xəta: Tələbə tapılmadı.");
            }
            else
            {
                _studentService.Delete(id);
                Helper.WriteSuccess($"Uğurlu: {student.Name} {student.Surname} silindi.");
            }

            Console.ReadKey();
            Console.Clear();
        }

        public void SearchByNameOrSurname()
        {
            Console.Clear();
            Helper.WriteHeader("\n ___                                        _____                \n(  _`\\                                     (  _  )               \n| ( (_)   _    _   _  _ __   ___    __      | (_) | _ _    _ _   \n| |  _  /'_`\\ ( ) ( )( '__)/',__) /'__`\\   |  _  |( '_`\\ ( '_`\\ \n| (_( )( (_) )| (_) || |   \\__, \\(  ___/   | | | || (_) )| (_) )\n(____/'`\\___/'`\\___/'(_)   (____/`\\____)   (_) (_)| ,__/'| ,__/'\n                                                  | |     | |    \n                                                  (_)     (_)    ");

            Helper.WriteHeader("Ada və ya Soyada görə Axtarış");

        EnterSearch: Helper.WriteInfo("Axtarış mətni: ");
            string search = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(search))
            {
                Helper.WriteError("Axtarış mətni boş ola bilməz!");
                goto EnterSearch;
            }

            var results = _studentService.SearchByNameOrSurname(search);
            if (results.Count == 0)
            {
                Helper.WriteError("Nəticə tapılmadı.");
            }
            else
            {
                foreach (var s in results)
                {
                    Helper.WriteSuccess($"ID: {s.Id} | {s.Name} {s.Surname}");
                }
            }

            Console.ReadKey();
            Console.Clear();
        }
    }
}