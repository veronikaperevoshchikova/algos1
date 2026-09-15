// лабораторная работа: атд список
using System;
// using System.Collections.Generic;

// общее пространство имен для DataElement
namespace Common
{
    // класс DataElement - представляет элемент данных (имя и почтовый адрес)
    public class DataElement
    {
        // поля: _name (char[20]), _address (char[50])
        private char[] _name = new char[20];
        private char[] _address = new char[50];

        // конструктор DataElement(string name, string address) - преобразует строки в char[]
        public DataElement(string name, string address)
        {
            // заполняем нулями
            for (int i = 0; i < 20; i++) _name[i] = '\0';
            for (int i = 0; i < 50; i++) _address[i] = '\0';

            // копируем имя
            if (!string.IsNullOrEmpty(name))
            {
                for (int i = 0; i < Math.Min(name.Length, 20); i++)
                    _name[i] = name[i];
            }

            // копируем адрес
            if (!string.IsNullOrEmpty(address))
            {
                for (int i = 0; i < Math.Min(address.Length, 50); i++)
                    _address[i] = address[i];
            }
        }

        // свойство Name (только get) - возвращает строку
        public string Name
        {
            get
            {
                string result = "";
                for (int i = 0; i < 20 && _name[i] != '\0'; i++)
                    result += _name[i];
                return result;
            }
        }

        // свойство Address (только get) - возвращает строку
        public string Address
        {
            get
            {
                string result = "";
                for (int i = 0; i < 50 && _address[i] != '\0'; i++)
                    result += _address[i];
                return result;
            }
        }

        // метод Equals - посимвольное сравнение char[]
        public override bool Equals(object obj)
        {
            if (obj == null || !(obj is DataElement))
                return false;

            DataElement other = (DataElement)obj;

            // сравниваем имена
            for (int i = 0; i < 20; i++)
            {
                if (_name[i] != other._name[i])
                    return false;
                if (_name[i] == '\0' && other._name[i] == '\0')
                    break;
            }

            // сравниваем адреса
            for (int i = 0; i < 50; i++)
            {
                if (_address[i] != other._address[i])
                    return false;
                if (_address[i] == '\0' && other._address[i] == '\0')
                    break;
            }

            return true;
        }

        // метод GetHashCode - на основе Name + Address
        public override int GetHashCode()
        {
            return (Name + Address).GetHashCode();
        }

        // метод ToString - возвращает "имя: {Name}, адрес: {Address}"
        public override string ToString()
        {
            return $"имя: {Name}, адрес: {Address}";
        }
    }
}