using System;

namespace Microsoft.SharePoint.Utilities.Win32
{
	// Token: 0x020037E2 RID: 14306
	internal sealed class LibraryHandle : IDisposable
	{
		// Token: 0x0602110B RID: 135435 RVA: 0x00B7B6B1 File Offset: 0x00B798B1
		public LibraryHandle()
		{
			this.m_Value = IntPtr.Zero;
		}

		// Token: 0x0602110C RID: 135436 RVA: 0x00B7B6C4 File Offset: 0x00B798C4
		public LibraryHandle(IntPtr hHandle)
		{
			this.m_Value = hHandle;
		}

		// Token: 0x0602110D RID: 135437 RVA: 0x00B7B6D4 File Offset: 0x00B798D4
		~LibraryHandle()
		{
			if (IntPtr.Zero != this.m_Value && Kernel.FreeLibrary(this.m_Value))
			{
				this.m_Value = IntPtr.Zero;
			}
		}

		// Token: 0x0602110E RID: 135438 RVA: 0x00B7B724 File Offset: 0x00B79924
		public void Dispose()
		{
			if (IntPtr.Zero != this.m_Value)
			{
				Kernel.FreeLibrary(this.m_Value);
				this.m_Value = IntPtr.Zero;
			}
			GC.SuppressFinalize(this);
		}

		// Token: 0x0602110F RID: 135439 RVA: 0x00B7B755 File Offset: 0x00B79955
		public static implicit operator IntPtr(LibraryHandle handler)
		{
			return handler.m_Value;
		}

		// Token: 0x0401AD61 RID: 109921
		private IntPtr m_Value;
	}
}
