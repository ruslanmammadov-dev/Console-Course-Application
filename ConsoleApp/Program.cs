using System.Text;
using ConsoleApp.Controllers;
using ConsoleApp.Helpers;

namespace ConsoleApp
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            CourseGroupController groupController = new CourseGroupController();
            StudentController studentController = new StudentController();

            string[] mainOptions = { "Qrup Əməliyyatları", "Tələbə Əməliyyatları", "Proqramdan Çıx" };

            while (true)
            {
                int selectedIndex = ShowMenu("ANA MENYU", mainOptions);

                switch (selectedIndex)
                {
                    case 0:
                        ShowGroupMenu(groupController);
                        break;
                    case 1:
                        ShowStudentMenu(studentController);
                        break;
                    case 2:
                        Helper.WriteSuccess("Proqram bağlanır... Sağ olun!");
                        return;
                }
            }
        }

        static void ShowGroupMenu(CourseGroupController controller)
        {
            string[] groupOptions = {
                "Yeni Qrup Yarat",
                "Qrupları Listələ",
                "Qrupu Yenilə",
                "Qrupu Sil",
                "ID-yə görə axtarış",
                "Ada görə axtarış",
                "Müəllimə görə axtarış",
                "Otağa görə axtarış",
                "Əsas Menyuya Qayıt"
            };

            while (true)
            {
                int selectedIndex = ShowMenu("QRUP MENYUSU", groupOptions);

                switch (selectedIndex)
                {
                    case 0: controller.Create(); break;
                    case 1: controller.GetAll(); break;
                    case 2: controller.Update(); break;
                    case 3: controller.Delete(); break;
                    case 4: controller.GetById(); break;
                    case 5: controller.SearchByName(); break;
                    case 6: controller.GetAllByTeacher(); break;
                    case 7: controller.GetAllByRoom(); break;
                    case 8: return;
                }
            }
        }

        static void ShowStudentMenu(StudentController controller)
        {
            string[] studentOptions = {
                "Yeni Tələbə Yarat",
                "Tələbələri Listələ",
                "Tələbəni Yenilə",
                "Tələbəni Sil",
                "ID-yə görə axtarış",
                "Ad/Soyada görə axtarış",
                "Əsas Menyuya Qayıt"
            };

            while (true)
            {
                int selectedIndex = ShowMenu("TƏLƏBƏ MENYUSU", studentOptions);

                switch (selectedIndex)
                {
                    case 0: controller.Create(); break;
                    case 1: controller.GetAll(); break;
                    case 2: controller.Update(); break;
                    case 3: controller.Delete(); break;
                    case 4: controller.GetById(); break;
                    case 5: controller.SearchByNameOrSurname(); break;
                    case 6: return;
                }
            }
        }

        static int ShowMenu(string title, string[] options)
        {
            int selectedIndex = 0;
            ConsoleKey keyPressed;

            do
            {
                Console.Clear();
                Helper.WriteHeader("\n ___                                        _____                \n(  _`\\                                     (  _  )               \n| ( (_)   _    _   _  _ __   ___    __      | (_) | _ _    _ _   \n| |  _  /'_`\\ ( ) ( )( '__)/',__) /'__`\\   |  _  |( '_`\\ ( '_`\\ \n| (_( )( (_) )| (_) || |   \\__, \\(  ___/   | | | || (_) )| (_) )\n(____/'`\\___/'`\\___/'(_)   (____/`\\____)   (_) (_)| ,__/'| ,__/'\n                                                  | |     | |    \n                                                  (_)     (_)    ");

                Helper.WriteHeader(title);

                for (int i = 0; i < options.Length; i++)
                {
                    if (i == selectedIndex)
                    {
                        Console.ForegroundColor = ConsoleColor.Cyan;
                        Console.WriteLine($" -> {options[i]} <-");
                        Console.ResetColor();
                    }
                    else
                    {
                        Console.WriteLine($"    {options[i]}  ");
                    }
                }

                ConsoleKeyInfo keyInfo = Console.ReadKey(true);
                keyPressed = keyInfo.Key;

                if (keyPressed == ConsoleKey.UpArrow)
                {
                    selectedIndex = (selectedIndex == 0) ? options.Length - 1 : selectedIndex - 1;
                }
                else if (keyPressed == ConsoleKey.DownArrow)
                {
                    selectedIndex = (selectedIndex == options.Length - 1) ? 0 : selectedIndex + 1;
                }

            } while (keyPressed != ConsoleKey.Enter);

            return selectedIndex;
        }
    }
}