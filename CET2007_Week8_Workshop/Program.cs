
using System;
using System.Collections.Generic;

/// <summary>
/// Represents a patient in the Patient Triage System.
/// </summary>
public class Patient
{
    /// <summary>
    /// Gets the unique ID of the patient.
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Gets the name of the patient.
    /// </summary>
    public string Name { get; set; }

    /// <summary>
    /// Gets the severity level of the patient.
    /// </summary>
    public int Severity { get; set; }

    /// <summary>
    /// Initializes a new patient with the given details.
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
}

internal class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("=== Patient Triage System - Exercise 1 ===");

        List<Patient> patients = new List<Patient>();

        patients.Add(new Patient(101, "Alice", 4));
        patients.Add(new Patient(205, "Lona", 2));
        patients.Add(new Patient(302, "Sara", 5));

        Console.WriteLine("\nInitial Patient List:");

        foreach (Patient patient in patients)
        {
            Console.WriteLine(patient);
        }

        Console.WriteLine("\nExercise 1 completed!");
        Console.ReadLine();
    }
}
