using System;
using System.Collections.Generic;
namespace PlannerUI.Models;

public class Week
{
    public string Name {get; set;}
    public TimeSpan MaxValue {get; set;}


    public TimeSpan Pendling {get; set;}
    public List<Tasks> Todo{ get; set; } = new();


    public TimeSpan Sleep = new TimeSpan(7,0,0);

    public int Hunger {get; set;}


    public int Prayer{get; set;}

  public List<Week> WeekDays { get; set; } = new();







    public bool IsWeekend {get; set;}

    public bool WorkFromHome{get; set;}

    
    

    public Week(string name,bool isWeekend, bool workFromHome)
    {
        Name = name;
        IsWeekend = isWeekend;
        WorkFromHome = workFromHome;
       





        


     
        



        if(IsWeekend)
           WorkFromHome = false;
        
        if(!WorkFromHome && !IsWeekend)
            Pendling = new TimeSpan(1,30,0);
        



        

        
        


              
              
        MaxValue = TimeSpan.FromHours(24) - Sleep - Pendling;
        

    }



    public  void WeekInMenu(TaskManager taskManager)
    {
        Console.WriteLine("Vilken dag vill du se?");

        foreach(Week days in  taskManager.days)
         Console.WriteLine(days.Name);

        int day = int.Parse(Console.ReadLine()!);
          while(day <= 0 || day > 7)
        {
        Console.WriteLine("Fel!: Välj ett nummer från 1-7.");

            day =  int.Parse(Console.ReadLine()!);
        }
    
               day -=1;

                Console.WriteLine("        ");

        Console.WriteLine("___________________________________________");

        Console.WriteLine($"Dag: {taskManager.days[day].Name}");
        Console.WriteLine("___________________________________________");
        if (taskManager.days[day].WorkFromHome || taskManager.days[day].IsWeekend)
        {
            Console.WriteLine("|Vakna 08:00");
            Console.WriteLine("|Jobba hemma");

        }
        else
        {
            Console.WriteLine("|Vakna 07:00");
            Console.WriteLine("|Gör sig redo 1h");
            Console.WriteLine($"|{taskManager.days[day].Pendling/2} pendling");
            Console.WriteLine("|Jobba på plats");
        }

        foreach (Tasks tasks in taskManager.days[day].Todo)
        {
                        Console.WriteLine($"|{tasks.Name}");


        }

            Console.WriteLine("________________________________________");

        Console.WriteLine("Click Enter för att gå tillbaka");
        Console.ReadKey();









      




        



        




    }




    






}
