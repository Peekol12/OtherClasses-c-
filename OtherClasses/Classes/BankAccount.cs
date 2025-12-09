using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OtherClasses.Classes
{
    /// <summary>
    /// Описывает банковский счёт
    /// </summary>
    public class BankAccount
    {
        public enum AccountStatus
        {
            Open,
            Closed,
            Blocked
        }
        //ПРИВАТНЫЕ ПОЛЯ
        private readonly string _accountNumber;      // Номер счета
        private readonly DateTime _openDate;         // Дата открытия
        private Client _owner;              // Владелец (класс Client)
        private decimal _balance;           // Баланс
        private AccountStatus _status;      // Статус счета


        //Скрытое изменение статуса
        private void ChangeStatus(AccountStatus newStatus)
        {
            _status = newStatus;
        }


        //Проверка возможности проведения операций

        private bool CanOperate()
        {
            return _status == AccountStatus.Open;
        }


        //Пополнение счета

        public void Deposit(decimal amount)
        {
            if (!CanOperate()) return;
            if (amount <= 0) return;
            _balance += amount;
        }


        //Снятие со счета

        public void Withdraw(decimal amount)
        {
            if (!CanOperate()) return;
            if (amount <= 0) return;

            if (amount > _balance)
            {
                //Недостаточно средств — блокируем
                ChangeStatus(AccountStatus.Blocked);
                return;
            }

            _balance -= amount;
        }


        //Перевод средств

        public void Transfer(BankAccount other, decimal amount)
        {
            if (!CanOperate()) return;
            if (!other.CanOperate()) return;
            if (amount <= 0) return;

            if (amount > _balance)
            {
                ChangeStatus(AccountStatus.Blocked);
                return;
            }

            _balance -= amount;
            other._balance += amount;
        }


        //Блокировка

        public void Block()
        {
            ChangeStatus(AccountStatus.Blocked);
        }


        //Разблокировка

        public void Unblock()
        {
            ChangeStatus(AccountStatus.Open);
        }


        //Формирование строки вывода информации о счёте

        public string ShowAccount()
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("=== Банковский счёт ===");
            sb.AppendLine("Номер счёта: " + _accountNumber);
            sb.AppendLine("Дата открытия: " + _openDate.ToString("dd.MM.yyyy"));
            sb.AppendLine("Статус: " + _status);
            sb.AppendLine("Баланс: " + _balance);
            sb.AppendLine("Владелец:");
            sb.AppendLine(_owner.ShowClient());
            return sb.ToString();
        }


        //Конструктор по умолчанию
        public BankAccount()
        {
            _accountNumber = "0000000000";
            _openDate = DateTime.Now;
            _owner = new Client();
            _balance = 0;
            _status = AccountStatus.Open;
        }

        //Конструктор с номером и владельцем
        public BankAccount(string number, Client owner)
        {
            _accountNumber = number;
            _openDate = DateTime.Now;
            _owner = owner;
            _balance = 0;
            _status = AccountStatus.Open;
        }

        //Конструктор с номером, владельцем и стартовым балансом
        public BankAccount(string number, Client owner, decimal startBalance)
        {
            _accountNumber = number;
            _openDate = DateTime.Now;
            _owner = owner;
            _balance = startBalance;
            _status = AccountStatus.Open;
        }
    }
}
