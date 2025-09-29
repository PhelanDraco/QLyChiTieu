using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections.ObjectModel;
using System.Data.Entity;
using System.Windows.Input;
using QLyChiTieu.Data;
using QLyChiTieu.Models;

namespace QLyChiTieu.ViewModels
{
    public class TransactionViewModel : BaseViewModel
    {
        private readonly AppDbContext _db = new AppDbContext();
        private readonly User _currentUser;

        public ObservableCollection<Transaction> Transactions { get; set; }
        public ObservableCollection<Category> Categories { get; set; }
        public Transaction Selected { get; set; }

        // Form input
        public DateTime OccurredAt { get; set; } = DateTime.Now;
        public decimal Amount { get; set; }
        public string Note { get; set; }
        public Category SelectedCategory { get; set; }

        public ICommand AddCommand { get; }
        public ICommand EditCommand { get; }
        public ICommand DeleteCommand { get; }
        public ICommand ReloadCommand { get; }

        public TransactionViewModel(User currentUser)
        {
            _currentUser = currentUser;

            AddCommand = new RelayCommand(_ => Add());
            EditCommand = new RelayCommand(_ => Edit(), _ => Selected != null);
            DeleteCommand = new RelayCommand(_ => Delete(), _ => Selected != null);
            ReloadCommand = new RelayCommand(_ => Load());

            Load();
        }

        private void Load()
        {
            Categories = new ObservableCollection<Category>(_db.Categories.ToList());
            Transactions = new ObservableCollection<Transaction>(
                _db.Transactions
                   .Include(t => t.Category)
                   .Where(t => t.UserId == _currentUser.UserId)
                   .OrderByDescending(t => t.OccurredAt)
                   .ToList()
            );
            OnPropertyChanged(nameof(Categories));
            OnPropertyChanged(nameof(Transactions));
        }

        private void Add()
        {
            if (SelectedCategory == null || Amount == 0) return;

            var t = new Transaction
            {
                UserId = _currentUser.UserId,
                CategoryId = SelectedCategory.CategoryId,
                Amount = Amount,
                Note = Note,
                OccurredAt = OccurredAt
            };
            _db.Transactions.Add(t);
            _db.SaveChanges();
            Load();
        }

        private void Edit()
        {
            if (Selected == null) return;
            var entity = _db.Transactions.Find(Selected.TransactionId);
            if (entity == null) return;


            entity.Amount = Amount;
            entity.Note = Note;
            entity.CategoryId = SelectedCategory?.CategoryId ?? entity.CategoryId;
            entity.OccurredAt = OccurredAt;

            _db.SaveChanges();
            Load();
        }

        private void Delete()
        {
            if (Selected == null) return;
            var e = _db.Transactions.Find(Selected.TransactionId);
            if (e == null) return;
            _db.Transactions.Remove(e);
            _db.SaveChanges();
            Load();
        }
    }
}

