using System;
using System.Collections.Generic;
using System.Linq;

namespace LibraryLib
{
    public class LibraryFunctions
    {
        private string Name;
        private string chiefLibrarian;
        private List<string> staffLibrary;

        public LibraryFunctions()
        {

            Name = "Городская библиотека г. Чита";
            chiefLibrarian = "Иванова Мария Петровна";

            staffLibrary = new List<string>
            {
                "Петров П.С.",
                "Сидорова А.В.",
                "Козлов И.Д.",
                "Иванова М.П."
            };
        }

        public string GetChiefLibrarian()
        {
            return chiefLibrarian;
        }

        public string GetLibraryName()
        {
            return Name;
        }
        public bool SetChiefLibrarian(string fullName)
        {
            if (staffLibrary.Contains(fullName))
            {
                chiefLibrarian = fullName;
                return true;
            }
            return false;
        }

        public string GenerateBookCode(string category, int number)
        {
            return $"{category.ToUpper()}_{number}";
        }

        public List<string> GetStaff()
        {
            return new List<string>(staffLibrary);
        }

        public void AddStaff(string fullName)
        {
            if (!staffLibrary.Contains(fullName))
            {
                staffLibrary.Add(fullName);
            }
        }
    }
}
