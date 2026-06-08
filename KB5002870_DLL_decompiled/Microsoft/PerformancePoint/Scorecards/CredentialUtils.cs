using System;
using System.Runtime.InteropServices;
using System.Security;
using System.Text;

namespace Microsoft.PerformancePoint.Scorecards;

internal static class CredentialUtils
{
	public const string AuthHeaderBasic = "Basic";

	public const string AuthHeaderDigest = "Digest";

	public const string AuthHeaderKerberos = "Kerberos";

	public const string AuthHeaderNego2 = "Nego2";

	public const string AuthHeaderNegotiate = "Negotiate";

	public const string AuthHeaderNtlm = "NTLM";

	public const string AuthHeaderPassport = "Passport";

	public const int MaxPasswordLength = 256;

	public const int MaxUserNameLength = 513;

	public const int MaxDomainNameLength = 337;

	private const char UnicodeNullChar = '\0';

	public static SecureString MakeSecureString(StringBuilder sb)
	{
		if (sb == null)
		{
			return null;
		}
		SecureString secureString = new SecureString();
		for (int i = 0; i < sb.Length; i++)
		{
			secureString.AppendChar(sb[i]);
		}
		return secureString;
	}

	public static SecureString MakeSecureStringAndZeroOriginal(StringBuilder sb)
	{
		if (sb == null)
		{
			return null;
		}
		SecureString secureString = new SecureString();
		for (int i = 0; i < sb.Length; i++)
		{
			secureString.AppendChar(sb[i]);
			sb[i] = '\0';
		}
		return secureString;
	}

	public static void ZeroMemory(StringBuilder sb)
	{
		if (sb != null)
		{
			for (int i = 0; i < sb.Length; i++)
			{
				sb[i] = '\0';
			}
		}
	}

	public static SecureString MakeSecureStringFromPtr(IntPtr psz, int length)
	{
		SecureString secureString = new SecureString();
		for (int i = 0; i < length; i++)
		{
			char c = (char)Marshal.ReadInt16(psz, i * 2);
			if (c == '\0')
			{
				break;
			}
			secureString.AppendChar(c);
		}
		secureString.MakeReadOnly();
		return secureString;
	}

	public static SecureString MakeSecureStringFromPtr(IntPtr psz)
	{
		SecureString secureString = new SecureString();
		int num = 0;
		while (true)
		{
			char c = (char)Marshal.ReadInt16(psz, num++ * 2);
			if (c == '\0')
			{
				break;
			}
			secureString.AppendChar(c);
		}
		secureString.MakeReadOnly();
		return secureString;
	}

	public static string GetHttpOnlyCookiesForUrl(string url)
	{
		Uri baseUri = new Uri(url);
		Uri uri = new Uri(baseUri, "/");
		uint pchCookieData = 512u;
		StringBuilder stringBuilder = new StringBuilder((int)pchCookieData);
		if (!NativeMethods.InternetGetCookieEx(uri.ToString(), null, stringBuilder, ref pchCookieData, 8192u, IntPtr.Zero))
		{
			if (pchCookieData < 0)
			{
				return null;
			}
			stringBuilder = new StringBuilder((int)pchCookieData);
			if (!NativeMethods.InternetGetCookieEx(uri.ToString(), null, stringBuilder, ref pchCookieData, 8192u, IntPtr.Zero))
			{
				return null;
			}
		}
		return stringBuilder.ToString();
	}
}
