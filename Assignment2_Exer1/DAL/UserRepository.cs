using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class UserRepository
    {
        private readonly AssignmentDbContext _context;

        public UserRepository()
        {
            _context = new AssignmentDbContext();
        }

        // Trả về true nếu User tồn tại và không bị khóa
        public bool IsValidUser(string username, string password)
        {
            return _context.Users.Any(u => u.UserName == username && u.Password == password && !u.IsLocked);
        }
    }
}