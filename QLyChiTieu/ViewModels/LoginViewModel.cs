using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using QLyChiTieu.Data;
using QLyChiTieu.Services;
using QLyChiTieu.Models;

namespace QLyChiTieu.ViewModels
{
    public class LoginViewModel : BaseViewModel
    {
        private readonly AppDbContext _db = new AppDbContext();
        private readonly AuthService _auth;
        public LoginViewModel() { _auth = new AuthService(_db); }

        private string _userName;
        public string UserName { get => _userName; set { _userName = value; OnPropertyChanged(); } }

        private string _password;
        public string Password { get => _password; set { _password = value; OnPropertyChanged(); } }

        private string _fullName;
        public string FullName { get => _fullName; set { _fullName = value; OnPropertyChanged(); } }

        public ICommand LoginCommand => new RelayCommand(_ => Login());
        public ICommand RegisterCommand => new RelayCommand(_ => Register());

        public User LoggedInUser { get; private set; }

        private void Login()
        {
            System.Data.Entity.Database.SetInitializer(new AppDbInitializer());
            LoggedInUser = _auth.Login(UserName, Password);
            if (LoggedInUser == null)
            {
                MessageBox.Show("Sai tài khoản/mật khẩu", "Thông báo");
                return;
            }
            // Mở MainWindow
            var main = new Views.MainWindow(LoggedInUser);
            Application.Current.MainWindow.Close();
            Application.Current.MainWindow = main;
            main.Show();
        }

        private void Register()
        {
            var u = _auth.Register(UserName, Password, string.IsNullOrWhiteSpace(FullName) ? UserName : FullName);
            if (u == null) { MessageBox.Show("Tài khoản đã tồn tại!"); return; }
            MessageBox.Show("Đăng ký thành công! Bạn có thể đăng nhập.");
        }
    }
}
