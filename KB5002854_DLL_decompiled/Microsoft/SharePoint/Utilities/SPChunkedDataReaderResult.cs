using System;
using System.Data.SqlClient;

namespace Microsoft.SharePoint.Utilities;

internal class SPChunkedDataReaderResult
{
	private const int c_defaultRows = 64;

	private SPChunked2DObjectArray m_array;

	private int m_nRow;

	private int m_nRowCount;

	private int m_nColumnCount;

	public int FieldCount => m_nColumnCount;

	public bool HasRows => m_nRowCount > 0;

	public object this[int i] => m_array[i, m_nRow];

	public SPChunkedDataReaderResult()
	{
		m_nRow = -1;
		m_nRowCount = 0;
		m_nColumnCount = 0;
	}

	public void InitFromReader(SqlDataReader reader)
	{
		m_nColumnCount = reader.FieldCount;
		m_array = new SPChunked2DObjectArray(m_nColumnCount, 64);
		while (reader.Read())
		{
			if (m_nRowCount >= m_array.Dimension1Length)
			{
				m_array.Resize(m_nRowCount + 1);
			}
			for (int i = 0; i < m_nColumnCount; i++)
			{
				m_array[i, m_nRowCount] = reader.GetValue(i);
			}
			m_nRowCount++;
		}
	}

	public bool Read()
	{
		if (m_nRow < m_nRowCount)
		{
			m_nRow++;
		}
		return m_nRow < m_nRowCount;
	}

	public object GetValue(int i)
	{
		return this[i];
	}

	public bool IsDBNull(int i)
	{
		return DBNull.Value.Equals(GetValue(i));
	}

	public void Close()
	{
		m_array = null;
	}

	public void Dispose()
	{
		m_array = null;
	}
}
