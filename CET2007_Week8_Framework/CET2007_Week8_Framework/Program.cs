
using System;
using System.Collections.Generic;

/// <summary>
/// Represents a patient in the Patient Triage System.
/// Implements IComparable to sort patients alphabetically by name.
/// </summary>
public class Patient : IComparable<Patient>
{
    /// <summary>
    /// Gets or sets the patient ID.
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Gets or sets the patient name.
    /// </summary>
    public string Name { get; set; }

    /// <summary>
    /// Gets or sets the patient severity level.
    /// </summary>
    public int Severity { get; set; }

    /// <summary>
    /// Initializes a patient with an ID, name and severity.
    /// </summary>
    public Patient(int id, string name, int severity)
    {
        Id = id;
        Name = name;
        Severity = severity;
    }

    /// <summary>
    /// Returns the patient's details as a formatted string.
    /// </summary>
    public override string ToString()
    {
        return $"ID: {Id}, Name: {Name}, Severity: {Severity}";
    }

    /// <summary>
    /// Compares patients alphabetically by name, ignoring case.
    /// </summary>
    public int CompareTo(Patient other)
    {
        if (other == null)
            return 1;

        return string.Compare(
            this.Name,
            other.Name,
            StringComparison.OrdinalIgnoreCase);
    }
}

/// <summary>
/// Contains the main menu and algorithms for the Patient Triage System.
/// </summary>
internal class Program
{
    /// <summary>
    /// Main entry point of the application.
    /// </summary>
    static void Main(string[] args)
    {
        List<Patient> patients = new List<Patient>();

        patients.Add(new Patient(101, "Alice J.", 4));
        patients.Add(new Patient(205, "Mark A.", 2));
        patients.Add(new Patient(302, "Sara L.", 5));
        patients.Add(new Patient(150, "John C.", 3));

        Console.WriteLine("=== Patient Triage System ===");
        Console.WriteLine("\nInitial Patient List:");
        ShowAllPatients(patients);

        bool running = true;

        while (running)
        {
            Console.WriteLine("\n=== Patient Triage System - Menu ===");
            Console.WriteLine("1) Show all patients");
            Console.WriteLine("2) Search patient by Name (Linear Search)");
            Console.WriteLine("3) Sort by ID (Bubble Sort)");
            Console.WriteLine("4) Search patient by ID (Binary Search)");
            Console.WriteLine("5) Sort by Severity (Insertion Sort, high to low)");
            Console.WriteLine("6) Sort by Name (Built-in Sort using IComparable)");
            Console.WriteLine("7) Add a new patient");
            Console.WriteLine("0) Exit");

            Console.Write("\nChoose: ");
            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    ShowAllPatients(patients);
                    break;

                case "2":
                    SearchByName(patients);
                    break;

                case "3":
                    BubbleSortById(patients);
                    Console.WriteLine("\nPatients sorted by ID (Bubble Sort):");
                    ShowAllPatients(patients);
                    break;

                case "4":
                    SearchById(patients);
                    break;

                case "5":
                    InsertionSortBySeverity(patients);
                    Console.WriteLine("\nPatients sorted by Severity (highest first):");
                    ShowAllPatients(patients);
                    break;

                case "6":
                    patients.Sort();
                    Console.WriteLine("\nPatients sorted by Name (Built-in Sort):");
                    ShowAllPatients(patients);
                    break;

                case "7":
                    AddPatient(patients);
                    break;

                case "0":
                    running = false;
                    Console.WriteLine("\nGoodbye!");
                    break;

                default:
                    Console.WriteLine("\nInvalid option. Please choose again.");
                    break;
            }
        }
    }

    /// <summary>
    /// Displays all patients in the list.
    /// </summary>
    private static void ShowAllPatients(List<Patient> patients)
    {
        foreach (Patient patient in patients)
        {
            Console.WriteLine(patient);
        }
    }

    /// <summary>
    /// Searches for a patient by name using linear search.
    /// The search ignores uppercase and lowercase differences.
    /// Time complexity: O(n).
    /// </summary>
    private static void SearchByName(List<Patient> patients)
    {
        Console.Write("\nEnter a patient name to search: ");
        string searchName = Console.ReadLine();

        bool found = false;

        foreach (Patient patient in patients)
        {
            if (string.Equals(
                patient.Name,
                searchName,
                StringComparison.OrdinalIgnoreCase))
            {
                Console.WriteLine("\nPatient Found: " + patient);
                found = true;
                break;
            }
        }

        if (!found)
        {
            Console.WriteLine("\nPatient not found.");
        }
    }

    /// <summary>
    /// Sorts patients by ID in ascending order using bubble sort.
    /// Bubble sort has O(n²) time complexity.
    /// </summary>
    private static void BubbleSortById(List<Patient> patients)
    {
        int n = patients.Count;

        // Bubble sort has O(n²) time complexity.
        for (int i = 0; i < n - 1; i++)
        {
            for (int j = 0; j < n - i - 1; j++)
            {
                if (patients[j].Id > patients[j + 1].Id)
                {
                    Patient temp = patients[j];
                    patients[j] = patients[j + 1];
                    patients[j + 1] = temp;
                }
            }
        }
    }

    /// <summary>
    /// Searches for a patient by ID using binary search.
    /// The list is sorted by ID before searching.
    /// Binary search has O(log n) time complexity.
    /// </summary>
    private static void SearchById(List<Patient> patients)
    {
        // Binary search requires the list to be sorted by ID first.
        BubbleSortById(patients);

        Console.Write("\nEnter an ID to search (Binary Search): ");

        int searchId;

        if (!int.TryParse(Console.ReadLine(), out searchId))
        {
            Console.WriteLine("\nInvalid ID. Please enter a number.");
            return;
        }

        int low = 0;
        int high = patients.Count - 1;

        // Binary search has O(log n) time complexity.
        while (low <= high)
        {
            int mid = low + (high - low) / 2;

            if (patients[mid].Id == searchId)
            {
                Console.WriteLine("\nFound: " + patients[mid]);
                return;
            }
            else if (patients[mid].Id < searchId)
            {
                low = mid + 1;
            }
            else
            {
                high = mid - 1;
            }
        }

        Console.WriteLine("\nPatient not found.");
    }

    /// <summary>
    /// Sorts patients by severity in descending order using insertion sort.
    /// Highest severity appears first.
    /// </summary>
    private static void InsertionSortBySeverity(List<Patient> patients)
    {
        for (int i = 1; i < patients.Count; i++)
        {
            Patient key = patients[i];
            int j = i - 1;

            while (j >= 0 && patients[j].Severity < key.Severity)
            {
                patients[j + 1] = patients[j];
                j--;
            }

            patients[j + 1] = key;
        }
    }

    /// <summary>
    /// Adds a new patient to the patient list.
    /// </summary>
    private static void AddPatient(List<Patient> patients)
    {
        Console.WriteLine("\n=== Add New Patient ===");

        Console.Write("Enter ID: ");
        int id;

        if (!int.TryParse(Console.ReadLine(), out id) || id <= 0)
        {
            Console.WriteLine("Invalid ID.");
            return;
        }

        foreach (Patient patient in patients)
        {
            if (patient.Id == id)
            {
                Console.WriteLine("This patient ID already exists.");
                return;
            }
        }

        Console.Write("Enter Name: ");
        string name = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(name))
        {
            Console.WriteLine("Patient name cannot be empty.");
            return;
        }

        Console.Write("Enter Severity (1-5): ");
        int severity;

        if (!int.TryParse(Console.ReadLine(), out severity) ||
            severity < 1 || severity > 5)
        {
            Console.WriteLine("Severity must be between 1 and 5.");
            return;
        }

        Patient newPatient = new Patient(id, name, severity);
        patients.Add(newPatient);

        Console.WriteLine("\nPatient added successfully!");
        Console.WriteLine(newPatient);
    }
}
