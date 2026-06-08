using System;
using System.Data;

namespace Microsoft.Office.Project.Server.Schema;

public class PhysicalCalendarsDataRowAdapter
{
	private PhysicalCalendarsDataTableAdapter tableAdapter;

	private DataRow row;

	protected PhysicalCalendarsDataTableAdapter PhysicalCalendarsTableAdapter => tableAdapter;

	public Guid PROJ_UID
	{
		get
		{
			return (Guid)row[tableAdapter.ColumnInformation.PROJ_UIDColumn, (RowState == DataRowState.Deleted) ? DataRowVersion.Original : DataRowVersion.Current];
		}
		set
		{
			row[tableAdapter.ColumnInformation.PROJ_UIDColumn] = value;
		}
	}

	public Guid CAL_UID
	{
		get
		{
			return (Guid)row[tableAdapter.ColumnInformation.CAL_UIDColumn, (RowState == DataRowState.Deleted) ? DataRowVersion.Original : DataRowVersion.Current];
		}
		set
		{
			row[tableAdapter.ColumnInformation.CAL_UIDColumn] = value;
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
			row[tableAdapter.ColumnInformation.CAL_NAMEColumn] = value;
		}
	}

	public Guid CAL_BASE_UID
	{
		get
		{
			return (Guid)row[tableAdapter.ColumnInformation.CAL_BASE_UIDColumn, (RowState == DataRowState.Deleted) ? DataRowVersion.Original : DataRowVersion.Current];
		}
		set
		{
			row[tableAdapter.ColumnInformation.CAL_BASE_UIDColumn] = value;
		}
	}

	public bool CAL_IS_BASE_CAL
	{
		get
		{
			return (bool)row[tableAdapter.ColumnInformation.CAL_IS_BASE_CALColumn, (RowState == DataRowState.Deleted) ? DataRowVersion.Original : DataRowVersion.Current];
		}
		set
		{
			row[tableAdapter.ColumnInformation.CAL_IS_BASE_CALColumn] = value;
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
			row[tableAdapter.ColumnInformation.CAL_IS_STANDARD_CALColumn] = value;
		}
	}

	public byte[] CAL_BINARY_DATA
	{
		get
		{
			return (byte[])row[tableAdapter.ColumnInformation.CAL_BINARY_DATAColumn, (RowState == DataRowState.Deleted) ? DataRowVersion.Original : DataRowVersion.Current];
		}
		set
		{
			row[tableAdapter.ColumnInformation.CAL_BINARY_DATAColumn] = value;
		}
	}

	public byte[] CAL_INFO
	{
		get
		{
			return (byte[])row[tableAdapter.ColumnInformation.CAL_INFOColumn, (RowState == DataRowState.Deleted) ? DataRowVersion.Original : DataRowVersion.Current];
		}
		set
		{
			row[tableAdapter.ColumnInformation.CAL_INFOColumn] = value;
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
			row[tableAdapter.ColumnInformation.CAL_CHECKOUTDATEColumn] = value;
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
			row[tableAdapter.ColumnInformation.CAL_CHECKOUTBYColumn] = value;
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
			row[tableAdapter.ColumnInformation.CREATED_DATEColumn] = value;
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
			row[tableAdapter.ColumnInformation.MOD_DATEColumn] = value;
		}
	}

	public DataRowState RowState => row.RowState;

	public DataRow Row => row;

	internal PhysicalCalendarsDataRowAdapter(PhysicalCalendarsDataTableAdapter tableAdapter, DataRow row)
	{
		this.tableAdapter = tableAdapter;
		this.row = row;
	}

	public bool IsPROJ_UIDNull()
	{
		int pROJ_UIDColumn = tableAdapter.ColumnInformation.PROJ_UIDColumn;
		if (pROJ_UIDColumn == -1 || pROJ_UIDColumn >= tableAdapter.Table.Columns.Count)
		{
			return true;
		}
		DataColumn column = tableAdapter.Table.Columns[pROJ_UIDColumn];
		return row.IsNull(column, (RowState == DataRowState.Deleted) ? DataRowVersion.Original : DataRowVersion.Current);
	}

	public void SetPROJ_UIDNull()
	{
		row[tableAdapter.ColumnInformation.PROJ_UIDColumn] = Convert.DBNull;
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

	public bool IsCAL_BASE_UIDNull()
	{
		int cAL_BASE_UIDColumn = tableAdapter.ColumnInformation.CAL_BASE_UIDColumn;
		if (cAL_BASE_UIDColumn == -1 || cAL_BASE_UIDColumn >= tableAdapter.Table.Columns.Count)
		{
			return true;
		}
		DataColumn column = tableAdapter.Table.Columns[cAL_BASE_UIDColumn];
		return row.IsNull(column, (RowState == DataRowState.Deleted) ? DataRowVersion.Original : DataRowVersion.Current);
	}

	public void SetCAL_BASE_UIDNull()
	{
		row[tableAdapter.ColumnInformation.CAL_BASE_UIDColumn] = Convert.DBNull;
	}

	public bool IsCAL_IS_BASE_CALNull()
	{
		int cAL_IS_BASE_CALColumn = tableAdapter.ColumnInformation.CAL_IS_BASE_CALColumn;
		if (cAL_IS_BASE_CALColumn == -1 || cAL_IS_BASE_CALColumn >= tableAdapter.Table.Columns.Count)
		{
			return true;
		}
		DataColumn column = tableAdapter.Table.Columns[cAL_IS_BASE_CALColumn];
		return row.IsNull(column, (RowState == DataRowState.Deleted) ? DataRowVersion.Original : DataRowVersion.Current);
	}

	public void SetCAL_IS_BASE_CALNull()
	{
		row[tableAdapter.ColumnInformation.CAL_IS_BASE_CALColumn] = Convert.DBNull;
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

	public bool IsCAL_BINARY_DATANull()
	{
		int cAL_BINARY_DATAColumn = tableAdapter.ColumnInformation.CAL_BINARY_DATAColumn;
		if (cAL_BINARY_DATAColumn == -1 || cAL_BINARY_DATAColumn >= tableAdapter.Table.Columns.Count)
		{
			return true;
		}
		DataColumn column = tableAdapter.Table.Columns[cAL_BINARY_DATAColumn];
		return row.IsNull(column, (RowState == DataRowState.Deleted) ? DataRowVersion.Original : DataRowVersion.Current);
	}

	public void SetCAL_BINARY_DATANull()
	{
		row[tableAdapter.ColumnInformation.CAL_BINARY_DATAColumn] = Convert.DBNull;
	}

	public bool IsCAL_INFONull()
	{
		int cAL_INFOColumn = tableAdapter.ColumnInformation.CAL_INFOColumn;
		if (cAL_INFOColumn == -1 || cAL_INFOColumn >= tableAdapter.Table.Columns.Count)
		{
			return true;
		}
		DataColumn column = tableAdapter.Table.Columns[cAL_INFOColumn];
		return row.IsNull(column, (RowState == DataRowState.Deleted) ? DataRowVersion.Original : DataRowVersion.Current);
	}

	public void SetCAL_INFONull()
	{
		row[tableAdapter.ColumnInformation.CAL_INFOColumn] = Convert.DBNull;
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

	public static implicit operator DataRow(PhysicalCalendarsDataRowAdapter rowAdapter)
	{
		return rowAdapter.Row;
	}
}
