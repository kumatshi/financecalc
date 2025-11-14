using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp5;

    class Person
{
    public string FullName { get; set; }
    public DateTime BirthDate { get; set; }

    public Person(string fullName, DateTime birthDate)
    {
        FullName = fullName;
        BirthDate = birthDate;
    }

    public override string ToString()
    {
        return $"{FullName} ({BirthDate:dd-MM-yyyy})";
    }
}