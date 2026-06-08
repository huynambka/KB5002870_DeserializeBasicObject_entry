using System;
using System.ComponentModel;
using System.Text;

namespace Microsoft.SharePoint.Utilities.Win32
{
	// Token: 0x020037E1 RID: 14305
	internal sealed class DSHandle : IDisposable
	{
		// Token: 0x06021104 RID: 135428 RVA: 0x00B7B5FA File Offset: 0x00B797FA
		public DSHandle()
		{
			this.m_Value = IntPtr.Zero;
		}

		// Token: 0x06021105 RID: 135429 RVA: 0x00B7B60D File Offset: 0x00B7980D
		public DSHandle(StringBuilder DomainController, StringBuilder DnsDomainName)
		{
			this.m_Value = IntPtr.Zero;
			if (AdvApi.DsBind(DomainController, DnsDomainName, out this.m_Value) != 0)
			{
				this.m_Value = IntPtr.Zero;
				throw new Win32Exception();
			}
		}

		// Token: 0x06021106 RID: 135430 RVA: 0x00B7B640 File Offset: 0x00B79840
		~DSHandle()
		{
			this.UnBind();
		}

		// Token: 0x06021107 RID: 135431 RVA: 0x00B7B66C File Offset: 0x00B7986C
		public void Dispose()
		{
			this.UnBind();
			GC.SuppressFinalize(this);
		}

		// Token: 0x06021108 RID: 135432 RVA: 0x00B7B67A File Offset: 0x00B7987A
		public static implicit operator IntPtr(DSHandle handle)
		{
			return handle.m_Value;
		}

		// Token: 0x06021109 RID: 135433 RVA: 0x00B7B682 File Offset: 0x00B79882
		public void Close()
		{
			this.Dispose();
		}

		// Token: 0x0602110A RID: 135434 RVA: 0x00B7B68A File Offset: 0x00B7988A
		private void UnBind()
		{
			if (IntPtr.Zero != this.m_Value && AdvApi.DsUnBind(this.m_Value) != 0)
			{
				throw new Win32Exception();
			}
		}

		// Token: 0x0401AD60 RID: 109920
		private IntPtr m_Value;
	}
}
