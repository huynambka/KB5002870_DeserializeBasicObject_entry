using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.IO;

namespace Microsoft.SharePoint;

internal sealed class SPFileFragmentCollection : List<SPFileFragment>, IDisposable
{
	private bool m_disposed;

	public SPFileFragmentCollection()
		: base(0)
	{
	}

	public void Dispose()
	{
		if (m_disposed)
		{
			return;
		}
		using (Enumerator enumerator = GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				SPFileFragment current = enumerator.Current;
				current.Dispose();
			}
		}
		m_disposed = true;
	}

	internal void AddFragments(SPFileFragmentManager fm, SqlDataReader dr)
	{
		_ = base.Count;
		while (true)
		{
			if (dr.Read() && dr.FieldCount == 5)
			{
				SPFileFragmentId id = new SPFileFragmentId(dr, 0);
				SPFileFragmentPartition part = new SPFileFragmentPartition(dr, 1);
				SPFileFragmentTag tag = (dr.IsDBNull(2) ? null : new SPFileFragmentTag(dr, 2));
				int @int = dr.GetInt32(3);
				Stream stream = null;
				stream = ((!dr.IsDBNull(4)) ? fm.File.FileStreamFactory.CreateStream(dr, 4) : new MemoryStream(0));
				Add(new SPFileFragment(id, tag, part, stream, @int, 0));
			}
			else if (!dr.NextResult())
			{
				break;
			}
		}
		fm.File.FileStreamFactory.DiscardBuffer();
	}
}
