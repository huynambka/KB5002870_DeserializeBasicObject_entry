using System;
using Microsoft.Win32.SafeHandles;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002C17 RID: 11287
	internal class ULSPerfmonInstance : IDisposable
	{
		// Token: 0x0601B3C4 RID: 111556 RVA: 0x0095BCDC File Offset: 0x00959EDC
		internal int GetHandle()
		{
			return (int)this.m_handle;
		}

		// Token: 0x0601B3C5 RID: 111557 RVA: 0x0095BCEC File Offset: 0x00959EEC
		public ULSPerfmonInstance(POIDBase poid, string name)
		{
			int num = ULS.PerfmonInstanceCreate(poid, name);
			this.m_handle = new ULSPerfmonInstance.ULSPerfmonHandle(num);
			this.m_name = name;
		}

		// Token: 0x0601B3C6 RID: 111558 RVA: 0x0095BD1C File Offset: 0x00959F1C
		public void Dispose()
		{
			this.m_disposed = true;
			try
			{
				this.m_handle.Dispose();
			}
			catch (Exception ex)
			{
				ULS.SendExceptionTag(930309729U, ULSCat.msoulscat_ULS, ex);
			}
		}

		// Token: 0x0601B3C7 RID: 111559 RVA: 0x0095BD60 File Offset: 0x00959F60
		public void PerfmonEvent(PCIDBase pcid)
		{
			if (this.m_disposed)
			{
				throw new ObjectDisposedException(this.m_name);
			}
			ULS.PerfmonInstanceEvent((int)this.m_handle, pcid);
		}

		// Token: 0x0601B3C8 RID: 111560 RVA: 0x0095BD87 File Offset: 0x00959F87
		public void PerfmonSet(PCIDBase pcid, long value)
		{
			if (this.m_disposed)
			{
				throw new ObjectDisposedException(this.m_name);
			}
			ULS.PerfmonInstanceSet((int)this.m_handle, pcid, value);
		}

		// Token: 0x0601B3C9 RID: 111561 RVA: 0x0095BDAF File Offset: 0x00959FAF
		public void PerfmonIncrement(PCIDBase pcid, long value)
		{
			if (this.m_disposed)
			{
				throw new ObjectDisposedException(this.m_name);
			}
			ULS.PerfmonInstanceIncrement((int)this.m_handle, pcid, value);
		}

		// Token: 0x04011EAA RID: 73386
		private bool m_disposed;

		// Token: 0x04011EAB RID: 73387
		private readonly string m_name;

		// Token: 0x04011EAC RID: 73388
		private readonly ULSPerfmonInstance.ULSPerfmonHandle m_handle;

		// Token: 0x02002C18 RID: 11288
		private class ULSPerfmonHandle : SafeHandleZeroOrMinusOneIsInvalid
		{
			// Token: 0x0601B3CA RID: 111562 RVA: 0x0095BDD7 File Offset: 0x00959FD7
			internal ULSPerfmonHandle(int preexistingHandle)
				: base(true)
			{
				base.SetHandle(new IntPtr(preexistingHandle));
			}

			// Token: 0x0601B3CB RID: 111563 RVA: 0x0095BDEC File Offset: 0x00959FEC
			protected override bool ReleaseHandle()
			{
				if (this.handle != IntPtr.Zero)
				{
					ULS.PerfmonInstanceClose(this.handle.ToInt32());
					this.handle = IntPtr.Zero;
					return true;
				}
				return false;
			}

			// Token: 0x0601B3CC RID: 111564 RVA: 0x0095BE1E File Offset: 0x0095A01E
			public static explicit operator int(ULSPerfmonInstance.ULSPerfmonHandle o)
			{
				return o.handle.ToInt32();
			}
		}
	}
}
