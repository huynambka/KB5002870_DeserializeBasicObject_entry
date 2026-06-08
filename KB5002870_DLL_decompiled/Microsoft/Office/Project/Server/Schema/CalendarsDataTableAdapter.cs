namespace Microsoft.Office.Project.Server.Schema;

public class CalendarsDataTableAdapter : CalendarsDataTableAdapterBase
{
	private CalendarDataSetAdapter calendarDataSetAdapter;

	private bool isResourceDataSet;

	public bool IsResourceDataSet => isResourceDataSet;

	public CalendarsDataTableAdapter(CalendarDataSet.CalendarsDataTable table, CalendarDataSetAdapter calendarDataSetAdapter)
		: base(table)
	{
		this.calendarDataSetAdapter = calendarDataSetAdapter;
	}

	public CalendarsDataTableAdapter(ResourceDataSet.ResourcesDataTable table, CalendarDataSetAdapter calendarDataSetAdapter)
		: base(table)
	{
		this.calendarDataSetAdapter = calendarDataSetAdapter;
		isResourceDataSet = true;
	}
}
