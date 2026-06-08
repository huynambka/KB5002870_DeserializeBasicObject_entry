using System;
using System.Runtime.InteropServices;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x02002701 RID: 9985
	internal class SPBstrPtr : IDisposable
	{
		// Token: 0x060180E3 RID: 98531 RVA: 0x00919444 File Offset: 0x00917644
		internal SPBstrPtr(int len)
		{
			this.m_ptr = new IntPtr(SPBstrPtr.NativeMethods.SysAllocStringLen(null, (uint)len).ToInt64());
			this.m_len = 0;
		}

		// Token: 0x060180E4 RID: 98532 RVA: 0x00919478 File Offset: 0x00917678
		~SPBstrPtr()
		{
			this.Dispose(false);
		}

		// Token: 0x060180E5 RID: 98533 RVA: 0x009194A8 File Offset: 0x009176A8
		internal long ToInt64()
		{
			return this.m_ptr.ToInt64();
		}

		// Token: 0x060180E6 RID: 98534 RVA: 0x009194B5 File Offset: 0x009176B5
		internal IntPtr GetIntPtr()
		{
			return this.m_ptr;
		}

		// Token: 0x060180E7 RID: 98535 RVA: 0x009194BD File Offset: 0x009176BD
		internal void AppendChars(char[] source, int len)
		{
			Marshal.Copy(source, 0, IntPtr.Add(this.m_ptr, this.m_len * Marshal.SystemDefaultCharSize), len);
			this.m_len += len;
		}

		// Token: 0x060180E8 RID: 98536 RVA: 0x009194EC File Offset: 0x009176EC
		internal void AppendInt16(short num)
		{
			Marshal.WriteInt16(IntPtr.Add(this.m_ptr, this.m_len * Marshal.SystemDefaultCharSize), num);
			this.m_len += 2;
		}

		// Token: 0x060180E9 RID: 98537 RVA: 0x00919519 File Offset: 0x00917719
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x060180EA RID: 98538 RVA: 0x00919528 File Offset: 0x00917728
		protected virtual void Dispose(bool isDisposing)
		{
			if (!this.m_Disposed)
			{
				SPBstrPtr.NativeMethods.SysFreeString(this.m_ptr);
				this.m_Disposed = true;
			}
		}

		// Token: 0x0400F500 RID: 62720
		private IntPtr m_ptr;

		// Token: 0x0400F501 RID: 62721
		private int m_len;

		// Token: 0x0400F502 RID: 62722
		private bool m_Disposed;

		// Token: 0x02002702 RID: 9986
		private class NativeMethods
		{
			// Token: 0x060180EB RID: 98539
			[DllImport("Oleaut32.dll", CharSet = CharSet.Unicode)]
			internal static extern IntPtr SysAllocStringLen([MarshalAs(UnmanagedType.LPWStr)] [In] string s, uint cch);

			// Token: 0x060180EC RID: 98540
			[DllImport("Oleaut32.dll", CharSet = CharSet.Unicode)]
			internal static extern void SysFreeString(IntPtr pbstr);
		}
	}
}
