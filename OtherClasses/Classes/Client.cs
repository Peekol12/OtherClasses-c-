using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OtherClasses.Classes
{
    /// <summary>
    /// Описывает клиента банка
    /// </summary>
    public class Client
    {
        private string _fullName;        // ФИО
        private string _passportData;    // Паспортные данные
        private readonly DateTime _birthDate;     // Дата рождения

        // ---- Конструктор по умолчанию ----
        public Client()
        {
            _fullName = "Не указано";
            _passportData = "Не указано";
            _birthDate = DateTime.MinValue;
        }

        public Client(string fullName, string passportData, DateTime birthDate)
        {
            _fullName = fullName;
            _passportData = passportData;
            _birthDate = birthDate;
        }

        //Публичный метод вывода информации

        public string ShowClient()
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("=== Клиент банка ===");
            sb.AppendLine("ФИО: " + _fullName);
            sb.AppendLine("Паспорт: " + _passportData);
            sb.AppendLine("Дата рождения: " + _birthDate.ToString("dd.MM.yyyy"));
            return sb.ToString();
        }

    }
}
