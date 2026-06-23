
using System;
using System.Collections.Generic;
namespace PlannerUI.Models;

public static class AppState
{
    public static TaskManager TaskManager { get; } = new();
}
public class TaskManager
{
   public static bool AddingTasks {get; set;}
    public static string Message {get; set;} = "";
         public  List<Week> days = new List<Week>
    {
        new Week("Måndag",false, false),
        new Week("Tisdag",false, false),
        new Week("Onsdag",false, false),
        new Week("Torsdag",false, true),
        new Week("Fredag",false, true),
        new Week("Lördag",true, true),
        new Week("Söndag",true, true)
    };
  

   

    public record ActionAndMessage(Tasks? NewTask, string message);
   public  ActionAndMessage AddTask(string name,
    TimeSpan duration,
     string location,
      int day)
    {









        Tasks NewTask = new Tasks(name, duration,location);
        

        if(NewTask.Duration > days[day].MaxValue)
        {
            return new ActionAndMessage
            (
                null,
                "Din List Är Full!"
            );
        }

        days[day].MaxValue -= NewTask.Duration;

        days[day].Todo.Add(NewTask);

        


        return new ActionAndMessage(NewTask, "Task lades till!");
    }



    public  void TaskMenu()
    {

            



        int num = 1;
        Console.WriteLine("Vilken dag vill du lägga till en task i?");
        Console.WriteLine("________________________________________");

        
        
           foreach(Week days in days)
        {
              Console.WriteLine($"{num}.{days.Name}");
            num++;


        }
     Console.WriteLine("________________________________________");
     Console.WriteLine("Nummer:");
      int day =  int.Parse(Console.ReadLine()!);
      while(day <= 0 || day > 7)
        {
        Console.WriteLine("Fel!: Välj ett nummer från 1-7.");

            day =  int.Parse(Console.ReadLine()!);
        }
    
               day -=1;

        Console.WriteLine($"{days[day].Name}");





        while(TaskManager.AddingTasks == true){


        Console.WriteLine("________________________________________");
        Console.WriteLine("Namn på aktivitet?:");
       string? task =  Console.ReadLine();
      Console.WriteLine("________________________________________");
      Console.WriteLine("Plats?:");
        string? location =  Console.ReadLine();
           Console.WriteLine("________________________________________");
      Console.WriteLine("Hur länge?: ex. 01:30");
        string? time =  Console.ReadLine();
       var duration =  TaskManager.TimeParser(time);


      var addedtask =  AddTask(task, duration, location, day);
           Console.WriteLine("______________________________________");
           Console.WriteLine($"|Vill du skapa aktiviteten: {task}");
           Console.WriteLine($"|Dag: {days[day].Name}");
           Console.WriteLine($"|plats:{location}");
           Console.WriteLine($"|pågår:{duration}t");
         string? YesNo = Console.ReadLine();

      if(YesNo == "ja")
        {
           
              Console.WriteLine($"{addedtask.message}");
           if(addedtask.NewTask != null)
        {
            Console.WriteLine($"{addedtask.NewTask.Name} har lagts till på {days[day].Name}");



        }
            else
            {
                                Console.WriteLine("Skapa task blev raderad!"); 


            }



        



        }


                Console.WriteLine("________________________________________"); 
                Console.WriteLine("|Välj");
                Console.WriteLine($"|1.Lägg till en ny task för {days[day].Name}");
                Console.WriteLine("|2.Start sidan");
              string? nav =  Console.ReadLine();

              if(nav == "1")
              AddingTasks = true;
            else
            {
                              AddingTasks = false;

            }




        }

         

               




    }



    static TimeSpan TimeParser(string input)

    {
        string[] parts = input.Split(":");
        int hours = int.Parse(parts[0]);
        int minutes = int.Parse(parts[1]);

            return new TimeSpan(hours, minutes, 0);


        

    }







    









}
