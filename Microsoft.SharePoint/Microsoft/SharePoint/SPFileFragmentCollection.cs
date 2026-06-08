using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.IO;

namespace Microsoft.SharePoint
{
	// Token: 0x02001475 RID: 5237
	internal sealed class SPFileFragmentCollection : List<SPFileFragment>, IDisposable
	{
		// Token: 0x0600D39F RID: 54175 RVA: 0x0053EAA4 File Offset: 0x0053CCA4
		public SPFileFragmentCollection()
			: base(0)
		{
		}

		// Token: 0x0600D3A0 RID: 54176 RVA: 0x0053EAB0 File Offset: 0x0053CCB0
		public void Dispose()
		{
			if (!this.m_disposed)
			{
				foreach (SPFileFragment spfileFragment in this)
				{
					spfileFragment.Dispose();
				}
				this.m_disposed = true;
			}
		}

		// Token: 0x0600D3A1 RID: 54177 RVA: 0x0053EB0C File Offset: 0x0053CD0C
		internal void AddFragments(SPFileFragmentManager fm, SqlDataReader dr)
		{
			int count = base.Count;
			for (;;)
			{
				if (!dr.Read() || dr.FieldCount != 5)
				{
					if (!dr.NextResult())
					{
						break;
					}
				}
				else
				{
					SPFileFragmentId spfileFragmentId = new SPFileFragmentId(dr, 0);
					SPFileFragmentPartition spfileFragmentPartition = new SPFileFragmentPartition(dr, 1);
					SPFileFragmentTag spfileFragmentTag = (dr.IsDBNull(2) ? null : new SPFileFragmentTag(dr, 2));
					int @int = dr.GetInt32(3);
					Stream stream;
					if (dr.IsDBNull(4))
					{
						stream = new MemoryStream(0);
					}
					else
					{
						stream = fm.File.FileStreamFactory.CreateStream(dr, 4);
					}
					base.Add(new SPFileFragment(spfileFragmentId, spfileFragmentTag, spfileFragmentPartition, stream, @int, 0));
				}
			}
			fm.File.FileStreamFactory.DiscardBuffer();
		}

		// Token: 0x0400863E RID: 34366
		private bool m_disposed;
	}
}
