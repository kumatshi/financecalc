using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GenealogyTree;

namespace GenealogyTree;
 
    class Person
{
    public string FullName { get; set; }
    public DateOnly BirthDate { get; set; }
    public DateOnly DeathDate { get; set; }

    public Person(string fullName, string birthDate, string deathDate = "01-01-0001")
    {
        FullName = fullName;
        BirthDate = DateOnly.ParseExact(birthDate, "dd-MM-yyyy");
        DeathDate = DateOnly.ParseExact(deathDate, "dd-MM-yyyy");
    }

    public bool IsAlive() => DeathDate == DateOnly.MinValue;
    public int GetAge() => IsAlive() ? 0 : DeathDate.Year - BirthDate.Year;
    public int GetCentury() => (BirthDate.Year - 1) / 100 + 1;

    public override string ToString()
    {
        return $"{FullName} (р. {BirthDate:dd-MM-yyyy}, {(IsAlive() ? "жив" : $"ум. {DeathDate:dd-MM-yyyy}")})";
    }
}