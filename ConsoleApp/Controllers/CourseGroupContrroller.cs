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
            Helper.WriteHeader("Yeni Qrup Yarat");

            Helper.WriteInfo("Qrup adını daxil edin: ");
            string name = Console.ReadLine();

            Helper.WriteInfo("Müəllim adını daxil edin: ");
            string teacher = Console.ReadLine();

            Helper.WriteInfo("Otaq nömrəsini daxil edin: ");
            string room = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(name))
            {
                Helper.WriteError("Qrup adı boş ola bilməz!");
                return;
            }

            if (string.IsNullOrWhiteSpace(teacher))
            {
                Helper.WriteError("Müəllim adı boş ola bilməz!");
                return;
            }

            CourseGroup newGroup = new CourseGroup { Name = name, Teacher = teacher, Room = room };

            CourseGroup createdGroup = _groupService.Create(newGroup);

            if (createdGroup != null)
            {
                Helper.WriteSuccess($"Qrup uğurla yaradıldı! ID: {createdGroup.Id}");
            }
        }
    }
}
