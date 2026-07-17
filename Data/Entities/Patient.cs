namespace PatientRegistry.Data.Entities;

public class Patient : BaseEntity
{
    public string DocumentId { get; set; }
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public DateTime BirthDate { get; set; }
    public string Gender { get; set; }
    public string Phone { get; set; }
    public string Email { get; set; }
    public string Address { get; set; }

    public string FullName()
    {
        return FirstName + " " + LastName;
    }

    public int Age()
    {
        int age = DateTime.Today.Year - BirthDate.Year;
        if (BirthDate.Date > DateTime.Today.AddYears(-age))
        {
            age--;
        }
        return age;
    }

    public override string ToString()
    {
        string gender;
        if (Gender == null || Gender == "")
        {
            gender = "-";
        }
        else
        {
            gender = Gender;
        }

        return "[id " + Id + "] " + DocumentId + " | " + FullName() +
               " | Age: " + Age() +
               " | Gender: " + gender +
               " | Phone: " + (Phone == null ? "-" : Phone);
    }
}
