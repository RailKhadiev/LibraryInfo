using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp4
{
    public partial class Form1 : Form
    {
        private List<Book> books = new List<Book>();
        private List<string> authors = new List<string>();
        private List<string> genres = new List<string>();
        private string dataPath = Path.Combine(Application.StartupPath, "Data");
        public Form1()
        {
            InitializeComponent();

            LoadSampleData();

            SetupFilters();
        }
        private void LoadDataFromFiles()
        {
            try
            {
                // Проверяем, существует ли папка Data
                if (!Directory.Exists(dataPath))
                    Directory.CreateDirectory(dataPath);

                // ЗАГРУЗКА АВТОРОВ
                string authorsFile = Path.Combine(dataPath, "authors.txt");
                if (File.Exists(authorsFile))
                {
                    authors = File.ReadAllLines(authorsFile)
                                 .Where(line => !string.IsNullOrWhiteSpace(line))
                                 .ToList();
                }

                // ЗАГРУЗКА ЖАНРОВ
                string genresFile = Path.Combine(dataPath, "genres.txt");
                if (File.Exists(genresFile))
                {
                    genres = File.ReadAllLines(genresFile)
                                .Where(line => !string.IsNullOrWhiteSpace(line))
                                .ToList();
                }

                // ЗАГРУЗКА КНИГ
                string booksFile = Path.Combine(dataPath, "books.txt");
                if (File.Exists(booksFile))
                {
                    var lines = File.ReadAllLines(booksFile);
                    foreach (var line in lines)
                    {
                        if (string.IsNullOrWhiteSpace(line)) continue;

                        var parts = line.Split('|');
                        if (parts.Length == 5)
                        {
                            if (int.TryParse(parts[0], out int id) &&
                                bool.TryParse(parts[4], out bool hasDiscount))
                            {
                                books.Add(new Book
                                {
                                    Id = id,
                                    Title = parts[1],
                                    Author = parts[2],
                                    Genre = parts[3],
                                    IsADiscount = hasDiscount
                                });
                            }
                        }
                    }
                }

                // Отображаем книги в таблице
                dataGridViewBooks.DataSource = null;
                dataGridViewBooks.DataSource = books;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void SetupFilters()
        {
            comboBoxAuthor.Items.Clear();
            comboBoxAuthor.Items.Add("Все авторы");
            foreach (var author in authors.OrderBy(a => a))
            {
                comboBoxAuthor.Items.Add(author);
            }
            comboBoxAuthor.SelectedIndex = 0;
            comboBoxGenre.Items.Clear();
            comboBoxGenre.Items.Add("Все жанры");
            foreach (var genre in genres.OrderBy(g => g))
            {
                comboBoxGenre.Items.Add(genre);
            }
            comboBoxGenre.SelectedIndex = 0;
        }
        private void FilterBooks()
        {
            // Начинаем со всех книг
            IEnumerable<Book> filteredBooks = books;

            // Фильтр по автору
            if (comboBoxAuthor.SelectedIndex > 0) 
            {
                string selectedAuthor = comboBoxAuthor.SelectedItem.ToString();
                filteredBooks = filteredBooks.Where(b => b.Author == selectedAuthor);
            }

            // Фильтр по жанру
            if (comboBoxGenre.SelectedIndex > 0)
            {
                string selectedGenre = comboBoxGenre.SelectedItem.ToString();
                filteredBooks = filteredBooks.Where(b => b.Genre == selectedGenre);
            }

            // Обновляем таблицу
            dataGridViewBooks.DataSource = null;
            dataGridViewBooks.DataSource = filteredBooks.ToList();
        }
        private void LoadSampleData()
        {
            // Временные данные для теста
            books = new List<Book>
            {
                new Book { Id = 1, Title = "Убить пересмешника", Author = "Харпер Ли", Genre = "Классическая литература", IsADiscount = false },
                new Book { Id = 2, Title = "1984", Author = "Джордж Оруэлл", Genre = "Классическая литература", IsADiscount = true },
                new Book { Id = 3, Title = "Гарри Поттер", Author = "Джоан Роулинг", Genre = "Фэнтези", IsADiscount = false }
            };
            dataGridViewBooks.DataSource = books;

            // Заполняем фильтры
            comboBoxAuthor.Items.Add("Все авторы");
            comboBoxAuthor.Items.Add("Харпер Ли");
            comboBoxAuthor.Items.Add("Джордж Оруэлл");
            comboBoxAuthor.Items.Add("Джоан Роулинг");
            comboBoxAuthor.SelectedIndex = 0;

            comboBoxGenre.Items.Add("Все жанры");
            comboBoxGenre.Items.Add("Классическая литература");
            comboBoxGenre.Items.Add("Фэнтези");
            comboBoxGenre.SelectedIndex = 0;
        }

        private void groupBoxCard_Enter(object sender, EventArgs e)
        {

        }


        private void dataGridViewBooks_SelectionChanged(object sender, EventArgs e)
        {
            if (dataGridViewBooks.SelectedRows.Count > 0)
            {
                var book = dataGridViewBooks.SelectedRows[0].DataBoundItem as Book;
                if (book != null)
                {
                    textBoxTitle.Text = book.Title;
                    textBoxAuthor.Text = book.Author;
                    textBoxGenre.Text = book.Genre;
                    radioButtonDiscountYes.Checked = book.IsADiscount;
                    radioButtonDiscountNo.Checked = !book.IsADiscount;
                }
            }
        }

        private void comboBoxAuthor_SelectedIndexChanged(object sender, EventArgs e)
        {
            FilterBooks();
        }

        private void comboBoxGenre_SelectedIndexChanged(object sender, EventArgs e)
        {
            FilterBooks();
        }
        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void addToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Функция добавления будет добавлена в следующем шаге",
                "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        private void editToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (dataGridViewBooks.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите книгу для редактирования!", "Внимание",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            MessageBox.Show("Функция редактирования будет добавлена в следующем шаге",
                "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        private void deleteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (dataGridViewBooks.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите книгу для удаления!", "Внимание",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            MessageBox.Show("Функция удаления будет добавлена в следующем шаге",
                "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}