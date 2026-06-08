using System;
using System.Data;

namespace Microsoft.Office.Project.Server.Schema;

public class CalendarExceptionsDataRowAdapter : CalendarExceptionsDataRowAdapterBase
{
	public CalendarsDataRowAdapter CalendarsRow
	{
		get
		{
			DataRow dataRow = null;
			if (!base.CalendarExceptionsTableAdapter.IsResourceDataSet)
			{
				dataRow = ((CalendarDataSet.CalendarExceptionsRow)base.Row).CalendarsRow;
			}
			else
			{
				dataRow = ((ResourceDataSet.CalendarExceptionsRow)base.Row).ResourcesRow;
				if (dataRow == null)
				{
					return null;
				}
			}
			return base.CalendarExceptionsTableAdapter.CalendarDataSetAdapter.Calendars.GetAdapterForRow(dataRow);
		}
	}

	public new Guid CAL_UID
	{
		get
		{
			if (base.CalendarExceptionsTableAdapter.IsResourceDataSet)
			{
				return base.RES_UID;
			}
			return base.CAL_UID;
		}
		set
		{
			if (base.CalendarExceptionsTableAdapter.IsResourceDataSet)
			{
				base.RES_UID = value;
			}
			else
			{
				base.CAL_UID = value;
			}
		}
	}

	internal CalendarExceptionsDataRowAdapter(CalendarExceptionsDataTableAdapter tableAdapter, DataRow row)
		: base(tableAdapter, row)
	{
	}
}
