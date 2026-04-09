using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using DomainLayer.Entities;

namespace ServiceLayer.Services.İnterfaces
{
    public interface ICourseGroupServices
    {
        CourseGroup Create(CourseGroup group);
        CourseGroup Update(int id, CourseGroup group);
        CourseGroup GetById(int id);
        void Delete(int id);
        List<CourseGroup> GetAllByTeacher(string teacher);
        List<CourseGroup> GetAllByRoom(string room);
        List<CourseGroup> GetAll();
        List<CourseGroup> SearchByName(string name);
    }
}
