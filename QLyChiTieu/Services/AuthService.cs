using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using QLyChiTieu.Data;
using QLyChiTieu.Models;

namespace QLyChiTieu.Services
{
    public class AuthService
    {
        private readonly AppDbContext _db;
        public AuthService(AppDbContext db) { _db = db; }

        public User Login(string userName, string password)
        {
            var hash = HashHelper.Sha256(password);
            return _db.Users.FirstOrDefault(u => u.UserName == userName && u.PasswordHash == hash);
        }

        public User Register(string userName, string password, string fullName)
        {
            if (_db.Users.Any(u => u.UserName == userName)) return null;
            var user = new User
            {
                UserName = userName,
                PasswordHash = HashHelper.Sha256(password),
                FullName = fullName,
                MonthlyIncome = 0
            };
            _db.Users.Add(user);
            _db.SaveChanges();
            return user;
        }
    }
}
