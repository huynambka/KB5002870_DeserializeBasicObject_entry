using System.Data;

namespace Microsoft.Office.Project.Server.Schema;

public class CalendarsDataTableAdapterBase
{
	public class DataColumnInformation
	{
		public const string CAL_UID = "CAL_UID";

		public const string CAL_NAME = "CAL_NAME";

		public const string CAL_IS_STANDARD_CAL = "CAL_IS_STANDARD_CAL";

		public const string CAL_CHECKOUTBY = "CAL_CHECKOUTBY";

		public const string CAL_CHECKOUTDATE = "CAL_CHECKOUTDATE";

		public const string CREATED_DATE = "CREATED_DATE";

		public const string MOD_DATE = "MOD_DATE";

		public const string CalendarUniqueIdToDuplicate = "CalendarUniqueIdToDuplicate";

		private DataTable table;

		private static DataColumn columnNotPresent = new DataColumn();

		private DataColumn cal_UIDColumn;

		private DataColumn cal_NAMEColumn;

		private DataColumn cal_IS_STANDARD_CALColumn;

		private DataColumn cal_CHECKOUTBYColumn;

		private DataColumn cal_CHECKOUTDATEColumn;

		private DataColumn created_DATEColumn;

		private DataColumn mod_DATEColumn;

		private DataColumn calendarUniqueIdToDuplicateColumn;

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

		public int CAL_NAMEColumn
		{
			get
			{
				if (cal_NAMEColumn == null)
				{
					cal_NAMEColumn = table.Columns["CAL_NAME"];
					if (cal_NAMEColumn == null)
					{
						cal_NAMEColumn = columnNotPresent;
					}
				}
				return cal_NAMEColumn.Ordinal;
			}
		}

		public int CAL_IS_STANDARD_CALColumn
		{
			get
			{
				if (cal_IS_STANDARD_CALColumn == null)
				{
					cal_IS_STANDARD_CALColumn = table.Columns["CAL_IS_STANDARD_CAL"];
					if (cal_IS_STANDARD_CALColumn == null)
					{
						cal_IS_STANDARD_CALColumn = columnNotPresent;
					}
				}
				return cal_IS_STANDARD_CALColumn.Ordinal;
			}
		}

		public int CAL_CHECKOUTBYColumn
		{
			get
			{
				if (cal_CHECKOUTBYColumn == null)
				{
					cal_CHECKOUTBYColumn = table.Columns["CAL_CHECKOUTBY"];
					if (cal_CHECKOUTBYColumn == null)
					{
						cal_CHECKOUTBYColumn = columnNotPresent;
					}
				}
				return cal_CHECKOUTBYColumn.Ordinal;
			}
		}

		public int CAL_CHECKOUTDATEColumn
		{
			get
			{
				if (cal_CHECKOUTDATEColumn == null)
				{
					cal_CHECKOUTDATEColumn = table.Columns["CAL_CHECKOUTDATE"];
					if (cal_CHECKOUTDATEColumn == null)
					{
						cal_CHECKOUTDATEColumn = columnNotPresent;
					}
				}
				return cal_CHECKOUTDATEColumn.Ordinal;
			}
		}

		public int CREATED_DATEColumn
		{
			get
			{
				if (created_DATEColumn == null)
				{
					created_DATEColumn = table.Columns["CREATED_DATE"];
					if (created_DATEColumn == null)
					{
						created_DATEColumn = columnNotPresent;
					}
				}
				return created_DATEColumn.Ordinal;
			}
		}

		public int MOD_DATEColumn
		{
			get
			{
				if (mod_DATEColumn == null)
				{
					mod_DATEColumn = table.Columns["MOD_DATE"];
					if (mod_DATEColumn == null)
					{
						mod_DATEColumn = columnNotPresent;
					}
				}
				return mod_DATEColumn.Ordinal;
			}
		}

		public int CalendarUniqueIdToDuplicateColumn
		{
			get
			{
				if (calendarUniqueIdToDuplicateColumn == null)
				{
					calendarUniqueIdToDuplicateColumn = table.Columns["CalendarUniqueIdToDuplicate"];
					if (calendarUniqueIdToDuplicateColumn == null)
					{
						calendarUniqueIdToDuplicateColumn = columnNotPresent;
					}
				}
				return calendarUniqueIdToDuplicateColumn.Ordinal;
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

	public CalendarsDataRowAdapter this[int index] => GetAdapterForRow(table.Rows[index]);

	public DataTable Table => table;

	protected CalendarsDataTableAdapterBase(DataTable table)
		: this(table, new DataColumnInformation(table))
	{
	}

	protected CalendarsDataTableAdapterBase(DataTable table, DataColumnInformation columnInformation)
	{
		this.table = table;
		this.columnInformation = columnInformation;
	}

	public CalendarsDataRowAdapter NewCalendarsRow()
	{
		return GetAdapterForRow(table.NewRow());
	}

	public void AddCalendarsRow(CalendarsDataRowAdapter row)
	{
		table.Rows.Add(row);
	}

	public void AcceptChanges()
	{
		table.AcceptChanges();
	}

	internal CalendarsDataRowAdapter GetAdapterForRow(DataRow row)
	{
		if (row == null)
		{
			return null;
		}
		return new CalendarsDataRowAdapter((CalendarsDataTableAdapter)this, row);
	}

	public static implicit operator DataTable(CalendarsDataTableAdapterBase tableAdapter)
	{
		return tableAdapter.Table;
	}
}
