using System;
using System.Data;

namespace Microsoft.AnalysisServices.AdomdServer;

internal sealed class AdomdReaderSchemaInfo : IDisposable
{
	public DataTable mp_schemaTable;

	public AdomdReaderSchemaInfo[] m_arChildren;

	public AdomdReaderSchemaInfo(int nFieldCount)
	{
		AdomdReaderSchemaInfo[] array = (m_arChildren = new AdomdReaderSchemaInfo[nFieldCount]);
		int num = 0;
		if (0 < nFieldCount)
		{
			do
			{
				array[num] = null;
				num++;
			}
			while (num < nFieldCount);
		}
		mp_schemaTable = null;
	}

	protected sealed void Finalize()
	{
		Dispose();
	}

	public sealed void Dispose()
	{
		mp_schemaTable = null;
		m_arChildren = null;
		GC.SuppressFinalize(this);
	}

	public void _007Bdtor_007D()
	{
		GC.SuppressFinalize(this);
		Finalize();
	}
}
