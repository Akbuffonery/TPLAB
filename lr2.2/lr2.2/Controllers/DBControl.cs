using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.AspNetCore.Mvc;
using LabDB.Models;  // Пространство имен для модели

namespace LabDB.Controllers
{
    public class DatabaseController : Controller
    {
        // Используем массив с типом DBModel (вместо DatabaseEntity)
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
                Version = "2019"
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
                Version = "13.0"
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
                Version = "8.0"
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
                Version = "19c"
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
                Version = "6.0"
            }
        };

        // GET: Database/Index
        [HttpGet]
        public IActionResult Index()
        {
            // Сохраняем текущий индекс в Session
            if (HttpContext.Session.GetInt32("CurrentIndex") == null)
            {
                HttpContext.Session.SetInt32("CurrentIndex", 0);
            }

            return View(_databases);
        }

        // GET: Database/Details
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

            return View(database);
        }

        // GET: Database/Create
        [HttpGet]
        public IActionResult Create()
        {
            var model = new DBModel
            {
                CreationDate = DateTime.Today,
                IsActive = true,
                TableCount = 1,
                SizeInMB = 0
            };
            return View(model);
        }

        // POST: Database/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(DBModel model)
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
            return View(model);
        }

        // GET: Database/Edit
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

            return View(database);
        }

        // POST: Database/Edit
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, DBModel model)
        {
            var database = _databases.FirstOrDefault(d => d.Id == id);
            if (database == null)
            {
                return NotFound();
            }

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

                TempData["Success"] = "База данных успешно обновлена!";
                return RedirectToAction("Index");
            }
            return View(model);
        }

        // POST: Database/Delete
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

        // GET: Database/Current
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