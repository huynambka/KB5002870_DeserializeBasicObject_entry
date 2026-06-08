using System;
using System.Data;

namespace Microsoft.SharePoint.Administration;

internal sealed class SPServiceCallUsageField
{
	private const int StringSize = 256;

	private int m_ColumnIndex;

	private string m_Name;

	private SqlDbType m_SqlDataType;

	internal int ColumnIndex => SPUsageEntry.CommonColumnCount + m_ColumnIndex;

	internal string Name => m_Name;

	internal SqlDbType SqlDataType => m_SqlDataType;

	internal SPServiceCallUsageField(int columnIndex, string name, SqlDbType sqlDataType)
	{
		if (string.IsNullOrEmpty(name))
		{
			throw new ArgumentNullException("name");
		}
		m_ColumnIndex = columnIndex;
		m_Name = name;
		m_SqlDataType = sqlDataType;
	}

	internal SPColumnDefinition GetColumnDefinition()
	{
		SPColumnDefinition sPColumnDefinition = default(SPColumnDefinition);
		return (SqlDbType.NVarChar != m_SqlDataType && SqlDbType.VarChar != m_SqlDataType) ? new SPColumnDefinition(m_Name, m_SqlDataType) : new SPColumnDefinition(m_Name, m_SqlDataType, 256);
	}
}
