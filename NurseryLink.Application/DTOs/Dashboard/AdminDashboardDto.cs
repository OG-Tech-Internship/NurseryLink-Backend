namespace NurseryLink.Application.DTOs.Dashboard;

public class AdminDashboardDto
{
    public DateTime Date { get; set; }
    public int TotalStudents { get; set; }
    public int TotalTeachers { get; set; }        
    public int PresentToday { get; set; }
    public int FeverAlertsToday { get; set; }
    public int MealRefusalsToday { get; set; }
    public int TotalMealLogs { get; set; }        
    public int NotificationsSentToday { get; set; }
}