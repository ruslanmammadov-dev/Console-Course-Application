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
            throw new NotImplementedException();
        }

        public List<CourseGroup> GetAll()
        {
            throw new NotImplementedException();
        }

        public List<CourseGroup> GetAllByRoom(string room)
        {
            throw new NotImplementedException();
        }

        public List<CourseGroup> GetAllByTeacher(string teacher)
        {
            throw new NotImplementedException();
        }

        public CourseGroup GetById(int id)
        {
            throw new NotImplementedException();
        }

        public List<CourseGroup> SearchByName(string name)
        {
            throw new NotImplementedException();
        }

        public CourseGroup Update(int id, CourseGroup group)
        {
            throw new NotImplementedException();
        }
    }
}
