using System.Collections.Generic;
using System.Data.SqlClient;

namespace Microsoft.SharePoint.Utilities;

internal class SPChunkedDataReader
{
	private List<SPChunkedDataReaderResult> m_results;

	private int m_iResult;

	private SPChunkedDataReaderResult Result => m_results[m_iResult];

	public int FieldCount => Result.FieldCount;

	public bool HasRows
	{
		get
		{
			foreach (SPChunkedDataReaderResult result in m_results)
			{
				if (result.HasRows)
				{
					return true;
				}
			}
			return false;
		}
	}

	public object this[int i] => Result[i];

	public SPChunkedDataReader()
	{
		m_results = new List<SPChunkedDataReaderResult>();
		m_iResult = 0;
	}

	public void InitFromReader(SqlDataReader reader)
	{
		do
		{
			SPChunkedDataReaderResult sPChunkedDataReaderResult = new SPChunkedDataReaderResult();
			sPChunkedDataReaderResult.InitFromReader(reader);
			m_results.Add(sPChunkedDataReaderResult);
		}
		while (reader.NextResult());
	}

	public bool Read()
	{
		return Result.Read();
	}

	public object GetValue(int i)
	{
		return this[i];
	}

	public void Close()
	{
		foreach (SPChunkedDataReaderResult result in m_results)
		{
			result.Close();
		}
	}

	public void Dispose()
	{
		Close();
	}

	public bool NextResult()
	{
		if (m_iResult < m_results.Count)
		{
			m_iResult++;
		}
		return m_iResult < m_results.Count;
	}
}
