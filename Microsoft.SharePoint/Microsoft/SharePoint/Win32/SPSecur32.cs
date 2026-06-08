using System;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Text;

namespace Microsoft.SharePoint.Win32
{
	// Token: 0x020024A2 RID: 9378
	internal static class SPSecur32
	{
		// Token: 0x06016EF7 RID: 93943
		[DllImport("secur32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
		public static extern byte GetUserNameEx(SPSecur32.EXTENDED_NAME_FORMAT nameFormat, StringBuilder lpNameBuffer, ref ulong nSize);

		// Token: 0x06016EF8 RID: 93944 RVA: 0x008BF534 File Offset: 0x008BD734
		public static string GetUserNameEx(SPSecur32.EXTENDED_NAME_FORMAT nameFormat)
		{
			ulong num = 256UL;
			StringBuilder stringBuilder = new StringBuilder((int)num);
			if (SPSecur32.GetUserNameEx(nameFormat, stringBuilder, ref num) == 0)
			{
				int num2 = Marshal.GetLastWin32Error();
				if (num2 != 234)
				{
					throw new Win32Exception(num2);
				}
				stringBuilder = new StringBuilder((int)num);
				if (SPSecur32.GetUserNameEx(nameFormat, stringBuilder, ref num) == 0)
				{
					num2 = Marshal.GetLastWin32Error();
					throw new Win32Exception(num2);
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x0400EC63 RID: 60515
		private const string DllImportName = "secur32.dll";

		// Token: 0x020024A3 RID: 9379
		internal enum EXTENDED_NAME_FORMAT
		{
			// Token: 0x0400EC65 RID: 60517
			NameUnknown,
			// Token: 0x0400EC66 RID: 60518
			NameFullyQualifiedDN,
			// Token: 0x0400EC67 RID: 60519
			NameSamCompatible,
			// Token: 0x0400EC68 RID: 60520
			NameDisplay,
			// Token: 0x0400EC69 RID: 60521
			NameUniqueId = 6,
			// Token: 0x0400EC6A RID: 60522
			NameCanonical,
			// Token: 0x0400EC6B RID: 60523
			NameUserPrincipal,
			// Token: 0x0400EC6C RID: 60524
			NameCanonicalEx,
			// Token: 0x0400EC6D RID: 60525
			NameServicePrincipal,
			// Token: 0x0400EC6E RID: 60526
			NameDnsDomain = 12
		}
	}
}
