using System;

namespace Microsoft.SharePoint.Utilities.Win32
{
	// Token: 0x020037E0 RID: 14304
	internal sealed class KernelHandle : IDisposable
	{
		// Token: 0x060210FE RID: 135422 RVA: 0x00B7B55B File Offset: 0x00B7975B
		public KernelHandle()
		{
			this.m_Value = IntPtr.Zero;
		}

		// Token: 0x060210FF RID: 135423 RVA: 0x00B7B56E File Offset: 0x00B7976E
		public KernelHandle(IntPtr hObject)
		{
			this.m_Value = hObject;
		}

		// Token: 0x06021100 RID: 135424 RVA: 0x00B7B580 File Offset: 0x00B79780
		~KernelHandle()
		{
			if (IntPtr.Zero != this.m_Value)
			{
				Kernel.CloseHandle(this.m_Value);
			}
		}

		// Token: 0x06021101 RID: 135425 RVA: 0x00B7B5C4 File Offset: 0x00B797C4
		public void Dispose()
		{
			if (IntPtr.Zero != this.m_Value)
			{
				Kernel.CloseHandle(this.m_Value);
			}
			GC.SuppressFinalize(this);
		}

		// Token: 0x06021102 RID: 135426 RVA: 0x00B7B5EA File Offset: 0x00B797EA
		public static implicit operator IntPtr(KernelHandle handle)
		{
			return handle.m_Value;
		}

		// Token: 0x06021103 RID: 135427 RVA: 0x00B7B5F2 File Offset: 0x00B797F2
		public void Close()
		{
			this.Dispose();
		}

		// Token: 0x0401AD5F RID: 109919
		private IntPtr m_Value;
	}
}
