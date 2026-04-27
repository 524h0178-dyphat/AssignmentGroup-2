using DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL
{
    public class UserService
    {
        private readonly UserRepository _userRepository;

        public UserService()
        {
            _userRepository = new UserRepository();
        }

        // Hàm xử lý logic đăng nhập
        public bool Login(string username, string password)
        {
            // Bạn có thể thêm các logic khác ở đây (ví dụ: mã hóa password thành MD5 trước khi so sánh)
            // Trong bài này ta check text thường:
            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                return false;
            }

            return _userRepository.IsValidUser(username, password);
        }
    }
}
