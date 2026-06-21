
using System;
using System.Collections.Generic;
namespace PlannerUI.Models;
public class Tasks
{

    public string Name {get; set;}
    public TimeSpan Duration {get; set;}

    public bool Active  {get; set;}

    public string Location {get; set;}




    public Tasks(string name, TimeSpan duration, string location)
    {
        Name = name;
        Duration = duration;
        Location = location;
        Active = true;
 

    }





}