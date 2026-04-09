using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DomainLayer.Entities;
using RepositoryLayer.Data;
using RepositoryLayer.Repositories.İnterfaces;

namespace RepositoryLayer.Repositories.İmplementations
{
    public class StudentRepository : IRepository<Student>
    {
        private static int _id;

        public void Add(Student entity)
        {
            entity.Id = ++_id;
            AppDbContext.Students.Add(entity);
        }

        public void Update(Student entity)
        {
            var existStudent = GetById(entity.Id);
            if (existStudent != null)
            {
                existStudent.Name = entity.Name;
                existStudent.Surname = entity.Surname;
                existStudent.Age = entity.Age;
                existStudent.GroupId = entity.GroupId;
            }
        }

        public void Delete(int id)
        {
            var student = GetById(id);
            if (student != null) AppDbContext.Students.Remove(student);
        }

        public Student GetById(int id)
        {
            return AppDbContext.Students.FirstOrDefault(s => s.Id == id);
        }

        public List<Student> GetAll()
        {
            return AppDbContext.Students;
        }
    }
}
