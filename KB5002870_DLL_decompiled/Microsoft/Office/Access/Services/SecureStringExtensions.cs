using System;
using System.Runtime.InteropServices;
using System.Security;

namespace Microsoft.Office.Access.Services;

internal static class SecureStringExtensions
{
	public static string ToInsecureString(this SecureString secureString)
	{
		IntPtr ptr = IntPtr.Zero;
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
