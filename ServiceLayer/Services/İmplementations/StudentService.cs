using DomainLayer.Entities;
using RepositoryLayer.Repositories.İmplementations;
using ServiceLayer.Services.İnterfaces;
using System;
using System.Collections.Generic;

namespace ServiceLayer.Services.İmplementations
{
    public class StudentService : IStudentServices
    {
        private readonly StudentRepository _studentRepo;

        public StudentService()
        {
            _studentRepo = new StudentRepository();
        }

        public Student Create(Student student)
        {
            _studentRepo.Add(student);
            return student;
        }

        public void Delete(int id)
        {
            _studentRepo.Delete(id);
        }

        public List<Student> GetAll()
        {
            return _studentRepo.GetAll();
        }

        public List<Student> GetAllByAge(int age)
        {
            return _studentRepo.GetAll(s => s.Age == age);
        }

        public List<Student> GetAllByGroupId(int groupId)
        {
            return _studentRepo.GetAll(s => s.GroupId == groupId);
        }

        public Student GetById(int id)
        {
            return _studentRepo.GetById(s => s.Id == id);
        }

        public List<Student> SearchByNameOrSurname(string searchText)
        {
            return _studentRepo.GetAll(s =>
                s.Name.ToLower().Contains(searchText.ToLower()) ||
                s.Surname.ToLower().Contains(searchText.ToLower()));
        }

        public Student Update(int id, Student student)
        {
            student.Id = id;
            _studentRepo.Update(student);
            return student;
        }
    }
}