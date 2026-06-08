using System.Collections.Generic;
using System.ComponentModel;

namespace Microsoft.Office.Visio.Server.Model;

internal sealed class DataRecordsetList : List<DataRecordset>
{
	private readonly LookupTable<long, DataRecordset> idTable;

	[Browsable(false)]
	public LookupTable<long, DataRecordset> IdTable => idTable;

	internal DataRecordsetList()
	{
		idTable = new LookupTable<long, DataRecordset>();
	}

	internal new void Add(DataRecordset recordset)
	{
		base.Add(recordset);
		((ILookupTable)idTable).Add((object)recordset.ID, (object)recordset);
	}
}
