using System;
using System.Data;

namespace Microsoft.Office.Project.Server.Schema;

public class CalendarsDataRowAdapter : CalendarsDataRowAdapterBase
{
	public Guid BaseCalendarUniqueId
	{
		get
		{
			if (!base.CalendarsTableAdapter.IsResourceDataSet)
			{
				return Guid.Empty;
			}
			DataColumn baseCalendarUniqueIdColumn = ((ResourceDataSet.ResourcesDataTable)base.Row.Table).BaseCalendarUniqueIdColumn;
			return base.Row.ReadVersionedColumnValue<Guid>(baseCalendarUniqueIdColumn);
		}
		set
		{
			if (base.CalendarsTableAdapter.IsResourceDataSet && base.CalendarsTableAdapter.Tracker.CheckForField(CalendarFields.ResourcesBaseCalendarUniqueId))
			{
				((ResourceDataSet.ResourcesRow)base.Row).BaseCalendarUniqueId = value;
			}
		}
	}

	public new Guid CAL_UID
	{
		get
		{
			if (base.CalendarsTableAdapter.IsResourceDataSet)
			{
				DataColumn rES_UIDColumn = ((ResourceDataSet.ResourcesDataTable)base.Row.Table).RES_UIDColumn;
				return base.Row.ReadVersionedColumnValue<Guid>(rES_UIDColumn);
			}
			return base.CAL_UID;
		}
		set
		{
			if (base.CalendarsTableAdapter.IsResourceDataSet)
			{
				((ResourceDataSet.ResourcesRow)base.Row).RES_UID = value;
			}
			else
			{
				base.CAL_UID = value;
			}
		}
	}

	public new string CAL_NAME
	{
		get
		{
			if (base.CalendarsTableAdapter.IsResourceDataSet)
			{
				return "";
			}
			return base.CAL_NAME;
		}
		set
		{
			base.CAL_NAME = value;
		}
	}

	internal CalendarsDataRowAdapter(CalendarsDataTableAdapter tableAdapter, DataRow row)
		: base(tableAdapter, row)
	{
	}

	public bool IsBaseCalendarUniqueIdNull()
	{
		if (!base.CalendarsTableAdapter.IsResourceDataSet)
		{
			return true;
		}
		return ((ResourceDataSet.ResourcesRow)base.Row).IsBaseCalendarUniqueIdNull();
	}

	public new bool IsCalendarUniqueIdToDuplicateNull()
	{
		if (base.CalendarsTableAdapter.IsResourceDataSet)
		{
			return true;
		}
		return base.IsCalendarUniqueIdToDuplicateNull();
	}
}
