using PlannerUI.Models;

namespace PlannerUI;

public static class AppState
{
    public static TaskManager TaskManager { get; } = new();
}
