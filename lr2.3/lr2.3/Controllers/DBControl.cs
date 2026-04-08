using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.AspNetCore.Mvc;
using lr2._3.Models;

namespace lr2._3.Controllers
{
    public class DatabaseController : Controller
    {
        // Массив данных (5 начальных записей)
        private static DBModel[] _databases = new DBModel[]
        {
            new DBModel
            {
                Id = 1,
                DatabaseName = "SchoolDB",
                DBMS_Type = "Microsoft SQL Server",
                CreationDate = new DateTime(2020, 1, 15),
                SizeInMB = 150.5,
                TableCount = 25,
                IsActive = true,
                Description = "База данных для управления школой. Содержит таблицы: Students, Teachers, Classes, Subjects, Grades.",
                Version = "2019",
                AdminName = "John Doe",
                Port = 1433,
                HasBackup = true,
                LastBackupDate = new DateTime(2024, 1, 15, 10, 0, 0)
            },
            new DBModel
            {
                Id = 2,
                DatabaseName = "LibraryDB",
                DBMS_Type = "PostgreSQL",
                CreationDate = new DateTime(2021, 3, 20),
                SizeInMB = 89.3,
                TableCount = 18,
                IsActive = true,
                Description = "Библиотечная система учета книг и читателей.",
                Version = "13.0",
                AdminName = "Jane Smith",
                Port = 5432,
                HasBackup = true,
                LastBackupDate = new DateTime(2024, 1, 14, 23, 0, 0)
            },
            new DBModel
            {
                Id = 3,
                DatabaseName = "EmployeesDB",
                DBMS_Type = "MySQL",
                CreationDate = new DateTime(2019, 7, 10),
                SizeInMB = 320.8,
                TableCount = 12,
                IsActive = false,
                Description = "Учет сотрудников предприятия. Устаревшая версия, планируется миграция.",
                Version = "8.0",
                AdminName = "Bob Johnson",
                Port = 3306,
                HasBackup = false,
                LastBackupDate = null
            },
            new DBModel
            {
                Id = 4,
                DatabaseName = "ProductsDB",
                DBMS_Type = "Oracle",
                CreationDate = new DateTime(2022, 5, 18),
                SizeInMB = 512.0,
                TableCount = 32,
                IsActive = true,
                Description = "База данных для учета товаров и складских остатков.",
                Version = "19c",
                AdminName = "Alice Brown",
                Port = 1521,
                HasBackup = true,
                LastBackupDate = new DateTime(2024, 1, 16, 2, 0, 0)
            },
            new DBModel
            {
                Id = 5,
                DatabaseName = "AnalyticsDB",
                DBMS_Type = "MongoDB",
                CreationDate = new DateTime(2023, 1, 10),
                SizeInMB = 2048.5,
                TableCount = 8,
                IsActive = true,
                Description = "NoSQL база данных для аналитики больших данных.",
                Version = "6.0",
                AdminName = "Charlie Wilson",
                Port = 27017,
                HasBackup = true,
                LastBackupDate = new DateTime(2024, 1, 16, 1, 0, 0)
            }
        };

        // ==================== ВНЕШНИЕ ВСПОМОГАТЕЛЬНЫЕ МЕТОДЫ (статические) ====================

        public static string FormatSize(double sizeInMB, string format)
        {
            if (format == "GB" && sizeInMB >= 1024)
            {
                return $"{sizeInMB / 1024:F2} GB";
            }
            else if (format == "TB" && sizeInMB >= 1048576)
            {
                return $"{sizeInMB / 1048576:F2} TB";
            }
            else
            {
                return $"{sizeInMB:F2} MB";
            }
        }

        public static string GetActiveStatus(bool isActive, string language)
        {
            if (language == "RU")
            {
                return isActive ? "Активна" : "Неактивна";
            }
            else
            {
                return isActive ? "Active" : "Inactive";
            }
        }

        public static string GetStatistics(DBModel[] databases, string statType)
        {
            if (databases == null || databases.Length == 0)
                return "Нет данных";

            switch (statType.ToLower())
            {
                case "total_size":
                    double totalSize = databases.Sum(d => d.SizeInMB);
                    return $"Общий размер: {totalSize:F2} MB ({totalSize / 1024:F2} GB)";
                case "avg_tables":
                    double avgTables = databases.Average(d => d.TableCount);
                    return $"Среднее количество таблиц: {avgTables:F1}";
                case "active_count":
                    int activeCount = databases.Count(d => d.IsActive);
                    return $"Активных БД: {activeCount} из {databases.Length}";
                default:
                    return $"Всего БД: {databases.Length}";
            }
        }

        // ==================== ВНУТРЕННИЕ ВСПОМОГАТЕЛЬНЫЕ МЕТОДЫ (экземплярные) ====================

        private DBModel[] FindDatabases(string searchTerm, string searchField)
        {
            if (string.IsNullOrEmpty(searchTerm))
                return _databases;

            searchTerm = searchTerm.ToLower();

            switch (searchField.ToLower())
            {
                case "name":
                    return _databases.Where(d => d.DatabaseName.ToLower().Contains(searchTerm)).ToArray();
                case "dbms":
                    return _databases.Where(d => d.DBMS_Type.ToLower().Contains(searchTerm)).ToArray();
                case "version":
                    return _databases.Where(d => d.Version.ToLower().Contains(searchTerm)).ToArray();
                default:
                    return _databases.Where(d =>
                        d.DatabaseName.ToLower().Contains(searchTerm) ||
                        d.DBMS_Type.ToLower().Contains(searchTerm) ||
                        d.Version.ToLower().Contains(searchTerm)).ToArray();
            }
        }

        private DBModel[] FilterBySize(double minSize, double maxSize)
        {
            return _databases.Where(d => d.SizeInMB >= minSize && d.SizeInMB <= maxSize).ToArray();
        }

        private DBModel[] SortDatabases(string sortBy, bool ascending)
        {
            var query = _databases.AsEnumerable();

            switch (sortBy.ToLower())
            {
                case "name":
                    query = ascending ? query.OrderBy(d => d.DatabaseName) : query.OrderByDescending(d => d.DatabaseName);
                    break;
                case "size":
                    query = ascending ? query.OrderBy(d => d.SizeInMB) : query.OrderByDescending(d => d.SizeInMB);
                    break;
                case "tables":
                    query = ascending ? query.OrderBy(d => d.TableCount) : query.OrderByDescending(d => d.TableCount);
                    break;
                case "date":
                    query = ascending ? query.OrderBy(d => d.CreationDate) : query.OrderByDescending(d => d.CreationDate);
                    break;
                default:
                    query = ascending ? query.OrderBy(d => d.Id) : query.OrderByDescending(d => d.Id);
                    break;
            }

            return query.ToArray();
        }

        private bool ValidateDatabase(DBModel db, out string errorMessage)
        {
            errorMessage = string.Empty;

            if (string.IsNullOrWhiteSpace(db.DatabaseName))
            {
                errorMessage = "Название базы данных не может быть пустым";
                return false;
            }

            if (db.SizeInMB < 0)
            {
                errorMessage = "Размер базы данных не может быть отрицательным";
                return false;
            }

            if (db.TableCount < 1)
            {
                errorMessage = "Количество таблиц должно быть не менее 1";
                return false;
            }

            if (db.TableCount > 1000)
            {
                errorMessage = "Количество таблиц не может превышать 1000";
                return false;
            }

            if (db.Port < 1 || db.Port > 65535)
            {
                errorMessage = "Порт должен быть в диапазоне 1-65535";
                return false;
            }

            return true;
        }

        private void SetViewDataStats()
        {
            ViewData["TotalCount"] = _databases.Length;
            ViewData["ActiveCount"] = _databases.Count(d => d.IsActive);
            ViewData["CurrentTime"] = DateTime.Now.ToString("HH:mm:ss");
        }

        // ==================== ДЕЙСТВИЯ КОНТРОЛЛЕРА ====================

        [HttpGet]
        public IActionResult Index()
        {
            if (HttpContext.Session.GetInt32("CurrentIndex") == null)
            {
                HttpContext.Session.SetInt32("CurrentIndex", 0);
            }

            ViewData["UseInternalMethod"] = true;
            ViewData["SearchTerm"] = "";
            ViewData["SearchField"] = "all";

            DBModel[] result;

            if ((bool)ViewData["UseInternalMethod"])
            {
                result = FindDatabases(ViewData["SearchTerm"]?.ToString() ?? "", ViewData["SearchField"]?.ToString() ?? "all");
                ViewData["MethodUsed"] = "Внутренний метод (FindDatabases)";
            }
            else
            {
                string stats = GetStatistics(_databases, "total_size");
                ViewData["MethodUsed"] = "Внешний метод (GetStatistics)";
                ViewData["Statistics"] = stats;
                result = _databases;
            }

            SetViewDataStats();
            return View(result);
        }

        [HttpGet]
        public IActionResult IndexWithSearch(string searchTerm = "", string searchField = "all", bool useInternal = true)
        {
            if (HttpContext.Session.GetInt32("CurrentIndex") == null)
            {
                HttpContext.Session.SetInt32("CurrentIndex", 0);
            }

            ViewData["UseInternalMethod"] = useInternal;
            ViewData["SearchTerm"] = searchTerm;
            ViewData["SearchField"] = searchField;

            DBModel[] result;

            if (useInternal)
            {
                result = FindDatabases(searchTerm, searchField);
                ViewData["MethodUsed"] = $"Внутренний метод (FindDatabases) - поиск по полю '{searchField}'";

                if (!string.IsNullOrEmpty(searchTerm))
                {
                    result = SortDatabases("name", true);
                    ViewData["SortApplied"] = "Отсортировано по имени (внутренний метод SortDatabases)";
                }
            }
            else
            {
                string stats = GetStatistics(_databases, "active_count");
                ViewData["MethodUsed"] = "Внешний метод (GetStatistics)";
                ViewData["Statistics"] = stats;

                foreach (var db in _databases)
                {
                    ViewData[$"FormattedSize_{db.Id}"] = FormatSize(db.SizeInMB, db.SizeInMB >= 1024 ? "GB" : "MB");
                    ViewData[$"Status_{db.Id}"] = GetActiveStatus(db.IsActive, "RU");
                }
                result = _databases;
            }

            SetViewDataStats();
            ViewData["UseInternalFlag"] = useInternal;
            return View("Index", result);
        }

        [HttpGet]
        public IActionResult Details(int id)
        {
            var database = _databases.FirstOrDefault(d => d.Id == id);
            if (database == null)
            {
                return NotFound();
            }

            int currentIndex = Array.FindIndex(_databases, d => d.Id == id);
            HttpContext.Session.SetInt32("CurrentIndex", currentIndex);

            ViewData["UseInternalMethod"] = true;

            if (ValidateDatabase(database, out string errorMessage))
            {
                ViewData["ValidationResult"] = "Данные валидны";
            }
            else
            {
                ViewData["ValidationResult"] = $"Ошибка: {errorMessage}";
            }

            ViewData["FormattedSize"] = FormatSize(database.SizeInMB, database.SizeInMB >= 1024 ? "GB" : "MB");
            ViewData["StatusText"] = GetActiveStatus(database.IsActive, "RU");

            SetViewDataStats();
            return View(database);
        }

        [HttpGet]
        public IActionResult Create()
        {
            var model = new DBModel
            {
                CreationDate = DateTime.Today,
                IsActive = true,
                TableCount = 1,
                SizeInMB = 0,
                Port = 1433,
                HasBackup = false
            };

            ViewData["UseInternalMethod"] = true;
            SetViewDataStats();
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(DBModel model)
        {
            if (ValidateDatabase(model, out string validationError))
            {
                if (ModelState.IsValid)
                {
                    int newId = _databases.Length > 0 ? _databases.Max(d => d.Id) + 1 : 1;
                    model.Id = newId;

                    var newArray = new DBModel[_databases.Length + 1];
                    Array.Copy(_databases, newArray, _databases.Length);
                    newArray[_databases.Length] = model;
                    _databases = newArray;

                    HttpContext.Session.SetInt32("CurrentIndex", _databases.Length - 1);

                    TempData["Success"] = "База данных успешно добавлена!";
                    return RedirectToAction("Index");
                }
            }
            else
            {
                ModelState.AddModelError("", validationError);
            }

            ViewData["UseInternalMethod"] = true;
            SetViewDataStats();
            return View(model);
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var database = _databases.FirstOrDefault(d => d.Id == id);
            if (database == null)
            {
                return NotFound();
            }

            int currentIndex = Array.FindIndex(_databases, d => d.Id == id);
            HttpContext.Session.SetInt32("CurrentIndex", currentIndex);

            ViewData["UseInternalMethod"] = true;
            SetViewDataStats();
            return View(database);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, DBModel model)
        {
            var database = _databases.FirstOrDefault(d => d.Id == id);
            if (database == null)
            {
                return NotFound();
            }

            if (ValidateDatabase(model, out string validationError))
            {
                if (ModelState.IsValid)
                {
                    database.DatabaseName = model.DatabaseName;
                    database.DBMS_Type = model.DBMS_Type;
                    database.CreationDate = model.CreationDate;
                    database.SizeInMB = model.SizeInMB;
                    database.TableCount = model.TableCount;
                    database.IsActive = model.IsActive;
                    database.Description = model.Description;
                    database.Version = model.Version;
                    database.AdminName = model.AdminName;
                    database.Port = model.Port;
                    database.HasBackup = model.HasBackup;
                    database.LastBackupDate = model.LastBackupDate;

                    TempData["Success"] = "База данных успешно обновлена!";
                    return RedirectToAction("Index");
                }
            }
            else
            {
                ModelState.AddModelError("", validationError);
            }

            ViewData["UseInternalMethod"] = true;
            SetViewDataStats();
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id)
        {
            int index = Array.FindIndex(_databases, d => d.Id == id);
            if (index >= 0)
            {
                var newArray = new DBModel[_databases.Length - 1];
                for (int i = 0, j = 0; i < _databases.Length; i++)
                {
                    if (i != index)
                    {
                        newArray[j++] = _databases[i];
                    }
                }
                _databases = newArray;

                if (HttpContext.Session.GetInt32("CurrentIndex") >= _databases.Length)
                {
                    HttpContext.Session.SetInt32("CurrentIndex", _databases.Length > 0 ? 0 : -1);
                }

                TempData["Success"] = "База данных удалена!";
            }
            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult Current()
        {
            int? currentIndex = HttpContext.Session.GetInt32("CurrentIndex");
            if (currentIndex.HasValue && currentIndex.Value >= 0 && currentIndex.Value < _databases.Length)
            {
                return View("Details", _databases[currentIndex.Value]);
            }

            TempData["Error"] = "Нет выбранного экземпляра";
            return RedirectToAction("Index");
        }
    }
}