using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using DomainLayer.Entities;

namespace RepositoryLayer.Data
{
    public static class AppDbContext
    {
        public static List<CourseGroup> Groups = new();
        public static List<Student> Students = new();
    }
}
