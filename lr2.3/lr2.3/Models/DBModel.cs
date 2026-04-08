using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace lr2._3.Models
{
    public class DBModel
    {
        [DisplayName("ID записи")]
        public int Id { get; set; }

        [DisplayName("Название базы данных")]
        [Required(ErrorMessage = "Введите название базы данных")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Название должно быть от 2 до 100 символов")]
        public string DatabaseName { get; set; }

        [DisplayName("Тип СУБД")]
        [Required(ErrorMessage = "Выберите тип СУБД")]
        public string DBMS_Type { get; set; }

        [DisplayName("Дата создания")]
        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        [Required(ErrorMessage = "Укажите дату создания")]
        public DateTime CreationDate { get; set; }

        [DisplayName("Размер базы данных (МБ)")]
        [Range(0, 999999, ErrorMessage = "Размер должен быть от 0 до 999999 МБ")]
        [Required(ErrorMessage = "Укажите размер базы данных")]
        public double SizeInMB { get; set; }

        [DisplayName("Количество таблиц")]
        [Range(1, 1000, ErrorMessage = "Количество таблиц от 1 до 1000")]
        [Required(ErrorMessage = "Укажите количество таблиц")]
        public int TableCount { get; set; }

        [DisplayName("Активна")]
        public bool IsActive { get; set; }

        [DisplayName("Описание структуры БД")]
        [DataType(DataType.MultilineText)]
        [DisplayFormat(NullDisplayText = "Описание отсутствует")]
        [StringLength(500, ErrorMessage = "Описание не должно превышать 500 символов")]
        public string Description { get; set; }

        [DisplayName("Версия СУБД")]
        [Required(ErrorMessage = "Укажите версию СУБД")]
        [RegularExpression(@"^[0-9]+(\.[0-9]+)?([a-z]?)$", ErrorMessage = "Неверный формат версии (например: 2019, 13.0, 8.0)")]
        public string Version { get; set; }

        [DisplayName("Имя администратора")]
        [StringLength(50, ErrorMessage = "Имя не должно превышать 50 символов")]
        public string AdminName { get; set; }

        [DisplayName("Порт подключения")]
        [Range(1, 65535, ErrorMessage = "Порт должен быть от 1 до 65535")]
        public int Port { get; set; }

        [DisplayName("Резервное копирование")]
        public bool HasBackup { get; set; }

        [DisplayName("Последнее резервное копирование")]
        [DataType(DataType.DateTime)]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd HH:mm}", ApplyFormatInEditMode = true)]
        public DateTime? LastBackupDate { get; set; }
    }
}