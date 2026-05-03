using System.Globalization;

namespace OnlineLawyer.Application.Common.Tool;

public static class MyTool
{
   
    public static string PersianCalender(this DateTime date)
    {
        
        var pc = new PersianCalendar();
        return pc.GetYear(date) + "/" + pc.GetMonth(date).ToString("00")
            + "/" + pc.GetDayOfMonth(date).ToString("00");

    }

    public static string BoolToString(this bool isCompleted)
    {
        if (isCompleted == true)
        {
            return "انجام شده";
        }
        else
        {
            return "انجام نشده";
        }
      
    }
   
}
