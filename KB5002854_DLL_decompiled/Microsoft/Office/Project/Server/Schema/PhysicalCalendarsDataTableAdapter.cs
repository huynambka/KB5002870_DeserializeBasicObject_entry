using System.Data;

namespace Microsoft.Office.Project.Server.Schema;

public class PhysicalCalendarsDataTableAdapter
{
	public class DataColumnInformation
	{
		public const string PROJ_UID = "PROJ_UID";

		public const string CAL_UID = "CAL_UID";

		public const string CAL_NAME = "CAL_NAME";

		public const string CAL_BASE_UID = "CAL_BASE_UID";

		public const string CAL_IS_BASE_CAL = "CAL_IS_BASE_CAL";

		public const string CAL_IS_STANDARD_CAL = "CAL_IS_STANDARD_CAL";

		public const string CAL_BINARY_DATA = "CAL_BINARY_DATA";

		public const string CAL_INFO = "CAL_INFO";

		public const string CAL_CHECKOUTDATE = "CAL_CHECKOUTDATE";

		public const string CAL_CHECKOUTBY = "CAL_CHECKOUTBY";

		public const string CREATED_DATE = "CREATED_DATE";

		public const string MOD_DATE = "MOD_DATE";

		private DataTable table;

		private static DataColumn columnNotPresent = new DataColumn();

		private DataColumn proj_UIDColumn;

		private DataColumn cal_UIDColumn;

		private DataColumn cal_NAMEColumn;

		private DataColumn cal_BASE_UIDColumn;

		private DataColumn cal_IS_BASE_CALColumn;

		private DataColumn cal_IS_STANDARD_CALColumn;

		private DataColumn cal_BINARY_DATAColumn;

		private DataColumn cal_INFOColumn;

		private DataColumn cal_CHECKOUTDATEColumn;

		private DataColumn cal_CHECKOUTBYColumn;

		private DataColumn created_DATEColumn;

		private DataColumn mod_DATEColumn;

		public int PROJ_UIDColumn
		{
			get
			{
				if (proj_UIDColumn == null)
				{
					proj_UIDColumn = table.Columns["PROJ_UID"];
					if (proj_UIDColumn == null)
					{
						proj_UIDColumn = columnNotPresent;
					}
				}
				return proj_UIDColumn.Ordinal;
			}
		}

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

		public int CAL_BASE_UIDColumn
		{
			get
			{
				if (cal_BASE_UIDColumn == null)
				{
					cal_BASE_UIDColumn = table.Columns["CAL_BASE_UID"];
					if (cal_BASE_UIDColumn == null)
					{
						cal_BASE_UIDColumn = columnNotPresent;
					}
				}
				return cal_BASE_UIDColumn.Ordinal;
			}
		}

		public int CAL_IS_BASE_CALColumn
		{
			get
			{
				if (cal_IS_BASE_CALColumn == null)
				{
					cal_IS_BASE_CALColumn = table.Columns["CAL_IS_BASE_CAL"];
					if (cal_IS_BASE_CALColumn == null)
					{
						cal_IS_BASE_CALColumn = columnNotPresent;
					}
				}
				return cal_IS_BASE_CALColumn.Ordinal;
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

		public int CAL_BINARY_DATAColumn
		{
			get
			{
				if (cal_BINARY_DATAColumn == null)
				{
					cal_BINARY_DATAColumn = table.Columns["CAL_BINARY_DATA"];
					if (cal_BINARY_DATAColumn == null)
					{
						cal_BINARY_DATAColumn = columnNotPresent;
					}
				}
				return cal_BINARY_DATAColumn.Ordinal;
			}
		}

		public int CAL_INFOColumn
		{
			get
			{
				if (cal_INFOColumn == null)
				{
					cal_INFOColumn = table.Columns["CAL_INFO"];
					if (cal_INFOColumn == null)
					{
						cal_INFOColumn = columnNotPresent;
					}
				}
				return cal_INFOColumn.Ordinal;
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

		internal DataColumnInformation(DataTable table)
		{
			this.table = table;
		}
	}

	private DataTable table;

	private DataColumnInformation columnInformation;

	public DataColumnInformation ColumnInformation => columnInformation;

	public int Count => table.Rows.Count;

	public PhysicalCalendarsDataRowAdapter this[int index] => GetAdapterForRow(table.Rows[index]);

	public DataTable Table => table;

	public PhysicalCalendarsDataTableAdapter(DataTable table)
		: this(table, new DataColumnInformation(table))
	{
	}

	public PhysicalCalendarsDataTableAdapter(DataTable table, DataColumnInformation columnInformation)
	{
		this.table = table;
		this.columnInformation = columnInformation;
	}

	public PhysicalCalendarsDataRowAdapter NewPhysicalCalendarsRow()
	{
		return GetAdapterForRow(table.NewRow());
	}

	public void AddPhysicalCalendarsRow(PhysicalCalendarsDataRowAdapter row)
	{
		table.Rows.Add(row);
	}

	public void AcceptChanges()
	{
		table.AcceptChanges();
	}

	internal PhysicalCalendarsDataRowAdapter GetAdapterForRow(DataRow row)
	{
		if (row == null)
		{
			return null;
		}
		return new PhysicalCalendarsDataRowAdapter(this, row);
	}

	public static implicit operator DataTable(PhysicalCalendarsDataTableAdapter tableAdapter)
	{
		return tableAdapter.Table;
	}
}
