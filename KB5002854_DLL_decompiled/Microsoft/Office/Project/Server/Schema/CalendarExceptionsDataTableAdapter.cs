using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace Microsoft.Office.Project.Server.Schema;

public class CalendarExceptionsDataTableAdapter : CalendarExceptionsDataTableAdapterBase, IEnumerable<CalendarExceptionsDataRowAdapter>, IEnumerable
{
	private CalendarDataSetAdapter calendarDataSetAdapter;

	private bool isResourceDataSet;

	internal CalendarDataSetAdapter CalendarDataSetAdapter => calendarDataSetAdapter;

	internal bool IsResourceDataSet => isResourceDataSet;

	public CalendarExceptionsDataTableAdapter(CalendarDataSet.CalendarExceptionsDataTable table, CalendarDataSetAdapter calendarDataSetAdapter)
		: base(table)
	{
		this.calendarDataSetAdapter = calendarDataSetAdapter;
	}

	public CalendarExceptionsDataTableAdapter(ResourceDataSet.CalendarExceptionsDataTable table, CalendarDataSetAdapter calendarDataSetAdapter)
		: base(table)
	{
		this.calendarDataSetAdapter = calendarDataSetAdapter;
		isResourceDataSet = true;
	}

	public IEnumerator<CalendarExceptionsDataRowAdapter> GetEnumerator()
	{
		return (from row in base.Table.Rows.OfType<DataRow>()
			select GetAdapterForRow(row)).GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}
}
