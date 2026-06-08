using System;
using System.Collections.Generic;
using System.Security;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using Microsoft.Office.Server.Search.Administration.ContentPush.Wrappers;

namespace Microsoft.Office.Server.Search.Administration.ContentPush;

internal class KeyStore
{
	private readonly IKeyStoreWrapper keystore;

	private readonly ICertificateFactory certificateFactory;

	internal KeyStore(IKeyStoreWrapper keystore, ICertificateFactory certificateFactory)
	{
		if (keystore == null)
		{
			throw new ArgumentNullException("keystore");
		}
		if (certificateFactory == null)
		{
			throw new ArgumentNullException("certificateFactory");
		}
		this.keystore = keystore;
		this.certificateFactory = certificateFactory;
	}

	internal bool HasThumbprint(string thumbprint)
	{
		return GetCertificate(thumbprint) != null;
	}

	internal IEnumerable<ICertificateWrapper> GetCertificates()
	{
		List<ICertificateWrapper> list = new List<ICertificateWrapper>();
		keystore.Open(OpenFlags.ReadOnly);
		try
		{
			foreach (ICertificateWrapper certificate in keystore.Certificates)
			{
				if (CertificateNaming.IsOurCertificate(certificate))
				{
					list.Add(certificate);
				}
			}
			return list;
		}
		finally
		{
			keystore.Close();
		}
	}

	private ICertificateWrapper GetCertificate(string thumbprint)
	{
		keystore.Open(OpenFlags.ReadOnly);
		try
		{
			foreach (ICertificateWrapper certificate in keystore.Certificates)
			{
				if (certificate.Thumbprint != null && certificate.Thumbprint.Equals(thumbprint))
				{
					return certificate;
				}
			}
		}
		finally
		{
			keystore.Close();
		}
		return null;
	}

	internal void Delete(ICertificateWrapper cert)
	{
		keystore.Open(OpenFlags.ReadWrite);
		try
		{
			keystore.Remove(cert);
		}
		finally
		{
			keystore.Close();
		}
	}

	internal void Store(ICertificateWrapper cert)
	{
		keystore.Open(OpenFlags.ReadWrite);
		try
		{
			keystore.Remove(cert);
			keystore.Add(cert);
		}
		finally
		{
			keystore.Close();
		}
	}

	internal void Import(byte[] certificate, SecureString certificatePassword)
	{
		ICertificateWrapper certificateWrapper = certificateFactory.Import(certificate, certificatePassword);
		if (certificateWrapper == null)
		{
			throw new CryptographicException("Failed to import certificate");
		}
		keystore.Open(OpenFlags.ReadWrite);
		try
		{
			keystore.Add(certificateWrapper);
		}
		finally
		{
			keystore.Close();
		}
	}

	internal byte[] Export(string thumbprint, SecureString certificatePassword)
	{
		return GetCertificate(thumbprint)?.Export(X509ContentType.Pfx, certificatePassword);
	}
}
