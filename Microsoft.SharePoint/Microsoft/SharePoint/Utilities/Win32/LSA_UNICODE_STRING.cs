using System;
using System.Runtime.InteropServices;

namespace Microsoft.SharePoint.Utilities.Win32
{
	// Token: 0x020037D2 RID: 14290
	[StructLayout(LayoutKind.Sequential)]
	internal class LSA_UNICODE_STRING
	{
		// Token: 0x060210F8 RID: 135416 RVA: 0x00B7B4BC File Offset: 0x00B796BC
		public LSA_UNICODE_STRING()
			: this(string.Empty)
		{
		}

		// Token: 0x060210F9 RID: 135417 RVA: 0x00B7B4CC File Offset: 0x00B796CC
		public LSA_UNICODE_STRING(string buffer)
		{
			this.Buffer = buffer;
			if (buffer != null)
			{
				this.Length = (ushort)(this.Buffer.Length * 2);
				this.MaximumLength = this.Length;
				return;
			}
			this.Length = 0;
			this.MaximumLength = 0;
		}

		// Token: 0x060210FA RID: 135418 RVA: 0x00B7B518 File Offset: 0x00B79718
		public override string ToString()
		{
			return this.Buffer;
		}

		// Token: 0x0401ACE1 RID: 109793
		public ushort Length;

		// Token: 0x0401ACE2 RID: 109794
		public ushort MaximumLength;

		// Token: 0x0401ACE3 RID: 109795
		[MarshalAs(UnmanagedType.LPWStr)]
		public string Buffer;
	}
}
