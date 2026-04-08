using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.AspNetCore.Mvc;
using LabDB.Models;

namespace LabDB.Controllers
{
    public class DatabaseController : Controller
    {
        // Хранилище данных (имитация БД)
        private static List<DatabaseEntity> _databases = new List<DatabaseEntity>
        {
            new DatabaseEntity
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
            new DatabaseEntity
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
            new DatabaseEntity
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
            }
        };

        // GET: Database/Index (просмотр всех записей)
        [HttpGet]
        public IActionResult Index()
        {
            return View(_databases.OrderBy(d => d.Id).ToList());
        }

        // GET: Database/Details (просмотр одной записи)
        [HttpGet]
        public IActionResult Details(int id)
        {
            var database = _databases.FirstOrDefault(d => d.Id == id);
            if (database == null)
            {
                return NotFound();
            }
            return View(database);
        }

        // GET: Database/Create (добавление)
        [HttpGet]
        public IActionResult Create()
        {
            // Устанавливаем значения по умолчанию
            var model = new DatabaseEntity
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
        public IActionResult Create(DatabaseEntity model)
        {
            if (ModelState.IsValid)
            {
                // Генерация нового ID
                model.Id = _databases.Any() ? _databases.Max(d => d.Id) + 1 : 1;
                _databases.Add(model);
                TempData["Success"] = "База данных успешно добавлена!";
                return RedirectToAction("Index");
            }
            return View(model);
        }

        // GET: Database/Edit (редактирование)
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var database = _databases.FirstOrDefault(d => d.Id == id);
            if (database == null)
            {
                return NotFound();
            }
            return View(database);
        }

        // POST: Database/Edit
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, DatabaseEntity model)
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
            var database = _databases.FirstOrDefault(d => d.Id == id);
            if (database != null)
            {
                _databases.Remove(database);
                TempData["Success"] = "База данных удалена!";
            }
            return RedirectToAction("Index");
        }
    }
}