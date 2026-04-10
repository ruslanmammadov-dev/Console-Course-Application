using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using ServiceLayer.Services.İnterfaces;
using ServiceLayer.Services.İmplementations;
using ConsoleApp.Helpers;
using DomainLayer.Entities;

namespace ConsoleApp.Controllers
{
    public class CourseGroupController
    {
        private readonly ICourseGroupServices _groupService;

        public CourseGroupController()
        {
            _groupService = new CourseGroupService();
        }

        public void Create()
        {
            Console.Clear();
            Helper.WriteHeader("\n ___                                        _____               \n(  _`\\                                     (  _  )              \n| ( (_)   _    _   _  _ __   ___    __     | (_) | _ _    _ _   \n| |  _  /\'_`\\ ( ) ( )( \'__)/\',__) /\'__`\\   |  _  |( \'_`\\ ( \'_`\\ \n| (_( )( (_) )| (_) || |   \\__, \\(  ___/   | | | || (_) )| (_) )\n(____/\'`\\___/\'`\\___/\'(_)   (____/`\\____)   (_) (_)| ,__/\'| ,__/\'\n                                                  | |    | |    \n                                                  (_)    (_)    ");

            Helper.WriteHeader("Yeni Qrup Yarat");

        EnterGroupName: Helper.WriteInfo("Qrup adını daxil edin: ");
            string name = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(name))
            {
                Helper.WriteError("Xəta: Qrup adı boş və ya ancaq boşluqdan ibarət ola bilməz!");
                goto EnterGroupName;
            }

        EnterTeacherName: Helper.WriteInfo("Müəllim adını daxil edin: ");
            string teacher = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(teacher))
            {
                Helper.WriteError("Xəta: Müəllim adı boş ola bilməz!");
                goto EnterTeacherName;
            }

        EnterRoom: Helper.WriteInfo("Otaq nömrəsini daxil edin: ");
            string roomInput = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(roomInput))
            {
                Helper.WriteError("Xəta: Otaq nömrəsi boş ola bilməz!");
                goto EnterRoom;
            }

            if (!int.TryParse(roomInput, out _)) 
            {
                Helper.WriteError("Xəta: Otaq nömrəsi yalnız rəqəmlərdən ibarət olmalıdır!");
                goto EnterRoom;
            }

            CourseGroup newGroup = new CourseGroup { Name = name.Trim(), Teacher = teacher.Trim(), Room = roomInput.Trim() };

            CourseGroup createdGroup = _groupService.Create(newGroup);

            if (createdGroup != null)
            {
                Helper.WriteSuccess($"Qrup uğurla yaradıldı! [ ID: {createdGroup.Id} | Name: {createdGroup.Name} | Teacher: {createdGroup.Teacher} | Room: {createdGroup.Room}]");
            }
            else
            {
                Helper.WriteError("Xəta: Qrup yaradılarkən problem baş verdi.");
            }

            Console.WriteLine("\nDavam etmək üçün hər hansı bir düyməyə basın...");
            Console.ReadKey();
            Console.Clear();
        }

        public void GetById()
        {
            Console.Clear();
            Helper.WriteHeader("\n ___                                        _____               \n(  _`\\                                     (  _  )              \n| ( (_)   _    _   _  _ __   ___    __     | (_) | _ _    _ _   \n| |  _  /\'_`\\ ( ) ( )( \'__)/\',__) /\'__`\\   |  _  |( \'_`\\ ( \'_`\\ \n| (_( )( (_) )| (_) || |   \\__, \\(  ___/   | | | || (_) )| (_) )\n(____/\'`\\___/\'`\\___/\'(_)   (____/`\\____)   (_) (_)| ,__/\'| ,__/\'\n                                                  | |    | |    \n                                                  (_)    (_)    ");

            Helper.WriteHeader("Qrupları Listələ");

            EnterId : Helper.WriteInfo("Qrupun id-ni daxil edin: ");
            string groupId = Console.ReadLine();

            int id;

            bool isGroupId = int.TryParse(groupId, out id);

            if (string.IsNullOrWhiteSpace(groupId))
            {
                Helper.WriteError("Qrup id-si boş ola bilməz!");
                goto EnterId;
            }
            if (isGroupId) 
            {
                CourseGroup group = _groupService.GetById(id);

                if (group != null) 
                {
                    Helper.WriteSuccess($"[ ID: {group.Id} | Name: {group.Name} | Teacher: {group.Teacher} | Room: {group.Room}]");

                    Console.WriteLine("Davam etmək üçün hər hansı bir düyməyə basın...");
                    Console.ReadKey();
                    Console.Clear();
                }
                else
                {
                    Helper.WriteError("Qrup tapılmadı!");

                    Console.WriteLine("Davam etmək üçün hər hansı bir düyməyə basın...");
                    Console.ReadKey();
                    Console.Clear();
                }
            }
        }

        public void Delete()
        {
            Console.Clear();
            Helper.WriteHeader("\n ___                                        _____               \n(  _`\\                                     (  _  )              \n| ( (_)   _    _   _  _ __   ___    __     | (_) | _ _    _ _   \n| |  _  /\'_`\\ ( ) ( )( \'__)/\',__) /\'__`\\   |  _  |( \'_`\\ ( \'_`\\ \n| (_( )( (_) )| (_) || |   \\__, \\(  ___/   | | | || (_) )| (_) )\n(____/\'`\\___/\'`\\___/\'(_)   (____/`\\____)   (_) (_)| ,__/\'| ,__/\'\n                                                  | |    | |    \n                                                  (_)    (_)    ");

            Helper.WriteHeader("Qrup Sil");

            EnterId: Helper.WriteInfo("Silmək istədiyiniz qrupun ID-sini daxil edin: ");
            string input = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(input))
            {
                Helper.WriteError("Xəta: ID sahəsi boş buraxıla bilməz!");
                goto EnterId;
            }

            if (!int.TryParse(input, out int id))
            {
                Helper.WriteError("Xəta: Daxil etdiyiniz '" + input + "' rəqəm deyil. ID yalnız rəqəmlərdən ibarət olmalıdır!");
                goto EnterId;
            }

            var group = _groupService.GetById(id);
            if (group == null)
            {
                Helper.WriteError($"Xəta: {id} nömrəli qrup sistemdə tapılmadı!");
            }
            else
            {
                _groupService.Delete(id);
                Helper.WriteSuccess($"Uğurlu: {group.Name} qrupu sistemdən silindi.");
            }

            Helper.WriteInfo("\nDavam etmək üçün düyməyə basın...");
            Console.ReadKey();
            Console.Clear();
        }

        public void SearchByName()
        {
            Console.Clear();
            Helper.WriteHeader("\n ___                                        _____               \n(  _`\\                                     (  _  )              \n| ( (_)   _    _   _  _ __   ___    __     | (_) | _ _    _ _   \n| |  _  /\'_`\\ ( ) ( )( \'__)/\',__) /\'__`\\   |  _  |( \'_`\\ ( \'_`\\ \n| (_( )( (_) )| (_) || |   \\__, \\(  ___/   | | | || (_) )| (_) )\n(____/\'`\\___/\'`\\___/\'(_)   (____/`\\____)   (_) (_)| ,__/\'| ,__/\'\n                                                  | |    | |    \n                                                  (_)    (_)    ");

            Helper.WriteHeader("Ada görə axtarış");

            EnterName: Helper.WriteInfo("Axtarılacaq adı daxil edin: ");
            string search = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(search))
            {
                Helper.WriteError("Axtarış mətni boş ola bilməz!");
                goto EnterName;
            }

            var results = _groupService.SearchByName(search);
            if (results.Count == 0)
            {
                Helper.WriteError("Uyğun nəticə tapılmadı.");
            }
            else
            {
                results.ForEach(g => Helper.WriteSuccess($"ID: {g.Id} | Ad: {g.Name}"));
            }

            Console.ReadKey();
            Console.Clear();
        }

        public void GetAllByRoom()
        {
            Console.Clear();
            Helper.WriteHeader("\n ___                                        _____               \n(  _`\\                                     (  _  )              \n| ( (_)   _    _   _  _ __   ___    __     | (_) | _ _    _ _   \n| |  _  /\'_`\\ ( ) ( )( \'__)/\',__) /\'__`\\   |  _  |( \'_`\\ ( \'_`\\ \n| (_( )( (_) )| (_) || |   \\__, \\(  ___/   | | | || (_) )| (_) )\n(____/\'`\\___/\'`\\___/\'(_)   (____/`\\____)   (_) (_)| ,__/\'| ,__/\'\n                                                  | |    | |    \n                                                  (_)    (_)    ");

            Helper.WriteHeader("Otağa Görə Qrupları Filtrlə");

            EnterRoom: Helper.WriteInfo("Otaq nömrəsini daxil edin: ");
            string room = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(room))
            {
                Helper.WriteError("Otaq nömrəsi boş ola bilməz!");
                goto EnterRoom;
            }

            var groups = _groupService.GetAllByRoom(room);

            if (groups.Count == 0)
            {
                Helper.WriteError($"'{room}' otağında heç bir qrup tapılmadı.");
            }
            else
            {
                foreach (var item in groups)
                {
                    Helper.WriteSuccess($"[ ID: {item.Id} | Ad: {item.Name} | Müəllim: {item.Teacher} | Otaq: {item.Room} ]");
                }
            }

            Helper.WriteInfo("\nDavam etmək üçün hər hansı bir düyməyə basın...");
            Console.ReadKey();
            Console.Clear();
        }

        public void GetAllByTeacher()
        {
            Console.Clear();
            Helper.WriteHeader("\n ___                                        _____               \n(  _`\\                                     (  _  )              \n| ( (_)   _    _   _  _ __   ___    __     | (_) | _ _    _ _   \n| |  _  /\'_`\\ ( ) ( )( \'__)/\',__) /\'__`\\   |  _  |( \'_`\\ ( \'_`\\ \n| (_( )( (_) )| (_) || |   \\__, \\(  ___/   | | | || (_) )| (_) )\n(____/\'`\\___/\'`\\___/\'(_)   (____/`\\____)   (_) (_)| ,__/\'| ,__/\'\n                                                  | |    | |    \n                                                  (_)    (_)    ");

            Helper.WriteHeader("Müəllimə Görə Qrupları Filtrlə");

            EnterTeacher: Helper.WriteInfo("Müəllim adını daxil edin: ");
            string teacher = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(teacher))
            {
                Helper.WriteError("Müəllim adı boş ola bilməz!");
                goto EnterTeacher;
            }

            var groups = _groupService.GetAllByTeacher(teacher);

            if (groups.Count == 0)
            {
                Helper.WriteError($"'{teacher}' adlı müəllimin heç bir qrupu yoxdur.");
            }
            else
            {
                foreach (var item in groups)
                {
                    Helper.WriteSuccess($"[ ID: {item.Id} | Ad: {item.Name} | Müəllim: {item.Teacher} | Otaq: {item.Room} ]");
                }
            }

            Helper.WriteInfo("\nDavam etmək üçün hər hansı bir düyməyə basın...");
            Console.ReadKey();
            Console.Clear();
        }

        public void GetAll()
        {
            Console.Clear();
            Helper.WriteHeader("\n ___                                        _____               \n(  _`\\                                     (  _  )              \n| ( (_)   _    _   _  _ __   ___    __     | (_) | _ _    _ _   \n| |  _  /\'_`\\ ( ) ( )( \'__)/\',__) /\'__`\\   |  _  |( \'_`\\ ( \'_`\\ \n| (_( )( (_) )| (_) || |   \\__, \\(  ___/   | | | || (_) )| (_) )\n(____/\'`\\___/\'`\\___/\'(_)   (____/`\\____)   (_) (_)| ,__/\'| ,__/\'\n                                                  | |    | |    \n                                                  (_)    (_)    ");

            Helper.WriteHeader("Bütün Qrupların Siyahısı");

            var groups = _groupService.GetAll();

            if (groups.Count == 0)
            {
                Helper.WriteError("Sistemdə hər hansı bir qrup mövcud deyil.");
            }
            else
            {
                foreach (var item in groups)
                {
                    Helper.WriteSuccess($"[ ID: {item.Id} | Ad: {item.Name} | Müəllim: {item.Teacher} | Otaq: {item.Room} ]");
                }
            }

            Helper.WriteInfo("\nMenyuya qayıtmaq üçün bir düyməyə basın...");
            Console.ReadKey();
            Console.Clear();
        }

        public void Update()
        {
            Console.Clear();
            Helper.WriteHeader("\n ___                                        _____               \n(  _`\\                                     (  _  )              \n| ( (_)   _    _   _  _ __   ___    __     | (_) | _ _    _ _   \n| |  _  /\'_`\\ ( ) ( )( \'__)/\',__) /\'__`\\   |  _  |( \'_`\\ ( \'_`\\ \n| (_( )( (_) )| (_) || |   \\__, \\(  ___/   | | | || (_) )| (_) )\n(____/\'`\\___/\'`\\___/\'(_)   (____/`\\____)   (_) (_)| ,__/\'| ,__/\'\n                                                  | |    | |    \n                                                  (_)    (_)    ");

            Helper.WriteHeader("Qrup Məlumatlarını Yenilə");

            EnterId: Helper.WriteInfo("Yenilənəcək qrupun ID-sini daxil edin: ");
            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Helper.WriteError("Xəta: ID rəqəm olmalıdır!");
                goto EnterId;
            }

            var existGroup = _groupService.GetById(id);
            if (existGroup == null)
            {
                Helper.WriteError("Qrup tapılmadı!");
            }
            else
            {
                Helper.WriteInfo($"Yeni ad (Köhnə: {existGroup.Name}): ");
                string name = Console.ReadLine();

                Helper.WriteInfo($"Yeni müəllim (Köhnə: {existGroup.Teacher}): ");
                string teacher = Console.ReadLine();

                Helper.WriteInfo($"Yeni otaq (Köhnə: {existGroup.Room}): ");
                string room = Console.ReadLine();

                CourseGroup updatedData = new CourseGroup
                {
                    Name = string.IsNullOrWhiteSpace(name) ? existGroup.Name : name,
                    Teacher = string.IsNullOrWhiteSpace(teacher) ? existGroup.Teacher : teacher,
                    Room = string.IsNullOrWhiteSpace(room) ? existGroup.Room : room
                };

                _groupService.Update(id, updatedData);
                Helper.WriteSuccess("Məlumatlar yeniləndi!");
            }

            Console.ReadKey();
            Console.Clear();
        }






    }
}
