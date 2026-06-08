using System;
using System.Collections.Generic;
using System.Data;

namespace Microsoft.Office.Project.Server.Utility.JsGrid;

internal class TableInfoFieldValueWriter : IFieldValueWriter
{
	private TableQueryInfo _tableInfo;

	public TableInfoFieldValueWriter(TableQueryInfo tbl)
	{
		_tableInfo = tbl;
	}

	public void WriteFieldValue(Guid recordKey, string fieldKey, object value, bool isListValue)
	{
		DataRow dataRowByRecordUidKey = _tableInfo.GetDataRowByRecordUidKey(recordKey);
		if (dataRowByRecordUidKey == null)
		{
			return;
		}
		if (isListValue)
		{
			IList<object> list = dataRowByRecordUidKey.Field<IList<object>>(fieldKey);
			if (list == null)
			{
				dataRowByRecordUidKey.SetField(fieldKey, list = new List<object>());
			}
			list.Add(value);
		}
		else
		{
			dataRowByRecordUidKey.SetField(fieldKey, value);
		}
	}
}
