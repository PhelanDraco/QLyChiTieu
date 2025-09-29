using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Input;
using QLyChiTieu.Data;
using QLyChiTieu.Models;
using System.Data.Entity;

namespace QLyChiTieu.ViewModels
{
    public class MainViewModel : BaseViewModel
    {
        public User CurrentUser { get; }
        public TransactionViewModel TransactionVM { get; }
        public CategoryViewModel CategoryVM { get; }

        public MainViewModel(User currentUser)
        {
            CurrentUser = currentUser;
            TransactionVM = new TransactionViewModel(CurrentUser);
            CategoryVM = new CategoryViewModel();
        }
    }
}
