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
            Console.InputEncoding = Encoding.UTF8;

            CourseGroupController groupController = new CourseGroupController();

            Helper.WriteHeader("\n ___                                        _____               \n(  _`\\                                     (  _  )              \n| ( (_)   _    _   _  _ __   ___    __     | (_) | _ _    _ _   \n| |  _  /\'_`\\ ( ) ( )( \'__)/\',__) /\'__`\\   |  _  |( \'_`\\ ( \'_`\\ \n| (_( )( (_) )| (_) || |   \\__, \\(  ___/   | | | || (_) )| (_) )\n(____/\'`\\___/\'`\\___/\'(_)   (____/`\\____)   (_) (_)| ,__/\'| ,__/\'\n                                                  | |    | |    \n                                                  (_)    (_)    ");

            while (true)
            {
                Helper.WriteHeader("Qrup Menyusu");
                Console.WriteLine("1. Qrup Əməliyyatları");
                Console.WriteLine("2. Tələbə Əməliyyatları");
                Console.WriteLine("0. Proqramdan Çıx");

                Helper.WriteInfo("\nSeçiminizi edin: ");
                string mainChoice = Console.ReadLine();

                switch (mainChoice)
                {
                    case "1":
                        ShowGroupMenu(groupController);
                        break;
                    case "2":
                        Helper.WriteError("Tələbə menyusu hələ hazır deyil!");
                        break;
                    case "0":
                        Helper.WriteSuccess("Proqram bağlanır... Sağ olun!");
                        return;
                    default:
                        Helper.WriteError("Yanlış seçim! Yenidən cəhd edin.");
                        break;
                }
            }
        }

        static void ShowGroupMenu(CourseGroupController controller)
        {
            Console.Clear();
            while (true)
            {
                Helper.WriteHeader("\n ___                                        _____               \n(  _`\\                                     (  _  )              \n| ( (_)   _    _   _  _ __   ___    __     | (_) | _ _    _ _   \n| |  _  /\'_`\\ ( ) ( )( \'__)/\',__) /\'__`\\   |  _  |( \'_`\\ ( \'_`\\ \n| (_( )( (_) )| (_) || |   \\__, \\(  ___/   | | | || (_) )| (_) )\n(____/\'`\\___/\'`\\___/\'(_)   (____/`\\____)   (_) (_)| ,__/\'| ,__/\'\n                                                  | |    | |    \n                                                  (_)    (_)    ");

                Helper.WriteHeader("Qrup Menyusu");
                Console.WriteLine("1. Yeni Qrup Yarat");
                Console.WriteLine("2. Qrupları Listələ");
                Console.WriteLine("3. Qrupu Yenilə");
                Console.WriteLine("4. Qrupu Sil");
                Console.WriteLine("5. ID-yə görə axtarış");
                Console.WriteLine("6. Ada görə axtarış");
                Console.WriteLine("0. Əsas Menyuya Qayıt");

                Helper.WriteInfo("\nSeçiminizi edin: ");
                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        controller.Create();
                        break;
                    case "2":
                        controller.GetAll();
                        break;
                    case "3":
                        controller.Update();
                        break;
                    case "4":
                        controller.Delete();
                        break;
                    case "5":
                        controller.GetById();
                        break;
                    case "6":
                        controller.SearchByName();
                        break;
                    case "0":
                        Console.Clear();
                        Helper.WriteHeader("\n ___                                        _____               \n(  _`\\                                     (  _  )              \n| ( (_)   _    _   _  _ __   ___    __     | (_) | _ _    _ _   \n| |  _  /\'_`\\ ( ) ( )( \'__)/\',__) /\'__`\\   |  _  |( \'_`\\ ( \'_`\\ \n| (_( )( (_) )| (_) || |   \\__, \\(  ___/   | | | || (_) )| (_) )\n(____/\'`\\___/\'`\\___/\'(_)   (____/`\\____)   (_) (_)| ,__/\'| ,__/\'\n                                                  | |    | |    \n                                                  (_)    (_)    ");
                        return;
                    default:
                        Helper.WriteError("Yanlış seçim!");
                        break;
                }
            }
        }
    }
}
