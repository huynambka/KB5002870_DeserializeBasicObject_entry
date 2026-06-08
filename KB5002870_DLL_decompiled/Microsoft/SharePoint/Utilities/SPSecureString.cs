using System;
using System.Runtime.InteropServices;
using System.Security;

namespace Microsoft.SharePoint.Utilities;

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
		IntPtr intPtr = Marshal.SecureStringToBSTR(sstrIn);
		string result = Marshal.PtrToStringBSTR(intPtr);
		Marshal.ZeroFreeBSTR(intPtr);
		return result;
	}

	internal static bool Equals(SecureString stringA, SecureString stringB)
	{
		return string.Equals(ToString(stringA), ToString(stringB));
	}
}
