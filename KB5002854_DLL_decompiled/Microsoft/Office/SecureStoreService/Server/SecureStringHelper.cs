using System;
using System.Runtime.InteropServices;
using System.Security;
using System.Security.Cryptography;
using System.Text;

namespace Microsoft.Office.SecureStoreService.Server;

internal static class SecureStringHelper
{
	private static RNGCryptoServiceProvider rngCryptoServiceProvider;

	private static object rngCryptoServiceProviderLock = new object();

	private static RNGCryptoServiceProvider RNGProvider
	{
		get
		{
			if (rngCryptoServiceProvider == null)
			{
				lock (rngCryptoServiceProviderLock)
				{
					if (rngCryptoServiceProvider == null)
					{
						rngCryptoServiceProvider = new RNGCryptoServiceProvider();
					}
				}
			}
			return rngCryptoServiceProvider;
		}
	}

	internal static void ClearChars(char[] buffer)
	{
		if (buffer != null)
		{
			for (int i = 0; i < buffer.Length; i++)
			{
				buffer[i] = '0';
			}
		}
	}

	internal static char[] GetChars(SecureString secureString)
	{
		if (secureString == null)
		{
			return null;
		}
		IntPtr intPtr = IntPtr.Zero;
		char[] array = new char[secureString.Length];
		try
		{
			intPtr = Marshal.SecureStringToBSTR(secureString);
			Marshal.Copy(intPtr, array, 0, secureString.Length);
			return array;
		}
		finally
		{
			if (intPtr != IntPtr.Zero)
			{
				Marshal.ZeroFreeBSTR(intPtr);
			}
		}
	}

	internal static void ClearBytes(byte[] buffer)
	{
		if (buffer != null)
		{
			RNGProvider.GetBytes(buffer);
		}
	}

	internal static byte[] GetBytes(SecureString secureString)
	{
		if (secureString == null)
		{
			return null;
		}
		char[] array = null;
		try
		{
			array = GetChars(secureString);
			return Encoding.UTF8.GetBytes(array);
		}
		finally
		{
			if (array != null)
			{
				ClearChars(array);
			}
		}
	}

	internal static SecureString MakeSecureString(byte[] inputBytes)
	{
		if (inputBytes == null)
		{
			return null;
		}
		SecureString secureString = new SecureString();
		char[] chars = Encoding.UTF8.GetChars(inputBytes);
		for (int i = 0; i < chars.Length; i++)
		{
			secureString.AppendChar(chars[i]);
			chars[i] = '0';
		}
		return secureString;
	}

	internal unsafe static SecureString MakeFastSecureString(byte[] bytes)
	{
		if (bytes == null)
		{
			return null;
		}
		char[] chars = Encoding.UTF8.GetChars(bytes);
		fixed (char* value = chars)
		{
			SecureString result = new SecureString(value, chars.Length);
			Array.Clear(chars, 0, chars.Length);
			return result;
		}
	}

	internal static SecureString MakeSecureString(string str)
	{
		if (str == null)
		{
			return null;
		}
		SecureString secureString = new SecureString();
		char[] array = str.ToCharArray();
		for (int i = 0; i < array.Length; i++)
		{
			secureString.AppendChar(array[i]);
			array[i] = '0';
		}
		return secureString;
	}

	internal static string MakeStringFromSecureString(SecureString secureStr)
	{
		if (secureStr == null)
		{
			return null;
		}
		IntPtr intPtr = IntPtr.Zero;
		string empty = string.Empty;
		try
		{
			intPtr = Marshal.SecureStringToBSTR(secureStr);
			return Marshal.PtrToStringBSTR(intPtr);
		}
		finally
		{
			Marshal.ZeroFreeBSTR(intPtr);
		}
	}
}
