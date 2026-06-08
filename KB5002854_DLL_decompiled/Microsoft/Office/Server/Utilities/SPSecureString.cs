using System.Runtime.InteropServices;
using System.Security;

namespace Microsoft.Office.Server.Utilities;

internal static class SPSecureString
{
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

	internal static string ToString(SecureString sstrIn)
	{
		if (sstrIn == null)
		{
			return null;
		}
		return Marshal.PtrToStringBSTR(Marshal.SecureStringToBSTR(sstrIn));
	}
}
