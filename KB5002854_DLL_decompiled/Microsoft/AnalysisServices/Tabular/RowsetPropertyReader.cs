using System;
using System.Data;
using System.Xml;

namespace Microsoft.AnalysisServices.Tabular;

internal class RowsetPropertyReader : IPropertyReader
{
	private DataRow dataRow;

	public DataRow Row => dataRow;

	public void SetDataDow(DataRow row)
	{
		dataRow = row;
	}

	bool IPropertyReader.TryReadProperty<T>(string propName, out T propValue)
	{
		propValue = default(T);
		if (dataRow == null)
		{
			throw Utils.CreateOopsException("RowsetPropertyReader has not been initialized before calling TryReadProperty");
		}
		if (!dataRow.Table.Columns.Contains(propName))
		{
			return false;
		}
		System.Data.DataColumn dataColumn = dataRow.Table.Columns[propName];
		object obj = dataRow.ItemArray[dataColumn.Ordinal];
		if (obj is DBNull)
		{
			return false;
		}
		if (typeof(T) == typeof(ObjectId))
		{
			propValue = (T)(object)ObjectId.FromUInt64((ulong)obj);
		}
		else if (typeof(T).IsEnum)
		{
			propValue = (T)Enum.Parse(typeof(T), obj.ToString());
		}
		else if (typeof(T) == typeof(string) && obj is XmlReader)
		{
			propValue = (T)(object)obj.ToString();
		}
		else
		{
			propValue = (T)obj;
		}
		return true;
	}
}
