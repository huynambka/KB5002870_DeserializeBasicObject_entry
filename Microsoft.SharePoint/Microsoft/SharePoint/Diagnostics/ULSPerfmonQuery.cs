using System;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002C16 RID: 11286
	internal class ULSPerfmonQuery : IDisposable
	{
		// Token: 0x0601B3BE RID: 111550 RVA: 0x0095BBE0 File Offset: 0x00959DE0
		private ULSPerfmonQuery(PCIDBase pcid, int instanceHandle)
		{
			this.m_handle = ULS.PerfmonOpenQuery(pcid, instanceHandle);
		}

		// Token: 0x0601B3BF RID: 111551 RVA: 0x0095BBF8 File Offset: 0x00959DF8
		public static ULSPerfmonQuery OpenQuery(PCIDBase pcid, int instanceHandle)
		{
			if (pcid == null)
			{
				return null;
			}
			ULSPerfmonQuery ulsperfmonQuery = new ULSPerfmonQuery(pcid, instanceHandle);
			if (ulsperfmonQuery.m_handle.IsInvalid)
			{
				return null;
			}
			return ulsperfmonQuery;
		}

		// Token: 0x0601B3C0 RID: 111552 RVA: 0x0095BC24 File Offset: 0x00959E24
		public static ULSPerfmonQuery OpenQuery(PCIDBase pcid, ULSPerfmonInstance instance)
		{
			if (pcid == null || instance == null)
			{
				return null;
			}
			ULSPerfmonQuery ulsperfmonQuery = new ULSPerfmonQuery(pcid, instance.GetHandle());
			if (ulsperfmonQuery.m_handle.IsInvalid)
			{
				return null;
			}
			return ulsperfmonQuery;
		}

		// Token: 0x0601B3C1 RID: 111553 RVA: 0x0095BC56 File Offset: 0x00959E56
		public bool GetLongValue(out long value)
		{
			value = 0L;
			return !this.m_disposed && ULS.PerfmonGetLongValue(this.m_handle, out value);
		}

		// Token: 0x0601B3C2 RID: 111554 RVA: 0x0095BC72 File Offset: 0x00959E72
		public bool GetDoubleValue(out double value)
		{
			value = 0.0;
			return !this.m_disposed && ULS.PerfmonGetDoubleValue(this.m_handle, out value);
		}

		// Token: 0x0601B3C3 RID: 111555 RVA: 0x0095BC98 File Offset: 0x00959E98
		public void Dispose()
		{
			this.m_disposed = true;
			try
			{
				this.m_handle.Dispose();
			}
			catch (Exception ex)
			{
				ULS.SendExceptionTag(963862837U, ULSCat.msoulscat_ULS, ex);
			}
		}

		// Token: 0x04011EA8 RID: 73384
		private bool m_disposed;

		// Token: 0x04011EA9 RID: 73385
		private ULS.PerfmonQueryHandle m_handle;
	}
}
