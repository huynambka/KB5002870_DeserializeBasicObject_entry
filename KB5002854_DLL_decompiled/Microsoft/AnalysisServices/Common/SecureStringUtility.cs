using System;
using System.Runtime.InteropServices;
using System.Security;

namespace Microsoft.AnalysisServices.Common;

public static class SecureStringUtility
{
	public static SecureString ToSecureString(this string value)
	{
		if (value == null)
		{
			throw new ArgumentNullException("value");
		}
		SecureString secureString = null;
		try
		{
			secureString = new SecureString();
			foreach (char c in value)
			{
				secureString.AppendChar(c);
			}
			return secureString;
		}
		catch (Exception)
		{
			secureString?.Dispose();
			throw;
		}
	}

	public static string ConvertToString(this SecureString value)
	{
		if (value == null)
		{
			throw new ArgumentNullException("value");
		}
		IntPtr intPtr = Marshal.SecureStringToBSTR(value);
		string result = Marshal.PtrToStringBSTR(intPtr);
		Marshal.ZeroFreeBSTR(intPtr);
		return result;
	}
}
