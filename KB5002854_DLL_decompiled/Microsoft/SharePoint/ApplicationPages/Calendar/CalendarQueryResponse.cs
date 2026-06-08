namespace Microsoft.SharePoint.ApplicationPages.Calendar;

public struct CalendarQueryResponse
{
	public int Options { get; set; }

	public string Table { get; set; }

	public string DatePicker { get; set; }

	public string[] Dates { get; set; }

	public int[] RangeJDay { get; set; }

	public string[] Navs { get; set; }

	public CalendarItemsData Items { get; set; }
}
