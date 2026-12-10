using System;
using System.Collections.Generic;
using System.Net.NetworkInformation;

class Program
{
    static Dictionary<string, int> clients = new Dictionary<string, int>();
    static Dictionary<string, string> subscriptions = new Dictionary<string, string>();
    static Dictionary<string, List<string>> programs = new Dictionary<string, List<string>>();
    static Dictionary<string, string> clientPrograms = new Dictionary<string, string>();
    static Dictionary<string, List<int>> statistics = new Dictionary<string, List<int>> ();

    static void Main()
    {
        int choice;

        do
        {
            Console.WriteLine("\n1. Add client");
            Console.WriteLine("2. Delete client");
            Console.WriteLine("3. Show clients");
            Console.WriteLine("4. Add program");
            Console.WriteLine("5. Delete program");
            Console.WriteLine("6. Show programs");
            Console.WriteLine("7. Register client to program");
            Console.WriteLine("8. Record exercise");
            Console.WriteLine("9. View statistics");
            Console.WriteLine("0. Exit");

            choice = int.Parse(Console.ReadLine());

            switch (choice)
            {
                case 1:
                    Console.Write("Name: ");
                    string name = Console.ReadLine();

                    Console.Write("Age: ");
                    int age = int.Parse(Console.ReadLine());

                    if (age >= 14)
                    {
                        Console.Write("Subscription (monthly/yearly): ");
                        string sub = Console.ReadLine();

                        clients[name] = age;
                        subscriptions[name] = sub;
                        statistics[name] = new List<int>();
                    }
                    else
                        Console.WriteLine("Age must be at least 14!");

                    break;

                case 2:
                    Console.Write("Client name: ");
                    name = Console.ReadLine();

                    clients.Remove(name);
                    subscriptions.Remove(name);
                    clientPrograms.Remove(name);
                    statistics.Remove(name);
                    break;

                case 3:
                    foreach (var c in clients)
                    {
                        Console.WriteLine(c.Key + " - " + c.Value + " years - " + subscriptions[c.Key]);
                    }
                    break;

                case 4:
                    Console.Write("Program name: ");
                    string program = Console.ReadLine();

                    List<string> exercises = new List<string>();

                    Console.Write("Number of exercises: ");
                    int n = int.Parse(Console.ReadLine());

                    for (int i = 0; i < n; i++)
                    {
                        Console.Write("Exercise: ");
                        exercises.Add(Console.ReadLine());
                    }

                    programs[program] = exercises;
                    break;

                case 5:
                    Console.Write("Program name: ");
                    program = Console.ReadLine();

                    programs.Remove(program);
                    break;

                case 6:
                    foreach (var p in programs)
                    {
                        Console.WriteLine("Program: " + p.Key);

                        foreach (string exercise in p.Value)
                            Console.WriteLine(exercise);
                    }
                    break;

                case 7:
                    Console.Write("Client name: ");
                    name = Console.ReadLine();

                    Console.Write("Program name: ");
                    program = Console.ReadLine();

                    if (clients.ContainsKey(name) && programs.ContainsKey(program))
                    {
                        clientPrograms[name] = program;
                        Console.WriteLine("Client registered!");
                    }
                    else
                    {
                        Console.WriteLine("Client or program not found!");
                    }

                    break;
                case 8:
                    Console.Write("Client name: ");
                    name = Console.ReadLine();
                    if (!clients.ContainsKey(name))
                    {
                        Console.WriteLine("Client not found!");
                        break;
                    }

                    int duration;
                    try
                    {
                        Console.Write("Exercise duration (minutes): ");
                        duration = int.Parse(Console.ReadLine());
                        if (duration < 1)
                        {
                            throw new InvalidOperationException();
                        }
                    }
                    catch
                    {
                        Console.WriteLine("Not a valid number.");
                        break;
                    }
                    statistics[name].Add(duration);
                    
                    break;
                case 9:
                    string mostActive = "";
                    int mostActiveMinutes = 0;
                    List<string> with0exercise = new List<string>();
                    Dictionary<string, int> ranked = new  Dictionary<string, int>();
                    foreach (var (key, value) in statistics)
                    {
                        try
                        {
                            Console.WriteLine(
                                $"Клиент: {key}; брой тренировки: {value.Count}, средна продължителност: {value.Average()}");
                        }
                        catch
                        {
                            Console.WriteLine($"Клиент: {key}; брой тренировки: {value.Count}, средна продължителност: 0");
                        }

                        int sum = value.Sum();
                        if (sum >= mostActiveMinutes)
                        {
                            mostActiveMinutes = sum;
                            mostActive = key;
                        }
                        ranked.Add(key, value.Sum());
                        if (value.Count == 0)
                        {
                            with0exercise.Add(key);
                        }
                    }
                    Console.WriteLine();
                    Console.WriteLine("Клиенти с 0 тренировки:");
                    foreach (string i in with0exercise)
                    {
                        Console.WriteLine(i);
                    }
                    Console.WriteLine();
                    Console.WriteLine($"Най-активен клиент: {mostActive}");
                    Console.WriteLine();
                    Console.WriteLine("Всички клиенти, подредени по брой минути прекарани във фитнеса:");
                    ranked = ranked.OrderByDescending(x => x.Value).ToDictionary(k => k.Key, v => v.Value);
                    foreach (var (key, value) in ranked)
                    {
                        Console.WriteLine($"{key}: {value} минути");
                    }

                    break;
            }
                

        } while (choice != 0);
    }
}