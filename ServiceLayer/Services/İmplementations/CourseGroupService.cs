using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DomainLayer.Entities;
using RepositoryLayer.Repositories.İnterfaces;
using RepositoryLayer.Repositories.İmplementations;
using ServiceLayer.Services.İnterfaces;
using System.Text.RegularExpressions;


namespace ServiceLayer.Services.İmplementations
{
    public class CourseGroupService : ICourseGroupServices
    {
        private readonly StudentRepository _studentRepo;
        private CourseGroupRepository _groupRepo;

        public CourseGroupService()
        {
            _studentRepo = new StudentRepository();
            _groupRepo = new CourseGroupRepository();
        }
        public CourseGroup Create(CourseGroup group)
        {
            _groupRepo.Add(group);

            return group;
        }

        public void Delete(int id)
        {
            _groupRepo.Delete(id);  
        }

        public List<CourseGroup> GetAll()
        {
            return _groupRepo.GetAll();
        }

        public List<CourseGroup> GetAllByRoom(string room)
        {
            return _groupRepo.GetAll(g => g.Room.ToLower() == room.ToLower());
        }

        public List<CourseGroup> GetAllByTeacher(string teacher)
        {
            return _groupRepo.GetAll(g => g.Teacher.ToLower() == teacher.ToLower());
        }

        public CourseGroup GetById(int id)
        {
            return _groupRepo.GetById(g => g.Id == id);
        }

        public List<CourseGroup> SearchByName(string name)
        {
            return _groupRepo.GetAll(g => g.Name.ToLower() == name.ToLower().Trim());
        }

        public CourseGroup Update(int id, CourseGroup group)
        {
            var existGroup = _groupRepo.GetById(g => g.Id == id);

            if (existGroup == null)
            {
                return null;
            }

            existGroup.Name = group.Name;
            existGroup.Teacher = group.Teacher;
            existGroup.Room = group.Room;

            _groupRepo.Update(existGroup);

            return existGroup;
        }
    }
}
