using System;
using System.Data;

namespace Microsoft.Office.Project.Server.Schema;

public class CalendarsDataRowAdapterBase
{
	private CalendarsDataTableAdapter tableAdapter;

	private DataRow row;

	protected CalendarsDataTableAdapter CalendarsTableAdapter => tableAdapter;

	public Guid CAL_UID
	{
		get
		{
			return (Guid)row[tableAdapter.ColumnInformation.CAL_UIDColumn, (RowState == DataRowState.Deleted) ? DataRowVersion.Original : DataRowVersion.Current];
		}
		set
		{
			if (tableAdapter.Tracker.CheckForField(CalendarFields.CalendarsCAL_UID))
			{
				row[tableAdapter.ColumnInformation.CAL_UIDColumn] = value;
			}
		}
	}

	public string CAL_NAME
	{
		get
		{
			return (string)row[tableAdapter.ColumnInformation.CAL_NAMEColumn, (RowState == DataRowState.Deleted) ? DataRowVersion.Original : DataRowVersion.Current];
		}
		set
		{
			if (tableAdapter.Tracker.CheckForField(CalendarFields.CalendarsCAL_NAME))
			{
				row[tableAdapter.ColumnInformation.CAL_NAMEColumn] = value;
			}
		}
	}

	public bool CAL_IS_STANDARD_CAL
	{
		get
		{
			return (bool)row[tableAdapter.ColumnInformation.CAL_IS_STANDARD_CALColumn, (RowState == DataRowState.Deleted) ? DataRowVersion.Original : DataRowVersion.Current];
		}
		set
		{
			if (tableAdapter.Tracker.CheckForField(CalendarFields.CalendarsCAL_IS_STANDARD_CAL))
			{
				row[tableAdapter.ColumnInformation.CAL_IS_STANDARD_CALColumn] = value;
			}
		}
	}

	public Guid CAL_CHECKOUTBY
	{
		get
		{
			return (Guid)row[tableAdapter.ColumnInformation.CAL_CHECKOUTBYColumn, (RowState == DataRowState.Deleted) ? DataRowVersion.Original : DataRowVersion.Current];
		}
		set
		{
			if (tableAdapter.Tracker.CheckForField(CalendarFields.CalendarsCAL_CHECKOUTBY))
			{
				row[tableAdapter.ColumnInformation.CAL_CHECKOUTBYColumn] = value;
			}
		}
	}

	public DateTime CAL_CHECKOUTDATE
	{
		get
		{
			return (DateTime)row[tableAdapter.ColumnInformation.CAL_CHECKOUTDATEColumn, (RowState == DataRowState.Deleted) ? DataRowVersion.Original : DataRowVersion.Current];
		}
		set
		{
			if (tableAdapter.Tracker.CheckForField(CalendarFields.CalendarsCAL_CHECKOUTDATE))
			{
				row[tableAdapter.ColumnInformation.CAL_CHECKOUTDATEColumn] = value;
			}
		}
	}

	public DateTime CREATED_DATE
	{
		get
		{
			return (DateTime)row[tableAdapter.ColumnInformation.CREATED_DATEColumn, (RowState == DataRowState.Deleted) ? DataRowVersion.Original : DataRowVersion.Current];
		}
		set
		{
			if (tableAdapter.Tracker.CheckForField(CalendarFields.CalendarsCREATED_DATE))
			{
				row[tableAdapter.ColumnInformation.CREATED_DATEColumn] = value;
			}
		}
	}

	public DateTime MOD_DATE
	{
		get
		{
			return (DateTime)row[tableAdapter.ColumnInformation.MOD_DATEColumn, (RowState == DataRowState.Deleted) ? DataRowVersion.Original : DataRowVersion.Current];
		}
		set
		{
			if (tableAdapter.Tracker.CheckForField(CalendarFields.CalendarsMOD_DATE))
			{
				row[tableAdapter.ColumnInformation.MOD_DATEColumn] = value;
			}
		}
	}

	public Guid CalendarUniqueIdToDuplicate
	{
		get
		{
			return (Guid)row[tableAdapter.ColumnInformation.CalendarUniqueIdToDuplicateColumn, (RowState == DataRowState.Deleted) ? DataRowVersion.Original : DataRowVersion.Current];
		}
		set
		{
			if (tableAdapter.Tracker.CheckForField(CalendarFields.CalendarsCalendarUniqueIdToDuplicate))
			{
				row[tableAdapter.ColumnInformation.CalendarUniqueIdToDuplicateColumn] = value;
			}
		}
	}

	public DataRowState RowState => row.RowState;

	public DataRow Row => row;

	protected CalendarsDataRowAdapterBase(CalendarsDataTableAdapter tableAdapter, DataRow row)
	{
		this.tableAdapter = tableAdapter;
		this.row = row;
	}

	public bool IsCAL_NAMENull()
	{
		int cAL_NAMEColumn = tableAdapter.ColumnInformation.CAL_NAMEColumn;
		if (cAL_NAMEColumn == -1 || cAL_NAMEColumn >= tableAdapter.Table.Columns.Count)
		{
			return true;
		}
		DataColumn column = tableAdapter.Table.Columns[cAL_NAMEColumn];
		return row.IsNull(column, (RowState == DataRowState.Deleted) ? DataRowVersion.Original : DataRowVersion.Current);
	}

	public void SetCAL_NAMENull()
	{
		row[tableAdapter.ColumnInformation.CAL_NAMEColumn] = Convert.DBNull;
	}

	public bool IsCAL_IS_STANDARD_CALNull()
	{
		int cAL_IS_STANDARD_CALColumn = tableAdapter.ColumnInformation.CAL_IS_STANDARD_CALColumn;
		if (cAL_IS_STANDARD_CALColumn == -1 || cAL_IS_STANDARD_CALColumn >= tableAdapter.Table.Columns.Count)
		{
			return true;
		}
		DataColumn column = tableAdapter.Table.Columns[cAL_IS_STANDARD_CALColumn];
		return row.IsNull(column, (RowState == DataRowState.Deleted) ? DataRowVersion.Original : DataRowVersion.Current);
	}

	public void SetCAL_IS_STANDARD_CALNull()
	{
		row[tableAdapter.ColumnInformation.CAL_IS_STANDARD_CALColumn] = Convert.DBNull;
	}

	public bool IsCAL_CHECKOUTBYNull()
	{
		int cAL_CHECKOUTBYColumn = tableAdapter.ColumnInformation.CAL_CHECKOUTBYColumn;
		if (cAL_CHECKOUTBYColumn == -1 || cAL_CHECKOUTBYColumn >= tableAdapter.Table.Columns.Count)
		{
			return true;
		}
		DataColumn column = tableAdapter.Table.Columns[cAL_CHECKOUTBYColumn];
		return row.IsNull(column, (RowState == DataRowState.Deleted) ? DataRowVersion.Original : DataRowVersion.Current);
	}

	public void SetCAL_CHECKOUTBYNull()
	{
		row[tableAdapter.ColumnInformation.CAL_CHECKOUTBYColumn] = Convert.DBNull;
	}

	public bool IsCAL_CHECKOUTDATENull()
	{
		int cAL_CHECKOUTDATEColumn = tableAdapter.ColumnInformation.CAL_CHECKOUTDATEColumn;
		if (cAL_CHECKOUTDATEColumn == -1 || cAL_CHECKOUTDATEColumn >= tableAdapter.Table.Columns.Count)
		{
			return true;
		}
		DataColumn column = tableAdapter.Table.Columns[cAL_CHECKOUTDATEColumn];
		return row.IsNull(column, (RowState == DataRowState.Deleted) ? DataRowVersion.Original : DataRowVersion.Current);
	}

	public void SetCAL_CHECKOUTDATENull()
	{
		row[tableAdapter.ColumnInformation.CAL_CHECKOUTDATEColumn] = Convert.DBNull;
	}

	public bool IsCREATED_DATENull()
	{
		int cREATED_DATEColumn = tableAdapter.ColumnInformation.CREATED_DATEColumn;
		if (cREATED_DATEColumn == -1 || cREATED_DATEColumn >= tableAdapter.Table.Columns.Count)
		{
			return true;
		}
		DataColumn column = tableAdapter.Table.Columns[cREATED_DATEColumn];
		return row.IsNull(column, (RowState == DataRowState.Deleted) ? DataRowVersion.Original : DataRowVersion.Current);
	}

	public void SetCREATED_DATENull()
	{
		row[tableAdapter.ColumnInformation.CREATED_DATEColumn] = Convert.DBNull;
	}

	public bool IsMOD_DATENull()
	{
		int mOD_DATEColumn = tableAdapter.ColumnInformation.MOD_DATEColumn;
		if (mOD_DATEColumn == -1 || mOD_DATEColumn >= tableAdapter.Table.Columns.Count)
		{
			return true;
		}
		DataColumn column = tableAdapter.Table.Columns[mOD_DATEColumn];
		return row.IsNull(column, (RowState == DataRowState.Deleted) ? DataRowVersion.Original : DataRowVersion.Current);
	}

	public void SetMOD_DATENull()
	{
		row[tableAdapter.ColumnInformation.MOD_DATEColumn] = Convert.DBNull;
	}

	public bool IsCalendarUniqueIdToDuplicateNull()
	{
		int calendarUniqueIdToDuplicateColumn = tableAdapter.ColumnInformation.CalendarUniqueIdToDuplicateColumn;
		if (calendarUniqueIdToDuplicateColumn == -1 || calendarUniqueIdToDuplicateColumn >= tableAdapter.Table.Columns.Count)
		{
			return true;
		}
		DataColumn column = tableAdapter.Table.Columns[calendarUniqueIdToDuplicateColumn];
		return row.IsNull(column, (RowState == DataRowState.Deleted) ? DataRowVersion.Original : DataRowVersion.Current);
	}

	public void SetCalendarUniqueIdToDuplicateNull()
	{
		row[tableAdapter.ColumnInformation.CalendarUniqueIdToDuplicateColumn] = Convert.DBNull;
	}

	public void CopyCalendarsRowInCalendarDataSetFromCalendarTableDataSet(PhysicalCalendarsDataRowAdapter source)
	{
		if (tableAdapter.Tracker.CheckForField(CalendarFields.CalendarsCAL_UID))
		{
			row[tableAdapter.ColumnInformation.CAL_UIDColumn] = source.CAL_UID;
		}
		if (tableAdapter.Tracker.CheckForField(CalendarFields.CalendarsCAL_NAME))
		{
			if (source.IsCAL_NAMENull())
			{
				SetCAL_NAMENull();
			}
			else
			{
				row[tableAdapter.ColumnInformation.CAL_NAMEColumn] = source.CAL_NAME;
			}
		}
		if (tableAdapter.Tracker.CheckForField(CalendarFields.CalendarsCAL_IS_STANDARD_CAL))
		{
			if (source.IsCAL_IS_STANDARD_CALNull())
			{
				SetCAL_IS_STANDARD_CALNull();
			}
			else
			{
				row[tableAdapter.ColumnInformation.CAL_IS_STANDARD_CALColumn] = source.CAL_IS_STANDARD_CAL;
			}
		}
		if (tableAdapter.Tracker.CheckForField(CalendarFields.CalendarsCAL_CHECKOUTDATE))
		{
			if (source.IsCAL_CHECKOUTDATENull())
			{
				SetCAL_CHECKOUTDATENull();
			}
			else
			{
				row[tableAdapter.ColumnInformation.CAL_CHECKOUTDATEColumn] = source.CAL_CHECKOUTDATE;
			}
		}
		if (tableAdapter.Tracker.CheckForField(CalendarFields.CalendarsCAL_CHECKOUTBY))
		{
			if (source.IsCAL_CHECKOUTBYNull())
			{
				SetCAL_CHECKOUTBYNull();
			}
			else
			{
				row[tableAdapter.ColumnInformation.CAL_CHECKOUTBYColumn] = source.CAL_CHECKOUTBY;
			}
		}
		if (tableAdapter.Tracker.CheckForField(CalendarFields.CalendarsCREATED_DATE))
		{
			if (source.IsCREATED_DATENull())
			{
				SetCREATED_DATENull();
			}
			else
			{
				row[tableAdapter.ColumnInformation.CREATED_DATEColumn] = source.CREATED_DATE;
			}
		}
		if (tableAdapter.Tracker.CheckForField(CalendarFields.CalendarsMOD_DATE))
		{
			if (source.IsMOD_DATENull())
			{
				SetMOD_DATENull();
			}
			else
			{
				row[tableAdapter.ColumnInformation.MOD_DATEColumn] = source.MOD_DATE;
			}
		}
	}

	public void RejectChanges()
	{
		row.RejectChanges();
	}

	public void Delete()
	{
		row.Delete();
	}

	public void SetModified()
	{
		row.SetModified();
	}

	public void SetAdded()
	{
		row.SetAdded();
	}

	public void AcceptChanges()
	{
		row.AcceptChanges();
	}

	public static implicit operator DataRow(CalendarsDataRowAdapterBase rowAdapter)
	{
		return rowAdapter.Row;
	}
}
