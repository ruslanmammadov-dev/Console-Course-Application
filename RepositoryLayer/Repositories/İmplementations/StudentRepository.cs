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
            var existStudent = GetById(s => s.Id == entity.Id);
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
            var student = GetById(s => s.Id == id);
            if (student != null) AppDbContext.Students.Remove(student);
        }

        public Student GetById(Predicate<Student> id)
        {
            return id != null ? AppDbContext.Students.Find(id) : null;
        }

        public List<Student> GetAll(Predicate<Student> id = null)
        {
            return id != null ? AppDbContext.Students.FindAll(id) : AppDbContext.Students;
        }
    }
}
