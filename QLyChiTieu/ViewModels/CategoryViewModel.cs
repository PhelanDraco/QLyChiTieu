using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections.ObjectModel;
using System.Windows.Input;
using QLyChiTieu.Data;
using QLyChiTieu.Models;
using System.Data.Entity;

namespace QLyChiTieu.ViewModels
{
    public class CategoryViewModel : BaseViewModel
    {
        private readonly AppDbContext _db = new AppDbContext();

        public ObservableCollection<Category> Categories { get; set; }
        public Category Selected { get; set; }

        // Form input
        public string Name { get; set; }
        public bool IsIncome { get; set; }

        public ICommand AddCommand { get; }
        public ICommand EditCommand { get; }
        public ICommand DeleteCommand { get; }
        public ICommand ReloadCommand { get; }

        public CategoryViewModel()
        {
            AddCommand = new RelayCommand(_ => Add());
            EditCommand = new RelayCommand(_ => Edit(), _ => Selected != null);
            DeleteCommand = new RelayCommand(_ => Delete(), _ => Selected != null);
            ReloadCommand = new RelayCommand(_ => Load());

            Load();
        }

        private void Load()
        {
            Categories = new ObservableCollection<Category>(_db.Categories.AsNoTracking().ToList());
            OnPropertyChanged(nameof(Categories));
        }

        private void Add()
        {
            if (string.IsNullOrWhiteSpace(Name)) return;
            var c = new Category { Name = Name, IsIncome = IsIncome };
            _db.Categories.Add(c);
            _db.SaveChanges();
            Load();
        }

        private void Edit()
        {
            if (Selected == null) return;
            var entity = _db.Categories.Find(Selected.CategoryId);
            if (entity == null) return;

            entity.Name = Name;
            entity.IsIncome = IsIncome;

            _db.SaveChanges();
            Load();
        }

        private void Delete()
        {
            if (Selected == null) return;
            var entity = _db.Categories.Find(Selected.CategoryId);
            if (entity == null) return;
            _db.Categories.Remove(entity);
            _db.SaveChanges();
            Load();
        }
    }
}
