using Microsoft.EntityFrameworkCore;
using PatientRegistry.Data;
using PatientRegistry.Data.Entities;

namespace PatientRegistry;

public class Program
{
    public static void Main(string[] args)
    {
        Console.WriteLine("Welcome to the Patient Registry!");

        PrepareDatabase();

        bool running = true;
        while (running)
        {
            try
            {
                ShowMenu();

                Console.Write("Select an option (0-5): ");
                int option;
                if (!int.TryParse(Console.ReadLine(), out option))
                {
                    option = -1;
                }

                switch (option)
                {
                    case 1:
                        AddPatient();
                        break;
                    case 2:
                        ListPatients();
                        Pause();
                        break;
                    case 3:
                        SearchPatient();
                        break;
                    case 4:
                        EditPatient();
                        break;
                    case 5:
                        DeletePatient();
                        break;
                    case 0:
                        running = false;
                        Console.WriteLine("\nThank you for using the Patient Registry. Goodbye!");
                        break;
                    default:
                        Console.WriteLine("\n[Error] Invalid option. Please choose a number from 0 to 5.");
                        Pause();
                        break;
                }
            }
            catch (Exception error)
            {
                Console.WriteLine("\n[Error] Something went wrong: " + error.Message);
                Pause();
            }
        }
    }

    private static void PrepareDatabase()
    {
        try
        {
            using (DataContext context = new DataContext())
            {
                context.Database.EnsureCreated();

                if (!context.Patients.Any())
                {
                    context.Patients.Add(new Patient
                    {
                        DocumentId = "001-1990-A",
                        FirstName = "Ana",
                        LastName = "Martinez",
                        BirthDate = new DateTime(1990, 5, 14),
                        Gender = "Female",
                        Phone = "809-555-0101",
                        Email = "ana@example.com",
                        Address = "Santo Domingo"
                    });
                    context.Patients.Add(new Patient
                    {
                        DocumentId = "002-1985-B",
                        FirstName = "Luis",
                        LastName = "Perez",
                        BirthDate = new DateTime(1985, 11, 2),
                        Gender = "Male",
                        Phone = "809-555-0102",
                        Email = "luis@example.com",
                        Address = "Santiago"
                    });
                    context.SaveChanges();
                }
            }
        }
        catch (Exception error)
        {
            Console.WriteLine("[Warning] Could not connect to the database: " + error.Message);
            Pause();
        }
    }

    private static void ShowMenu()
    {
        Console.WriteLine();
        Console.WriteLine("===========================================");
        Console.WriteLine("             PATIENT REGISTRY");
        Console.WriteLine("===========================================");
        Console.WriteLine("1. Add patient");
        Console.WriteLine("2. List patients");
        Console.WriteLine("3. Search patient");
        Console.WriteLine("4. Edit patient");
        Console.WriteLine("5. Delete patient");
        Console.WriteLine("-------------------------------------------");
        Console.WriteLine("0. Exit");
    }

    private static void AddPatient()
    {
        Console.WriteLine("\n--- Add patient ---");

        string documentId = ReadRequiredText("Document id: ");

        using (DataContext context = new DataContext())
        {
            if (context.Patients.Any(p => p.DocumentId == documentId))
            {
                Console.WriteLine("\n[Error] A patient with document '" + documentId + "' already exists.");
                Pause();
                return;
            }

            Patient patient = new Patient();
            patient.DocumentId = documentId;
            patient.FirstName = ReadRequiredText("First name: ");
            patient.LastName = ReadRequiredText("Last name: ");
            patient.BirthDate = ReadDate("Birth date (YYYY-MM-DD): ");
            patient.Gender = ReadOptionalText("Gender (optional): ");
            patient.Phone = ReadOptionalText("Phone (optional): ");
            patient.Email = ReadOptionalText("Email (optional): ");
            patient.Address = ReadOptionalText("Address (optional): ");

            context.Patients.Add(patient);
            context.SaveChanges();

            Console.WriteLine("\nPatient '" + patient.FullName() + "' added with id " + patient.Id + ".");
        }
        Pause();
    }

    private static void ListPatients()
    {
        Console.WriteLine("\n=== Patient list ===");
        using (DataContext context = new DataContext())
        {
            List<Patient> patients = context.Patients.OrderBy(p => p.Id).ToList();
            if (patients.Count == 0)
            {
                Console.WriteLine("(There are no registered patients.)");
                return;
            }

            foreach (Patient patient in patients)
            {
                Console.WriteLine(patient);
            }
            Console.WriteLine("-------------------------------------------");
            Console.WriteLine("Total patients: " + patients.Count);
        }
    }

    private static void SearchPatient()
    {
        Console.WriteLine("\n--- Search patient ---");
        Console.WriteLine("1. By document id");
        Console.WriteLine("2. By name");
        Console.WriteLine("3. By gender");
        int criterion = ReadInt("Select a criterion (1-3): ", 1, 3);

        using (DataContext context = new DataContext())
        {
            List<Patient> results;
            if (criterion == 1)
            {
                string text = ReadRequiredText("Type part of the document id: ");
                results = context.Patients.Where(p => p.DocumentId.Contains(text)).OrderBy(p => p.Id).ToList();
            }
            else if (criterion == 2)
            {
                string text = ReadRequiredText("Type part of the name: ");
                results = context.Patients
                    .Where(p => p.FirstName.Contains(text) || p.LastName.Contains(text))
                    .OrderBy(p => p.Id).ToList();
            }
            else
            {
                string text = ReadRequiredText("Type the gender: ");
                results = context.Patients.Where(p => p.Gender.Contains(text)).OrderBy(p => p.Id).ToList();
            }

            if (results.Count == 0)
            {
                Console.WriteLine("\nNo patients were found with that criterion.");
            }
            else
            {
                foreach (Patient patient in results)
                {
                    Console.WriteLine(patient);
                }
                Console.WriteLine("\n" + results.Count + " patient(s) found.");
            }
        }
        Pause();
    }

    private static void EditPatient()
    {
        Console.WriteLine();
        ListPatients();

        int id = ReadInt("\nEnter the patient id to edit (0 to cancel): ", 0, int.MaxValue);
        if (id == 0)
        {
            Console.WriteLine("Operation cancelled.");
            Pause();
            return;
        }

        using (DataContext context = new DataContext())
        {
            Patient patient = context.Patients.FirstOrDefault(p => p.Id == id);
            if (patient == null)
            {
                Console.WriteLine("[Error] There is no patient with id " + id + ".");
                Pause();
                return;
            }

            Console.WriteLine("\nLeave a field empty and press ENTER to keep the current value.");

            string newDocument = ReadTextOrKeep("Document id [" + patient.DocumentId + "]: ", patient.DocumentId);
            if (context.Patients.Any(p => p.DocumentId == newDocument && p.Id != id))
            {
                Console.WriteLine("\n[Error] Another patient already uses document '" + newDocument + "'. No changes were made.");
                Pause();
                return;
            }
            patient.DocumentId = newDocument;

            patient.FirstName = ReadTextOrKeep("First name [" + patient.FirstName + "]: ", patient.FirstName);
            patient.LastName = ReadTextOrKeep("Last name [" + patient.LastName + "]: ", patient.LastName);
            patient.BirthDate = ReadDateOrKeep("Birth date [" + patient.BirthDate.ToString("yyyy-MM-dd") + "]: ", patient.BirthDate);
            patient.Gender = ReadTextOrKeep("Gender [" + (patient.Gender == null ? "" : patient.Gender) + "]: ", patient.Gender);
            patient.Phone = ReadTextOrKeep("Phone [" + (patient.Phone == null ? "" : patient.Phone) + "]: ", patient.Phone);
            patient.Email = ReadTextOrKeep("Email [" + (patient.Email == null ? "" : patient.Email) + "]: ", patient.Email);
            patient.Address = ReadTextOrKeep("Address [" + (patient.Address == null ? "" : patient.Address) + "]: ", patient.Address);

            context.Patients.Update(patient);
            context.SaveChanges();
            Console.WriteLine("\nPatient updated.");
        }
        Pause();
    }

    private static void DeletePatient()
    {
        Console.WriteLine();
        ListPatients();

        int id = ReadInt("\nEnter the patient id to delete (0 to cancel): ", 0, int.MaxValue);
        if (id == 0)
        {
            Console.WriteLine("Operation cancelled.");
            Pause();
            return;
        }

        using (DataContext context = new DataContext())
        {
            Patient patient = context.Patients.FirstOrDefault(p => p.Id == id);
            if (patient == null)
            {
                Console.WriteLine("[Error] There is no patient with id " + id + ".");
                Pause();
                return;
            }

            Console.Write("Are you sure you want to delete '" + patient.FullName() + "'? 1. Yes, 2. No: ");
            int confirm = ReadInt("", 1, 2);
            if (confirm != 1)
            {
                Console.WriteLine("Operation cancelled.");
                Pause();
                return;
            }

            context.Patients.Remove(patient);
            context.SaveChanges();
            Console.WriteLine("\nPatient '" + patient.FullName() + "' deleted.");
        }
        Pause();
    }

    private static string ReadText()
    {
        string input = Console.ReadLine();
        if (input == null)
        {
            return "";
        }
        return input.Trim();
    }

    private static string ReadOptionalText(string message)
    {
        Console.Write(message);
        return ReadText();
    }

    private static string ReadRequiredText(string message)
    {
        while (true)
        {
            Console.Write(message);
            string text = ReadText();
            if (text != "")
            {
                return text;
            }
            Console.WriteLine("[Error] This field is required. Please try again.");
        }
    }

    private static int ReadInt(string message, int minimum, int maximum)
    {
        while (true)
        {
            Console.Write(message);
            string input = ReadText();
            try
            {
                int value = int.Parse(input);
                if (value < minimum)
                {
                    Console.WriteLine("[Error] The value cannot be less than " + minimum + ".");
                }
                else if (value > maximum)
                {
                    Console.WriteLine("[Error] The value cannot be greater than " + maximum + ".");
                }
                else
                {
                    return value;
                }
            }
            catch (FormatException)
            {
                Console.WriteLine("[Error] Invalid input. You must type a whole number.");
            }
            catch (OverflowException)
            {
                Console.WriteLine("[Error] The number is too large.");
            }
        }
    }

    private static DateTime ReadDate(string message)
    {
        while (true)
        {
            Console.Write(message);
            string input = ReadText();
            try
            {
                DateTime value = DateTime.Parse(input);
                if (value > DateTime.Today)
                {
                    Console.WriteLine("[Error] The birth date cannot be in the future.");
                }
                else
                {
                    return value;
                }
            }
            catch (FormatException)
            {
                Console.WriteLine("[Error] Invalid date. Use the format YYYY-MM-DD.");
            }
        }
    }

    private static DateTime ReadDateOrKeep(string message, DateTime currentValue)
    {
        while (true)
        {
            Console.Write(message);
            string input = ReadText();
            if (input == "")
            {
                return currentValue;
            }
            try
            {
                DateTime value = DateTime.Parse(input);
                if (value > DateTime.Today)
                {
                    Console.WriteLine("[Error] The birth date cannot be in the future.");
                }
                else
                {
                    return value;
                }
            }
            catch (FormatException)
            {
                Console.WriteLine("[Error] Invalid date. Use the format YYYY-MM-DD.");
            }
        }
    }

    private static string ReadTextOrKeep(string message, string currentValue)
    {
        Console.Write(message);
        string text = ReadText();
        if (text == "")
        {
            return currentValue;
        }
        return text;
    }

    private static void Pause()
    {
        Console.WriteLine("\nPress ENTER to continue...");
        Console.ReadLine();
    }
}
