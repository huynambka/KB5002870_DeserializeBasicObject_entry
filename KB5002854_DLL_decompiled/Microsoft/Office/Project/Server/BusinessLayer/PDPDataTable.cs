using System;
using System.Data;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class PDPDataTable : DataTable
{
	private const string UidColumn = "UID";

	private const string IsStatusColumn = "ISSTATUSPDP";

	private const string IndexColumn = "INDEX";

	private int nextIndex;

	private bool statusPdpAdded;

	internal bool ContainsStatusPDP => statusPdpAdded;

	internal static PDPDataTable GetInstance()
	{
		PDPDataTable pDPDataTable = new PDPDataTable();
		pDPDataTable.Columns.Add("UID", typeof(Guid));
		pDPDataTable.Columns.Add("ISSTATUSPDP", typeof(int));
		pDPDataTable.Columns.Add("INDEX", typeof(int));
		pDPDataTable.PrimaryKey = new DataColumn[1] { pDPDataTable.Columns["UID"] };
		return pDPDataTable;
	}

	protected PDPDataTable()
	{
	}

	internal void AddRow(Guid pdpUid, bool isStatusPdp)
	{
		DataRow dataRow = NewRow();
		dataRow["UID"] = pdpUid;
		if (isStatusPdp)
		{
			dataRow["ISSTATUSPDP"] = 1;
			statusPdpAdded = true;
		}
		else
		{
			dataRow["ISSTATUSPDP"] = 0;
		}
		dataRow["INDEX"] = nextIndex;
		base.Rows.Add(dataRow);
		nextIndex++;
	}

	internal DataSet ToDataSet()
	{
		DataSet dataSet = new DataSet();
		dataSet.Tables.Add(this);
		return dataSet;
	}
}
