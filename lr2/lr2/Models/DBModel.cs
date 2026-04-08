using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace LabDB.Models
{
    public class DatabaseEntity
    {
        [DisplayName("ID записи")]
        public int Id { get; set; }

        [DisplayName("Название базы данных")]
        [Required(ErrorMessage = "Введите название базы данных")]
        public string DatabaseName { get; set; }

        [DisplayName("Тип СУБД")]
        [Required(ErrorMessage = "Выберите тип СУБД")]
        public string DBMS_Type { get; set; }

        [DisplayName("Дата создания")]
        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        public DateTime CreationDate { get; set; }

        [DisplayName("Размер базы данных (МБ)")]
        [Range(0, 999999, ErrorMessage = "Размер должен быть от 0 до 999999 МБ")]
        public double SizeInMB { get; set; }

        [DisplayName("Количество таблиц")]
        [Range(1, 1000, ErrorMessage = "Количество таблиц от 1 до 1000")]
        public int TableCount { get; set; }

        [DisplayName("Активна")]
        public bool IsActive { get; set; }

        [DisplayName("Описание структуры БД")]
        [DataType(DataType.MultilineText)]
        [DisplayFormat(NullDisplayText = "Описание отсутствует")]
        public string Description { get; set; }

        [DisplayName("Версия СУБД")]
        public string Version { get; set; }
    }
}