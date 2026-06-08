using System.Data;

namespace Microsoft.Office.Project.Server.Schema;

public class CalendarExceptionsDataTableAdapterBase
{
	public class DataColumnInformation
	{
		public const string CAL_UID = "CAL_UID";

		public const string Name = "Name";

		public const string Start = "Start";

		public const string Finish = "Finish";

		public const string Shift1Start = "Shift1Start";

		public const string Shift1Finish = "Shift1Finish";

		public const string Shift2Start = "Shift2Start";

		public const string Shift2Finish = "Shift2Finish";

		public const string Shift3Start = "Shift3Start";

		public const string Shift3Finish = "Shift3Finish";

		public const string Shift4Start = "Shift4Start";

		public const string Shift4Finish = "Shift4Finish";

		public const string Shift5Start = "Shift5Start";

		public const string Shift5Finish = "Shift5Finish";

		public const string RecurrenceType = "RecurrenceType";

		public const string RecurrenceFrequency = "RecurrenceFrequency";

		public const string RecurrenceDays = "RecurrenceDays";

		public const string RecurrenceMonthDay = "RecurrenceMonthDay";

		public const string RecurrenceMonth = "RecurrenceMonth";

		public const string RecurrencePosition = "RecurrencePosition";

		public const string RES_UID = "RES_UID";

		private DataTable table;

		private static DataColumn columnNotPresent = new DataColumn();

		private DataColumn cal_UIDColumn;

		private DataColumn nameColumn;

		private DataColumn startColumn;

		private DataColumn finishColumn;

		private DataColumn shift1StartColumn;

		private DataColumn shift1FinishColumn;

		private DataColumn shift2StartColumn;

		private DataColumn shift2FinishColumn;

		private DataColumn shift3StartColumn;

		private DataColumn shift3FinishColumn;

		private DataColumn shift4StartColumn;

		private DataColumn shift4FinishColumn;

		private DataColumn shift5StartColumn;

		private DataColumn shift5FinishColumn;

		private DataColumn recurrenceTypeColumn;

		private DataColumn recurrenceFrequencyColumn;

		private DataColumn recurrenceDaysColumn;

		private DataColumn recurrenceMonthDayColumn;

		private DataColumn recurrenceMonthColumn;

		private DataColumn recurrencePositionColumn;

		private DataColumn res_UIDColumn;

		public int CAL_UIDColumn
		{
			get
			{
				if (cal_UIDColumn == null)
				{
					cal_UIDColumn = table.Columns["CAL_UID"];
					if (cal_UIDColumn == null)
					{
						cal_UIDColumn = columnNotPresent;
					}
				}
				return cal_UIDColumn.Ordinal;
			}
		}

		public int NameColumn
		{
			get
			{
				if (nameColumn == null)
				{
					nameColumn = table.Columns["Name"];
					if (nameColumn == null)
					{
						nameColumn = columnNotPresent;
					}
				}
				return nameColumn.Ordinal;
			}
		}

		public int StartColumn
		{
			get
			{
				if (startColumn == null)
				{
					startColumn = table.Columns["Start"];
					if (startColumn == null)
					{
						startColumn = columnNotPresent;
					}
				}
				return startColumn.Ordinal;
			}
		}

		public int FinishColumn
		{
			get
			{
				if (finishColumn == null)
				{
					finishColumn = table.Columns["Finish"];
					if (finishColumn == null)
					{
						finishColumn = columnNotPresent;
					}
				}
				return finishColumn.Ordinal;
			}
		}

		public int Shift1StartColumn
		{
			get
			{
				if (shift1StartColumn == null)
				{
					shift1StartColumn = table.Columns["Shift1Start"];
					if (shift1StartColumn == null)
					{
						shift1StartColumn = columnNotPresent;
					}
				}
				return shift1StartColumn.Ordinal;
			}
		}

		public int Shift1FinishColumn
		{
			get
			{
				if (shift1FinishColumn == null)
				{
					shift1FinishColumn = table.Columns["Shift1Finish"];
					if (shift1FinishColumn == null)
					{
						shift1FinishColumn = columnNotPresent;
					}
				}
				return shift1FinishColumn.Ordinal;
			}
		}

		public int Shift2StartColumn
		{
			get
			{
				if (shift2StartColumn == null)
				{
					shift2StartColumn = table.Columns["Shift2Start"];
					if (shift2StartColumn == null)
					{
						shift2StartColumn = columnNotPresent;
					}
				}
				return shift2StartColumn.Ordinal;
			}
		}

		public int Shift2FinishColumn
		{
			get
			{
				if (shift2FinishColumn == null)
				{
					shift2FinishColumn = table.Columns["Shift2Finish"];
					if (shift2FinishColumn == null)
					{
						shift2FinishColumn = columnNotPresent;
					}
				}
				return shift2FinishColumn.Ordinal;
			}
		}

		public int Shift3StartColumn
		{
			get
			{
				if (shift3StartColumn == null)
				{
					shift3StartColumn = table.Columns["Shift3Start"];
					if (shift3StartColumn == null)
					{
						shift3StartColumn = columnNotPresent;
					}
				}
				return shift3StartColumn.Ordinal;
			}
		}

		public int Shift3FinishColumn
		{
			get
			{
				if (shift3FinishColumn == null)
				{
					shift3FinishColumn = table.Columns["Shift3Finish"];
					if (shift3FinishColumn == null)
					{
						shift3FinishColumn = columnNotPresent;
					}
				}
				return shift3FinishColumn.Ordinal;
			}
		}

		public int Shift4StartColumn
		{
			get
			{
				if (shift4StartColumn == null)
				{
					shift4StartColumn = table.Columns["Shift4Start"];
					if (shift4StartColumn == null)
					{
						shift4StartColumn = columnNotPresent;
					}
				}
				return shift4StartColumn.Ordinal;
			}
		}

		public int Shift4FinishColumn
		{
			get
			{
				if (shift4FinishColumn == null)
				{
					shift4FinishColumn = table.Columns["Shift4Finish"];
					if (shift4FinishColumn == null)
					{
						shift4FinishColumn = columnNotPresent;
					}
				}
				return shift4FinishColumn.Ordinal;
			}
		}

		public int Shift5StartColumn
		{
			get
			{
				if (shift5StartColumn == null)
				{
					shift5StartColumn = table.Columns["Shift5Start"];
					if (shift5StartColumn == null)
					{
						shift5StartColumn = columnNotPresent;
					}
				}
				return shift5StartColumn.Ordinal;
			}
		}

		public int Shift5FinishColumn
		{
			get
			{
				if (shift5FinishColumn == null)
				{
					shift5FinishColumn = table.Columns["Shift5Finish"];
					if (shift5FinishColumn == null)
					{
						shift5FinishColumn = columnNotPresent;
					}
				}
				return shift5FinishColumn.Ordinal;
			}
		}

		public int RecurrenceTypeColumn
		{
			get
			{
				if (recurrenceTypeColumn == null)
				{
					recurrenceTypeColumn = table.Columns["RecurrenceType"];
					if (recurrenceTypeColumn == null)
					{
						recurrenceTypeColumn = columnNotPresent;
					}
				}
				return recurrenceTypeColumn.Ordinal;
			}
		}

		public int RecurrenceFrequencyColumn
		{
			get
			{
				if (recurrenceFrequencyColumn == null)
				{
					recurrenceFrequencyColumn = table.Columns["RecurrenceFrequency"];
					if (recurrenceFrequencyColumn == null)
					{
						recurrenceFrequencyColumn = columnNotPresent;
					}
				}
				return recurrenceFrequencyColumn.Ordinal;
			}
		}

		public int RecurrenceDaysColumn
		{
			get
			{
				if (recurrenceDaysColumn == null)
				{
					recurrenceDaysColumn = table.Columns["RecurrenceDays"];
					if (recurrenceDaysColumn == null)
					{
						recurrenceDaysColumn = columnNotPresent;
					}
				}
				return recurrenceDaysColumn.Ordinal;
			}
		}

		public int RecurrenceMonthDayColumn
		{
			get
			{
				if (recurrenceMonthDayColumn == null)
				{
					recurrenceMonthDayColumn = table.Columns["RecurrenceMonthDay"];
					if (recurrenceMonthDayColumn == null)
					{
						recurrenceMonthDayColumn = columnNotPresent;
					}
				}
				return recurrenceMonthDayColumn.Ordinal;
			}
		}

		public int RecurrenceMonthColumn
		{
			get
			{
				if (recurrenceMonthColumn == null)
				{
					recurrenceMonthColumn = table.Columns["RecurrenceMonth"];
					if (recurrenceMonthColumn == null)
					{
						recurrenceMonthColumn = columnNotPresent;
					}
				}
				return recurrenceMonthColumn.Ordinal;
			}
		}

		public int RecurrencePositionColumn
		{
			get
			{
				if (recurrencePositionColumn == null)
				{
					recurrencePositionColumn = table.Columns["RecurrencePosition"];
					if (recurrencePositionColumn == null)
					{
						recurrencePositionColumn = columnNotPresent;
					}
				}
				return recurrencePositionColumn.Ordinal;
			}
		}

		public int RES_UIDColumn
		{
			get
			{
				if (res_UIDColumn == null)
				{
					res_UIDColumn = table.Columns["RES_UID"];
					if (res_UIDColumn == null)
					{
						res_UIDColumn = columnNotPresent;
					}
				}
				return res_UIDColumn.Ordinal;
			}
		}

		internal DataColumnInformation(DataTable table)
		{
			this.table = table;
		}
	}

	private DataTable table;

	private DataColumnInformation columnInformation;

	private CalendarFieldTracker tracker;

	public DataColumnInformation ColumnInformation => columnInformation;

	public CalendarFieldTracker Tracker
	{
		get
		{
			return tracker;
		}
		set
		{
			tracker = value;
		}
	}

	public int Count => table.Rows.Count;

	public CalendarExceptionsDataRowAdapter this[int index] => GetAdapterForRow(table.Rows[index]);

	public DataTable Table => table;

	protected CalendarExceptionsDataTableAdapterBase(CalendarDataSet.CalendarExceptionsDataTable table)
		: this(table, new DataColumnInformation(table))
	{
	}

	protected CalendarExceptionsDataTableAdapterBase(CalendarDataSet.CalendarExceptionsDataTable table, DataColumnInformation columnInformation)
	{
		this.table = table;
		this.columnInformation = columnInformation;
	}

	protected CalendarExceptionsDataTableAdapterBase(ResourceDataSet.CalendarExceptionsDataTable table)
		: this(table, new DataColumnInformation(table))
	{
	}

	protected CalendarExceptionsDataTableAdapterBase(ResourceDataSet.CalendarExceptionsDataTable table, DataColumnInformation columnInformation)
	{
		this.table = table;
		this.columnInformation = columnInformation;
	}

	public CalendarExceptionsDataRowAdapter NewCalendarExceptionsRow()
	{
		return GetAdapterForRow(table.NewRow());
	}

	public void AddCalendarExceptionsRow(CalendarExceptionsDataRowAdapter row)
	{
		table.Rows.Add(row);
	}

	public void AcceptChanges()
	{
		table.AcceptChanges();
	}

	internal CalendarExceptionsDataRowAdapter GetAdapterForRow(DataRow row)
	{
		if (row == null)
		{
			return null;
		}
		return new CalendarExceptionsDataRowAdapter((CalendarExceptionsDataTableAdapter)this, row);
	}

	public static implicit operator DataTable(CalendarExceptionsDataTableAdapterBase tableAdapter)
	{
		return tableAdapter.Table;
	}
}
