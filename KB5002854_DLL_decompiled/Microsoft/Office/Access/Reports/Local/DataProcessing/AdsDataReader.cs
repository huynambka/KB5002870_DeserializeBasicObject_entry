using System;
using System.Data;
using System.Globalization;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.ReportingServices.DataProcessing;

namespace Microsoft.Office.Access.Reports.Local.DataProcessing;

internal class AdsDataReader : IDataReader, IDisposable
{
	private const int BeforeFirstRow = -1;

	private DataTable m_table;

	private int m_nextReadIndex = -1;

	int IDataReader.FieldCount => m_table.Columns.Count;

	internal AdsDataReader(DataTable table)
	{
		if (table == null)
		{
			ULS.ShipAssertTag(963802416u, ULSCat.msoulscat_ACCSRV14_Data, false, "AdsDataReader.AdsDataReader: table is null.");
			throw new ArgumentNullException("table");
		}
		m_table = table;
	}

	Type IDataReader.GetFieldType(int fieldIndex)
	{
		ValidateFieldIndex(fieldIndex);
		return m_table.Columns[fieldIndex].DataType;
	}

	string IDataReader.GetName(int fieldIndex)
	{
		ValidateFieldIndex(fieldIndex);
		return m_table.Columns[fieldIndex].ColumnName;
	}

	int IDataReader.GetOrdinal(string fieldName)
	{
		if (!m_table.Columns.Contains(fieldName))
		{
			ULS.SendTraceTag(1630697588u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.High, "AdsDataReader.GetOrdinal: column '{0}' does not exist in the data table.", fieldName);
			throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, "The column '{0}' does not exist in the data table.", new object[1] { fieldName }));
		}
		return m_table.Columns[fieldName].Ordinal;
	}

	object IDataReader.GetValue(int fieldIndex)
	{
		ValidateFieldIndex(fieldIndex);
		return m_table.Rows[m_nextReadIndex][fieldIndex];
	}

	bool IDataReader.Read()
	{
		return ++m_nextReadIndex < m_table.Rows.Count;
	}

	public void Dispose()
	{
	}

	private void ValidateFieldIndex(int fieldIndex)
	{
		if (fieldIndex < 0 || fieldIndex >= m_table.Columns.Count)
		{
			ULS.SendTraceTag(1630697589u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.High, "AdsDataReader.ValidateFieldIndex: Column index {0} is out of range in the data table.", fieldIndex);
			throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, "The column index '{0}' does not exist in the data table.", new object[1] { fieldIndex }));
		}
	}
}
