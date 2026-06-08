using System;
using System.Data;

namespace Microsoft.Office.Project.Server.Schema;

public class CalendarExceptionsDataRowAdapterBase
{
	private CalendarExceptionsDataTableAdapter tableAdapter;

	private DataRow row;

	protected CalendarExceptionsDataTableAdapter CalendarExceptionsTableAdapter => tableAdapter;

	public Guid CAL_UID
	{
		get
		{
			return (Guid)row[tableAdapter.ColumnInformation.CAL_UIDColumn, (RowState == DataRowState.Deleted) ? DataRowVersion.Original : DataRowVersion.Current];
		}
		set
		{
			if (tableAdapter.Tracker.CheckForField(CalendarFields.CalendarExceptionsCAL_UID))
			{
				row[tableAdapter.ColumnInformation.CAL_UIDColumn] = value;
			}
		}
	}

	public string Name
	{
		get
		{
			return (string)row[tableAdapter.ColumnInformation.NameColumn, (RowState == DataRowState.Deleted) ? DataRowVersion.Original : DataRowVersion.Current];
		}
		set
		{
			if (tableAdapter.Tracker.CheckForField(CalendarFields.CalendarExceptionsName))
			{
				row[tableAdapter.ColumnInformation.NameColumn] = value;
			}
		}
	}

	public DateTime Start
	{
		get
		{
			return (DateTime)row[tableAdapter.ColumnInformation.StartColumn, (RowState == DataRowState.Deleted) ? DataRowVersion.Original : DataRowVersion.Current];
		}
		set
		{
			if (tableAdapter.Tracker.CheckForField(CalendarFields.CalendarExceptionsStart))
			{
				row[tableAdapter.ColumnInformation.StartColumn] = value;
			}
		}
	}

	public DateTime Finish
	{
		get
		{
			return (DateTime)row[tableAdapter.ColumnInformation.FinishColumn, (RowState == DataRowState.Deleted) ? DataRowVersion.Original : DataRowVersion.Current];
		}
		set
		{
			if (tableAdapter.Tracker.CheckForField(CalendarFields.CalendarExceptionsFinish))
			{
				row[tableAdapter.ColumnInformation.FinishColumn] = value;
			}
		}
	}

	public int Shift1Start
	{
		get
		{
			return (int)row[tableAdapter.ColumnInformation.Shift1StartColumn, (RowState == DataRowState.Deleted) ? DataRowVersion.Original : DataRowVersion.Current];
		}
		set
		{
			if (tableAdapter.Tracker.CheckForField(CalendarFields.CalendarExceptionsShift1Start))
			{
				row[tableAdapter.ColumnInformation.Shift1StartColumn] = value;
			}
		}
	}

	public int Shift1Finish
	{
		get
		{
			return (int)row[tableAdapter.ColumnInformation.Shift1FinishColumn, (RowState == DataRowState.Deleted) ? DataRowVersion.Original : DataRowVersion.Current];
		}
		set
		{
			if (tableAdapter.Tracker.CheckForField(CalendarFields.CalendarExceptionsShift1Finish))
			{
				row[tableAdapter.ColumnInformation.Shift1FinishColumn] = value;
			}
		}
	}

	public int Shift2Start
	{
		get
		{
			return (int)row[tableAdapter.ColumnInformation.Shift2StartColumn, (RowState == DataRowState.Deleted) ? DataRowVersion.Original : DataRowVersion.Current];
		}
		set
		{
			if (tableAdapter.Tracker.CheckForField(CalendarFields.CalendarExceptionsShift2Start))
			{
				row[tableAdapter.ColumnInformation.Shift2StartColumn] = value;
			}
		}
	}

	public int Shift2Finish
	{
		get
		{
			return (int)row[tableAdapter.ColumnInformation.Shift2FinishColumn, (RowState == DataRowState.Deleted) ? DataRowVersion.Original : DataRowVersion.Current];
		}
		set
		{
			if (tableAdapter.Tracker.CheckForField(CalendarFields.CalendarExceptionsShift2Finish))
			{
				row[tableAdapter.ColumnInformation.Shift2FinishColumn] = value;
			}
		}
	}

	public int Shift3Start
	{
		get
		{
			return (int)row[tableAdapter.ColumnInformation.Shift3StartColumn, (RowState == DataRowState.Deleted) ? DataRowVersion.Original : DataRowVersion.Current];
		}
		set
		{
			if (tableAdapter.Tracker.CheckForField(CalendarFields.CalendarExceptionsShift3Start))
			{
				row[tableAdapter.ColumnInformation.Shift3StartColumn] = value;
			}
		}
	}

	public int Shift3Finish
	{
		get
		{
			return (int)row[tableAdapter.ColumnInformation.Shift3FinishColumn, (RowState == DataRowState.Deleted) ? DataRowVersion.Original : DataRowVersion.Current];
		}
		set
		{
			if (tableAdapter.Tracker.CheckForField(CalendarFields.CalendarExceptionsShift3Finish))
			{
				row[tableAdapter.ColumnInformation.Shift3FinishColumn] = value;
			}
		}
	}

	public int Shift4Start
	{
		get
		{
			return (int)row[tableAdapter.ColumnInformation.Shift4StartColumn, (RowState == DataRowState.Deleted) ? DataRowVersion.Original : DataRowVersion.Current];
		}
		set
		{
			if (tableAdapter.Tracker.CheckForField(CalendarFields.CalendarExceptionsShift4Start))
			{
				row[tableAdapter.ColumnInformation.Shift4StartColumn] = value;
			}
		}
	}

	public int Shift4Finish
	{
		get
		{
			return (int)row[tableAdapter.ColumnInformation.Shift4FinishColumn, (RowState == DataRowState.Deleted) ? DataRowVersion.Original : DataRowVersion.Current];
		}
		set
		{
			if (tableAdapter.Tracker.CheckForField(CalendarFields.CalendarExceptionsShift4Finish))
			{
				row[tableAdapter.ColumnInformation.Shift4FinishColumn] = value;
			}
		}
	}

	public int Shift5Start
	{
		get
		{
			return (int)row[tableAdapter.ColumnInformation.Shift5StartColumn, (RowState == DataRowState.Deleted) ? DataRowVersion.Original : DataRowVersion.Current];
		}
		set
		{
			if (tableAdapter.Tracker.CheckForField(CalendarFields.CalendarExceptionsShift5Start))
			{
				row[tableAdapter.ColumnInformation.Shift5StartColumn] = value;
			}
		}
	}

	public int Shift5Finish
	{
		get
		{
			return (int)row[tableAdapter.ColumnInformation.Shift5FinishColumn, (RowState == DataRowState.Deleted) ? DataRowVersion.Original : DataRowVersion.Current];
		}
		set
		{
			if (tableAdapter.Tracker.CheckForField(CalendarFields.CalendarExceptionsShift5Finish))
			{
				row[tableAdapter.ColumnInformation.Shift5FinishColumn] = value;
			}
		}
	}

	public int RecurrenceType
	{
		get
		{
			return (int)row[tableAdapter.ColumnInformation.RecurrenceTypeColumn, (RowState == DataRowState.Deleted) ? DataRowVersion.Original : DataRowVersion.Current];
		}
		set
		{
			if (tableAdapter.Tracker.CheckForField(CalendarFields.CalendarExceptionsRecurrenceType))
			{
				row[tableAdapter.ColumnInformation.RecurrenceTypeColumn] = value;
			}
		}
	}

	public int RecurrenceFrequency
	{
		get
		{
			return (int)row[tableAdapter.ColumnInformation.RecurrenceFrequencyColumn, (RowState == DataRowState.Deleted) ? DataRowVersion.Original : DataRowVersion.Current];
		}
		set
		{
			if (tableAdapter.Tracker.CheckForField(CalendarFields.CalendarExceptionsRecurrenceFrequency))
			{
				row[tableAdapter.ColumnInformation.RecurrenceFrequencyColumn] = value;
			}
		}
	}

	public int RecurrenceDays
	{
		get
		{
			return (int)row[tableAdapter.ColumnInformation.RecurrenceDaysColumn, (RowState == DataRowState.Deleted) ? DataRowVersion.Original : DataRowVersion.Current];
		}
		set
		{
			if (tableAdapter.Tracker.CheckForField(CalendarFields.CalendarExceptionsRecurrenceDays))
			{
				row[tableAdapter.ColumnInformation.RecurrenceDaysColumn] = value;
			}
		}
	}

	public int RecurrenceMonthDay
	{
		get
		{
			return (int)row[tableAdapter.ColumnInformation.RecurrenceMonthDayColumn, (RowState == DataRowState.Deleted) ? DataRowVersion.Original : DataRowVersion.Current];
		}
		set
		{
			if (tableAdapter.Tracker.CheckForField(CalendarFields.CalendarExceptionsRecurrenceMonthDay))
			{
				row[tableAdapter.ColumnInformation.RecurrenceMonthDayColumn] = value;
			}
		}
	}

	public int RecurrenceMonth
	{
		get
		{
			return (int)row[tableAdapter.ColumnInformation.RecurrenceMonthColumn, (RowState == DataRowState.Deleted) ? DataRowVersion.Original : DataRowVersion.Current];
		}
		set
		{
			if (tableAdapter.Tracker.CheckForField(CalendarFields.CalendarExceptionsRecurrenceMonth))
			{
				row[tableAdapter.ColumnInformation.RecurrenceMonthColumn] = value;
			}
		}
	}

	public int RecurrencePosition
	{
		get
		{
			return (int)row[tableAdapter.ColumnInformation.RecurrencePositionColumn, (RowState == DataRowState.Deleted) ? DataRowVersion.Original : DataRowVersion.Current];
		}
		set
		{
			if (tableAdapter.Tracker.CheckForField(CalendarFields.CalendarExceptionsRecurrencePosition))
			{
				row[tableAdapter.ColumnInformation.RecurrencePositionColumn] = value;
			}
		}
	}

	public Guid RES_UID
	{
		get
		{
			return (Guid)row[tableAdapter.ColumnInformation.RES_UIDColumn, (RowState == DataRowState.Deleted) ? DataRowVersion.Original : DataRowVersion.Current];
		}
		set
		{
			if (tableAdapter.Tracker.CheckForField(CalendarFields.CalendarExceptionsRES_UID))
			{
				row[tableAdapter.ColumnInformation.RES_UIDColumn] = value;
			}
		}
	}

	public DataRowState RowState => row.RowState;

	public DataRow Row => row;

	protected CalendarExceptionsDataRowAdapterBase(CalendarExceptionsDataTableAdapter tableAdapter, DataRow row)
	{
		this.tableAdapter = tableAdapter;
		this.row = row;
	}

	public bool IsNameNull()
	{
		int nameColumn = tableAdapter.ColumnInformation.NameColumn;
		if (nameColumn == -1 || nameColumn >= tableAdapter.Table.Columns.Count)
		{
			return true;
		}
		DataColumn column = tableAdapter.Table.Columns[nameColumn];
		return row.IsNull(column, (RowState == DataRowState.Deleted) ? DataRowVersion.Original : DataRowVersion.Current);
	}

	public void SetNameNull()
	{
		row[tableAdapter.ColumnInformation.NameColumn] = Convert.DBNull;
	}

	public bool IsStartNull()
	{
		int startColumn = tableAdapter.ColumnInformation.StartColumn;
		if (startColumn == -1 || startColumn >= tableAdapter.Table.Columns.Count)
		{
			return true;
		}
		DataColumn column = tableAdapter.Table.Columns[startColumn];
		return row.IsNull(column, (RowState == DataRowState.Deleted) ? DataRowVersion.Original : DataRowVersion.Current);
	}

	public void SetStartNull()
	{
		row[tableAdapter.ColumnInformation.StartColumn] = Convert.DBNull;
	}

	public bool IsFinishNull()
	{
		int finishColumn = tableAdapter.ColumnInformation.FinishColumn;
		if (finishColumn == -1 || finishColumn >= tableAdapter.Table.Columns.Count)
		{
			return true;
		}
		DataColumn column = tableAdapter.Table.Columns[finishColumn];
		return row.IsNull(column, (RowState == DataRowState.Deleted) ? DataRowVersion.Original : DataRowVersion.Current);
	}

	public void SetFinishNull()
	{
		row[tableAdapter.ColumnInformation.FinishColumn] = Convert.DBNull;
	}

	public bool IsShift1StartNull()
	{
		int shift1StartColumn = tableAdapter.ColumnInformation.Shift1StartColumn;
		if (shift1StartColumn == -1 || shift1StartColumn >= tableAdapter.Table.Columns.Count)
		{
			return true;
		}
		DataColumn column = tableAdapter.Table.Columns[shift1StartColumn];
		return row.IsNull(column, (RowState == DataRowState.Deleted) ? DataRowVersion.Original : DataRowVersion.Current);
	}

	public void SetShift1StartNull()
	{
		row[tableAdapter.ColumnInformation.Shift1StartColumn] = Convert.DBNull;
	}

	public bool IsShift1FinishNull()
	{
		int shift1FinishColumn = tableAdapter.ColumnInformation.Shift1FinishColumn;
		if (shift1FinishColumn == -1 || shift1FinishColumn >= tableAdapter.Table.Columns.Count)
		{
			return true;
		}
		DataColumn column = tableAdapter.Table.Columns[shift1FinishColumn];
		return row.IsNull(column, (RowState == DataRowState.Deleted) ? DataRowVersion.Original : DataRowVersion.Current);
	}

	public void SetShift1FinishNull()
	{
		row[tableAdapter.ColumnInformation.Shift1FinishColumn] = Convert.DBNull;
	}

	public bool IsShift2StartNull()
	{
		int shift2StartColumn = tableAdapter.ColumnInformation.Shift2StartColumn;
		if (shift2StartColumn == -1 || shift2StartColumn >= tableAdapter.Table.Columns.Count)
		{
			return true;
		}
		DataColumn column = tableAdapter.Table.Columns[shift2StartColumn];
		return row.IsNull(column, (RowState == DataRowState.Deleted) ? DataRowVersion.Original : DataRowVersion.Current);
	}

	public void SetShift2StartNull()
	{
		row[tableAdapter.ColumnInformation.Shift2StartColumn] = Convert.DBNull;
	}

	public bool IsShift2FinishNull()
	{
		int shift2FinishColumn = tableAdapter.ColumnInformation.Shift2FinishColumn;
		if (shift2FinishColumn == -1 || shift2FinishColumn >= tableAdapter.Table.Columns.Count)
		{
			return true;
		}
		DataColumn column = tableAdapter.Table.Columns[shift2FinishColumn];
		return row.IsNull(column, (RowState == DataRowState.Deleted) ? DataRowVersion.Original : DataRowVersion.Current);
	}

	public void SetShift2FinishNull()
	{
		row[tableAdapter.ColumnInformation.Shift2FinishColumn] = Convert.DBNull;
	}

	public bool IsShift3StartNull()
	{
		int shift3StartColumn = tableAdapter.ColumnInformation.Shift3StartColumn;
		if (shift3StartColumn == -1 || shift3StartColumn >= tableAdapter.Table.Columns.Count)
		{
			return true;
		}
		DataColumn column = tableAdapter.Table.Columns[shift3StartColumn];
		return row.IsNull(column, (RowState == DataRowState.Deleted) ? DataRowVersion.Original : DataRowVersion.Current);
	}

	public void SetShift3StartNull()
	{
		row[tableAdapter.ColumnInformation.Shift3StartColumn] = Convert.DBNull;
	}

	public bool IsShift3FinishNull()
	{
		int shift3FinishColumn = tableAdapter.ColumnInformation.Shift3FinishColumn;
		if (shift3FinishColumn == -1 || shift3FinishColumn >= tableAdapter.Table.Columns.Count)
		{
			return true;
		}
		DataColumn column = tableAdapter.Table.Columns[shift3FinishColumn];
		return row.IsNull(column, (RowState == DataRowState.Deleted) ? DataRowVersion.Original : DataRowVersion.Current);
	}

	public void SetShift3FinishNull()
	{
		row[tableAdapter.ColumnInformation.Shift3FinishColumn] = Convert.DBNull;
	}

	public bool IsShift4StartNull()
	{
		int shift4StartColumn = tableAdapter.ColumnInformation.Shift4StartColumn;
		if (shift4StartColumn == -1 || shift4StartColumn >= tableAdapter.Table.Columns.Count)
		{
			return true;
		}
		DataColumn column = tableAdapter.Table.Columns[shift4StartColumn];
		return row.IsNull(column, (RowState == DataRowState.Deleted) ? DataRowVersion.Original : DataRowVersion.Current);
	}

	public void SetShift4StartNull()
	{
		row[tableAdapter.ColumnInformation.Shift4StartColumn] = Convert.DBNull;
	}

	public bool IsShift4FinishNull()
	{
		int shift4FinishColumn = tableAdapter.ColumnInformation.Shift4FinishColumn;
		if (shift4FinishColumn == -1 || shift4FinishColumn >= tableAdapter.Table.Columns.Count)
		{
			return true;
		}
		DataColumn column = tableAdapter.Table.Columns[shift4FinishColumn];
		return row.IsNull(column, (RowState == DataRowState.Deleted) ? DataRowVersion.Original : DataRowVersion.Current);
	}

	public void SetShift4FinishNull()
	{
		row[tableAdapter.ColumnInformation.Shift4FinishColumn] = Convert.DBNull;
	}

	public bool IsShift5StartNull()
	{
		int shift5StartColumn = tableAdapter.ColumnInformation.Shift5StartColumn;
		if (shift5StartColumn == -1 || shift5StartColumn >= tableAdapter.Table.Columns.Count)
		{
			return true;
		}
		DataColumn column = tableAdapter.Table.Columns[shift5StartColumn];
		return row.IsNull(column, (RowState == DataRowState.Deleted) ? DataRowVersion.Original : DataRowVersion.Current);
	}

	public void SetShift5StartNull()
	{
		row[tableAdapter.ColumnInformation.Shift5StartColumn] = Convert.DBNull;
	}

	public bool IsShift5FinishNull()
	{
		int shift5FinishColumn = tableAdapter.ColumnInformation.Shift5FinishColumn;
		if (shift5FinishColumn == -1 || shift5FinishColumn >= tableAdapter.Table.Columns.Count)
		{
			return true;
		}
		DataColumn column = tableAdapter.Table.Columns[shift5FinishColumn];
		return row.IsNull(column, (RowState == DataRowState.Deleted) ? DataRowVersion.Original : DataRowVersion.Current);
	}

	public void SetShift5FinishNull()
	{
		row[tableAdapter.ColumnInformation.Shift5FinishColumn] = Convert.DBNull;
	}

	public bool IsRecurrenceTypeNull()
	{
		int recurrenceTypeColumn = tableAdapter.ColumnInformation.RecurrenceTypeColumn;
		if (recurrenceTypeColumn == -1 || recurrenceTypeColumn >= tableAdapter.Table.Columns.Count)
		{
			return true;
		}
		DataColumn column = tableAdapter.Table.Columns[recurrenceTypeColumn];
		return row.IsNull(column, (RowState == DataRowState.Deleted) ? DataRowVersion.Original : DataRowVersion.Current);
	}

	public void SetRecurrenceTypeNull()
	{
		row[tableAdapter.ColumnInformation.RecurrenceTypeColumn] = Convert.DBNull;
	}

	public bool IsRecurrenceFrequencyNull()
	{
		int recurrenceFrequencyColumn = tableAdapter.ColumnInformation.RecurrenceFrequencyColumn;
		if (recurrenceFrequencyColumn == -1 || recurrenceFrequencyColumn >= tableAdapter.Table.Columns.Count)
		{
			return true;
		}
		DataColumn column = tableAdapter.Table.Columns[recurrenceFrequencyColumn];
		return row.IsNull(column, (RowState == DataRowState.Deleted) ? DataRowVersion.Original : DataRowVersion.Current);
	}

	public void SetRecurrenceFrequencyNull()
	{
		row[tableAdapter.ColumnInformation.RecurrenceFrequencyColumn] = Convert.DBNull;
	}

	public bool IsRecurrenceDaysNull()
	{
		int recurrenceDaysColumn = tableAdapter.ColumnInformation.RecurrenceDaysColumn;
		if (recurrenceDaysColumn == -1 || recurrenceDaysColumn >= tableAdapter.Table.Columns.Count)
		{
			return true;
		}
		DataColumn column = tableAdapter.Table.Columns[recurrenceDaysColumn];
		return row.IsNull(column, (RowState == DataRowState.Deleted) ? DataRowVersion.Original : DataRowVersion.Current);
	}

	public void SetRecurrenceDaysNull()
	{
		row[tableAdapter.ColumnInformation.RecurrenceDaysColumn] = Convert.DBNull;
	}

	public bool IsRecurrenceMonthDayNull()
	{
		int recurrenceMonthDayColumn = tableAdapter.ColumnInformation.RecurrenceMonthDayColumn;
		if (recurrenceMonthDayColumn == -1 || recurrenceMonthDayColumn >= tableAdapter.Table.Columns.Count)
		{
			return true;
		}
		DataColumn column = tableAdapter.Table.Columns[recurrenceMonthDayColumn];
		return row.IsNull(column, (RowState == DataRowState.Deleted) ? DataRowVersion.Original : DataRowVersion.Current);
	}

	public void SetRecurrenceMonthDayNull()
	{
		row[tableAdapter.ColumnInformation.RecurrenceMonthDayColumn] = Convert.DBNull;
	}

	public bool IsRecurrenceMonthNull()
	{
		int recurrenceMonthColumn = tableAdapter.ColumnInformation.RecurrenceMonthColumn;
		if (recurrenceMonthColumn == -1 || recurrenceMonthColumn >= tableAdapter.Table.Columns.Count)
		{
			return true;
		}
		DataColumn column = tableAdapter.Table.Columns[recurrenceMonthColumn];
		return row.IsNull(column, (RowState == DataRowState.Deleted) ? DataRowVersion.Original : DataRowVersion.Current);
	}

	public void SetRecurrenceMonthNull()
	{
		row[tableAdapter.ColumnInformation.RecurrenceMonthColumn] = Convert.DBNull;
	}

	public bool IsRecurrencePositionNull()
	{
		int recurrencePositionColumn = tableAdapter.ColumnInformation.RecurrencePositionColumn;
		if (recurrencePositionColumn == -1 || recurrencePositionColumn >= tableAdapter.Table.Columns.Count)
		{
			return true;
		}
		DataColumn column = tableAdapter.Table.Columns[recurrencePositionColumn];
		return row.IsNull(column, (RowState == DataRowState.Deleted) ? DataRowVersion.Original : DataRowVersion.Current);
	}

	public void SetRecurrencePositionNull()
	{
		row[tableAdapter.ColumnInformation.RecurrencePositionColumn] = Convert.DBNull;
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

	public static implicit operator DataRow(CalendarExceptionsDataRowAdapterBase rowAdapter)
	{
		return rowAdapter.Row;
	}
}
