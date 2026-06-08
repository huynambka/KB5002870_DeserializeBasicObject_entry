using System;
using System.Runtime.InteropServices;
using System.Security;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x020020C9 RID: 8393
	internal static class SPSecureString
	{
		// Token: 0x060149A7 RID: 84391 RVA: 0x007F8388 File Offset: 0x007F6588
		internal static SecureString FromString(string strIn)
		{
			if (strIn == null)
			{
				return null;
			}
			SecureString secureString = new SecureString();
			foreach (char c in strIn)
			{
				secureString.AppendChar(c);
			}
			secureString.MakeReadOnly();
			return secureString;
		}

		// Token: 0x060149A8 RID: 84392 RVA: 0x007F83CC File Offset: 0x007F65CC
		internal static string ToString(SecureString sstrIn)
		{
			if (sstrIn == null)
			{
				return null;
			}
			IntPtr intPtr = Marshal.SecureStringToBSTR(sstrIn);
			string text = Marshal.PtrToStringBSTR(intPtr);
			Marshal.ZeroFreeBSTR(intPtr);
			return text;
		}

		// Token: 0x060149A9 RID: 84393 RVA: 0x007F83F3 File Offset: 0x007F65F3
		internal static bool Equals(SecureString stringA, SecureString stringB)
		{
			return string.Equals(SPSecureString.ToString(stringA), SPSecureString.ToString(stringB));
		}
	}
}
