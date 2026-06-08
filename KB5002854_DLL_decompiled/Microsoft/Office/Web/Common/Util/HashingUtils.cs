using System;
using System.Security.Cryptography;
using System.Text;

namespace Microsoft.Office.Web.Common.Util;

public static class HashingUtils
{
	public static string GetSha256Hash(string input)
	{
		return GetSha256Hash((input != null) ? Encoding.UTF8.GetBytes(input) : null);
	}

	public static string GetSha256Hash(byte[] input)
	{
		if (input == null)
		{
			return string.Empty;
		}
		return BitConverter.ToString(GetSha256HashBytesInternal(input));
	}

	public static byte[] GetSha256HashBytes(string input)
	{
		return GetSha256HashBytes((input != null) ? Encoding.UTF8.GetBytes(input) : null);
	}

	public static byte[] GetSha256HashBytes(byte[] input)
	{
		if (input == null)
		{
			return null;
		}
		return GetSha256HashBytesInternal(input);
	}

	private static byte[] GetSha256HashBytesInternal(byte[] input)
	{
		using HashAlgorithm hashAlgorithm = new SHA256CryptoServiceProvider();
		return hashAlgorithm.ComputeHash(input);
	}

	public static uint GetCrc32Hash(string input)
	{
		if (string.IsNullOrEmpty(input))
		{
			return 0u;
		}
		UnicodeEncoding unicodeEncoding = new UnicodeEncoding();
		return Crc.CalcCrc32(0u, unicodeEncoding.GetBytes(input));
	}
}
