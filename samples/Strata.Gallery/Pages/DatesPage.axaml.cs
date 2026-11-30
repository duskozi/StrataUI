using Avalonia.Controls;
using Avalonia.Markup.Xaml;

namespace Strata.Gallery.Pages;

public partial class DatesPage : UserControl
{
    public DatesPage()
    {
        AvaloniaXamlLoader.Load(this);
        var today = DateTime.Today;
        var calendar = this.GetControl<Calendar>("MonthCalendar");
        calendar.SelectedDate = today.AddDays(today.Day > 20 ? -3 : 3);
        calendar.BlackoutDates.Add(new CalendarDateRange(today.AddDays(today.Day > 20 ? -6 : 6)));
        this.GetControl<CalendarDatePicker>("CalendarPicker").SelectedDate = today;
        this.GetControl<DatePicker>("DatePick").SelectedDate = today;
        this.GetControl<TimePicker>("TimePick").SelectedTime = new TimeSpan(14, 30, 0);
        this.GetControl<TimePicker>("TimePick12").SelectedTime = new TimeSpan(9, 5, 30);
    }
}
