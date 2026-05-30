using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows;
using WpfBooksApp.Models;
using WpfBooksApp.Services;

namespace WpfBooksApp.ViewModels
{
    public class MainViewModel : INotifyPropertyChanged
    {
        private DatabaseService _dbService;

        private ObservableCollection<Book> _books;
        private Book _selectedBook;
        private Book _editingBook;
        private string _errorMessage;
        private string _searchText;

        public ObservableCollection<Book> Books
        {
            get => _books;
            set { _books = value; OnPropertyChanged(nameof(Books)); }
        }

        public Book SelectedBook
        {
            get => _selectedBook;
            set
            {
                _selectedBook = value;
                OnPropertyChanged(nameof(SelectedBook));

                if (value != null)
                {
                    EditingBook = new Book
                    {
                        Id = value.Id,
                        Title = value.Title,
                        Author = value.Author,
                        Genre = value.Genre,
                        Year = value.Year,
                        Price = value.Price,
                        InStock = value.InStock
                    };
                }
            }
        }

        public Book EditingBook
        {
            get => _editingBook;
            set { _editingBook = value; OnPropertyChanged(nameof(EditingBook)); }
        }

        public string ErrorMessage
        {
            get => _errorMessage;
            set { _errorMessage = value; OnPropertyChanged(nameof(ErrorMessage)); }
        }

        public string SearchText
        {
            get => _searchText;
            set
            {
                _searchText = value;
                OnPropertyChanged(nameof(SearchText));

                SearchBooks(); 
            }
        }

        public RelayCommand AddCommand { get; set; }
        public RelayCommand UpdateCommand { get; set; }
        public RelayCommand DeleteCommand { get; set; }
        public RelayCommand ClearCommand { get; set; }

        public MainViewModel()
        {
            _dbService = new DatabaseService();

            Books = new ObservableCollection<Book>();
            EditingBook = new Book();

            AddCommand = new RelayCommand(_ => AddBook(), _ => CanSave());
            UpdateCommand = new RelayCommand(_ => UpdateBook(), _ => CanSave() && EditingBook.Id > 0);
            DeleteCommand = new RelayCommand(_ => DeleteBook(), _ => SelectedBook != null);
            ClearCommand = new RelayCommand(_ => ClearForm());

            LoadBooks();
        }

        private void LoadBooks()
        {
            try
            {
                Books = _dbService.GetAllBooks();
                ErrorMessage = $"Загружено: {Books.Count}";
            }
            catch (Exception ex)
            {
                ErrorMessage = ex.Message;
            }
        }

        private void AddBook()
        {
            try
            {
                _dbService.AddBook(EditingBook);

                LoadBooks();
                ClearForm();

                ErrorMessage = "Книга добавлена";
            }
            catch (Exception ex)
            {
                ErrorMessage = ex.Message;
            }
        }

        private void UpdateBook()
        {
            try
            {
                _dbService.UpdateBook(EditingBook);

                LoadBooks();
                ClearForm();

                ErrorMessage = "Книга обновлена";
            }
            catch (Exception ex)
            {
                ErrorMessage = ex.Message;
            }
        }

        private void DeleteBook()
        {
            try
            {
                if (SelectedBook == null) return;

                _dbService.DeleteBook(SelectedBook.Id);

                LoadBooks();
                ClearForm();

                ErrorMessage = "Книга удалена";
            }
            catch (Exception ex)
            {
                ErrorMessage = ex.Message;
            }
        }

        private void ClearForm()
        {
            EditingBook = new Book();
            SelectedBook = null;
        }

        private bool CanSave()
        {
            return EditingBook != null &&
                   !string.IsNullOrWhiteSpace(EditingBook.Title) &&
                   !string.IsNullOrWhiteSpace(EditingBook.Author) &&
                   !string.IsNullOrWhiteSpace(EditingBook.Genre) &&
                   EditingBook.Year > 0 &&
                   EditingBook.Price >= 0 &&
                   EditingBook.InStock >= 0;
        }

        private void SearchBooks()
        {
            try
            {
                var allBooks = _dbService.GetAllBooks();

                if (string.IsNullOrWhiteSpace(SearchText))
                {
                    Books = allBooks;
                    return;
                }

                string text = SearchText.ToLower();

                var filtered = new ObservableCollection<Book>();

                foreach (var b in allBooks)
                {
                    if (
                        b.Title.ToLower().Contains(text) ||
                        b.Author.ToLower().Contains(text) ||
                        b.Genre.ToLower().Contains(text) ||
                        b.Year.ToString().Contains(text) ||
                        b.Price.ToString().Contains(text) ||
                        b.InStock.ToString().Contains(text)
                    )
                    {
                        filtered.Add(b);
                    }
                }

                Books = filtered;

                ErrorMessage = $"Найдено: {Books.Count}";
            }
            catch (Exception ex)
            {
                ErrorMessage = ex.Message;
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged(string name)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }
}