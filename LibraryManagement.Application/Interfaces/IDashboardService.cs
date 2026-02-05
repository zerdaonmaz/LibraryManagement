using LibraryManagement.Application.DTOs;

namespace LibraryManagement.Application.Interfaces
{
    public interface IDashboardService
    {
        DashboardDto GetDashboardData();
    }
}