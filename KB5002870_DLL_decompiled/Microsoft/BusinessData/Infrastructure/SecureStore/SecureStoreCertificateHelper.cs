using System;
using System.Runtime.InteropServices;
using System.Security;
using System.Security.Cryptography.X509Certificates;

namespace Microsoft.BusinessData.Infrastructure.SecureStore;

public static class SecureStoreCertificateHelper
{
	public static SecureString FromCertificate(X509Certificate2 certificate, X509ContentType contentType)
	{
		if (certificate == null)
		{
			throw new ArgumentNullException("certificate");
		}
		byte[] inArray = certificate.Export(contentType);
		return FromString(Convert.ToBase64String(inArray));
	}

	public static SecureString FromCertificate(X509Certificate2 certificate, SecureString password, X509ContentType contentType)
	{
		if (certificate == null)
		{
			throw new ArgumentNullException("certificate");
		}
		if (password == null)
		{
			throw new ArgumentNullException("password");
		}
		byte[] inArray = certificate.Export(contentType, password);
		return FromString(Convert.ToBase64String(inArray));
	}

	public static X509Certificate2 ToCertificate(SecureString credential)
	{
		if (credential == null)
		{
			throw new ArgumentNullException("credential");
		}
		byte[] rawData = Convert.FromBase64String(ToString(credential));
		return new X509Certificate2(rawData);
	}

	public static X509Certificate2 ToCertificate(SecureString credential, SecureString password, X509KeyStorageFlags keyStorage)
	{
		if (credential == null)
		{
			throw new ArgumentNullException("credential");
		}
		if (password == null)
		{
			throw new ArgumentNullException("password");
		}
		byte[] rawData = Convert.FromBase64String(ToString(credential));
		return new X509Certificate2(rawData, password, keyStorage);
	}

	internal static SecureString FromString(string certString)
	{
		if (string.IsNullOrEmpty(certString))
		{
			return null;
		}
		SecureString secureString = new SecureString();
		foreach (char c in certString)
		{
			secureString.AppendChar(c);
		}
		secureString.MakeReadOnly();
		return secureString;
	}

	internal static string ToString(SecureString secureString)
	{
		string text = null;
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
