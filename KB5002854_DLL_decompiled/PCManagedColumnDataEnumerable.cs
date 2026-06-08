using System.Collections;
using System.Collections.Generic;

internal sealed class PCManagedColumnDataEnumerable : IEnumerable<string>
{
	private unsafe MDContext* m_pCtx;

	private string m_strTableName;

	private string m_strColumnName;

	private long m_cMaxRecords;

	public unsafe PCManagedColumnDataEnumerable(MDContext* in_rCtx, string in_strTableName, string in_strColumnName, long in_cMaxRecords)
	{
		m_pCtx = in_rCtx;
		m_strTableName = in_strTableName;
		m_strColumnName = in_strColumnName;
		m_cMaxRecords = in_cMaxRecords;
	}

	public unsafe PCManagedColumnDataEnumerable(MDContext* in_rCtx, string in_strTableName, string in_strColumnName)
	{
		m_pCtx = in_rCtx;
		m_strTableName = in_strTableName;
		m_strColumnName = in_strColumnName;
		m_cMaxRecords = long.MaxValue;
	}

	public unsafe sealed IEnumerator<string> GetEnumerator()
	{
		return new PCManagedColumnDataEnumerator(m_pCtx, m_strTableName, m_strColumnName, m_cMaxRecords);
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}
}
