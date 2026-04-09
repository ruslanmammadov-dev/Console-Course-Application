using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DomainLayer.Entities;

namespace ServiceLayer.Services.İnterfaces
{
    public interface IStudentServices
    {
        Student Create(Student student);
        Student Update(int id, Student student);
        Student GetById(int id);
        void Delete(int id);
        List<Student> GetAllByAge(int age);
        List<Student> GetAllByGroupId(int groupId);
        List<Student> SearchByNameOrSurname(string searchText);
        List<Student> GetAll();
    }
}
