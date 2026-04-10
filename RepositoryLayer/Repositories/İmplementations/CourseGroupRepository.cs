using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using DomainLayer.Entities;
using RepositoryLayer.Data;
using RepositoryLayer.Repositories.İnterfaces;

namespace RepositoryLayer.Repositories.İmplementations
{
    public class CourseGroupRepository : IRepository<CourseGroup>
    {
        private static int _id;

        public void Add(CourseGroup entity)
        {
            entity.Id = ++_id;
            AppDbContext.Groups.Add(entity);
        }

        public void Update(CourseGroup entity)
        {
            var existGroup = GetById(g => g.Id == entity.Id);
            if (existGroup != null)
            {
                existGroup.Name = entity.Name;
                existGroup.Teacher = entity.Teacher;
                existGroup.Room = entity.Room;
            }
        }

        public void Delete(int id)
        {
            var group = GetById(g => g.Id == id);
            if (group != null) AppDbContext.Groups.Remove(group);
        }

        public CourseGroup GetById(Predicate<CourseGroup> id)
        {
            return id != null ? AppDbContext.Groups.Find(id) : null;
        }

        public List<CourseGroup> GetAll(Predicate<CourseGroup> id = null)
        {
            return id != null?AppDbContext.Groups.FindAll(id): AppDbContext.Groups;
        }
    }
}
