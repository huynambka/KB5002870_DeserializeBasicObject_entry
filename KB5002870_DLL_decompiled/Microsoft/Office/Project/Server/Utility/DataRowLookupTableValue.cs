using System;
using System.Data;
using Microsoft.Office.Project.Server.BusinessLayer;

namespace Microsoft.Office.Project.Server.Utility;

internal class DataRowLookupTableValue : ILookupTableValueDataProvider
{
	private DataRow _data;

	public Guid LookupTableUid => _data.Field<Guid>("LT_UID");

	public bool IsLeafNode => _data.Field<int>(CustomFields._childCountColumnName) == 0;

	public DataRowLookupTableValue(DataRow data)
	{
		_data = data;
	}
}
