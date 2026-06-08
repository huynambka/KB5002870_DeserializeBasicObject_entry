using System;
using System.Runtime.InteropServices;
using System.Security;

namespace Microsoft.Office.Visio.Server.GraphicsServer;

internal static class StringUtility
{
	internal static SecureString MakeSecureString(string stringToBeSecured)
	{
		if (string.IsNullOrEmpty(stringToBeSecured))
		{
			throw new ArgumentNullException("stringToBeSecured");
		}
		SecureString secureString = new SecureString();
		try
		{
			foreach (char c in stringToBeSecured)
			{
				secureString.AppendChar(c);
			}
			secureString.MakeReadOnly();
			SecureString result = secureString;
			secureString = null;
			return result;
		}
		finally
		{
			secureString?.Dispose();
		}
	}

	internal static string MakeStringFromSecureString(SecureString secureString)
	{
		IntPtr ptr = (IntPtr)0;
		try
		{
			ptr = Marshal.SecureStringToBSTR(secureString);
			return Marshal.PtrToStringBSTR(ptr);
		}
		finally
		{
			Marshal.FreeBSTR(ptr);
		}
	}
}
