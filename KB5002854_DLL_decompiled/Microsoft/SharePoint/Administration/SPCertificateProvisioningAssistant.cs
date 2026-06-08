using System;
using System.Security;
using System.Security.AccessControl;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

internal static class SPCertificateProvisioningAssistant
{
	private static readonly SPAdministrationMutex ProvisioningLock = new SPAdministrationMutex("Global\\Microsoft.SharePoint.SPCertificateProvisioningLock");

	public static void ProvisionCertificate(string storeName, StoreLocation storeLocation, SecureString exportedCertificate, CryptoKeySecurity security)
	{
		if (string.IsNullOrEmpty(storeName))
		{
			throw new ArgumentNullException("storeName");
		}
		if (exportedCertificate == null)
		{
			throw new ArgumentNullException("exportedCertificate");
		}
		ULS.SendTraceTag(1714844722u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Provisioning certificate to store '{0}' at {1}.", storeName, storeLocation.ToString());
		X509KeyStorageFlags x509KeyStorageFlags = X509KeyStorageFlags.Exportable | X509KeyStorageFlags.PersistKeySet;
		if (StoreLocation.LocalMachine == storeLocation)
		{
			x509KeyStorageFlags |= X509KeyStorageFlags.MachineKeySet;
		}
		if (StoreLocation.CurrentUser == storeLocation)
		{
			x509KeyStorageFlags |= X509KeyStorageFlags.UserKeySet;
		}
		byte[] rawData = Convert.FromBase64String(SPSecureString.ToString(exportedCertificate));
		ULS.SendTraceTag(1714844723u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Importing certificate with key storage flags {0}.", x509KeyStorageFlags.ToString());
		X509Certificate2 x509Certificate = new X509Certificate2(rawData, (SecureString)null, x509KeyStorageFlags);
		try
		{
			ULS.SendTraceTag(1714844724u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Imported certificate '{0}' with thumbprint {1}.", x509Certificate.Subject, x509Certificate.Thumbprint);
			using (ProvisioningLock.Acquire())
			{
				ULS.SendTraceTag(1714844725u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Opening certificate store '{0}' at location {1}.", storeName, storeLocation.ToString());
				X509Store x509Store = new X509Store(storeName, storeLocation);
				try
				{
					x509Store.Open(OpenFlags.ReadWrite);
					if (!x509Store.Certificates.Contains(x509Certificate))
					{
						if (security != null && x509Certificate.HasPrivateKey)
						{
							ULS.SendTraceTag(1714844726u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Setting certificate private key security.");
							CertificateManager.SetKeyContainerSecurity(x509Certificate, security);
						}
						ULS.SendTraceTag(1714844727u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Adding certificate '{0}' ({1}) to store '{2}' at location {3}.", x509Certificate.Subject, x509Certificate.Thumbprint, storeName, storeLocation.ToString());
						x509Store.Add(x509Certificate);
					}
					else
					{
						ULS.SendTraceTag(1714844728u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Certificate '{0}' ({1}) already exists in store '{2}' at location {3}.", x509Certificate.Subject, x509Certificate.Thumbprint, storeName, storeLocation.ToString());
					}
				}
				finally
				{
					x509Store.Close();
				}
			}
		}
		finally
		{
			CertificateManager.ReleaseCertificate(x509Certificate);
		}
		ULS.SendTraceTag(1714844729u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Provisioned certificate to store '{0}' at {1}.", storeName, storeLocation.ToString());
	}

	public static void UnprovisionCertificates(string storeName, StoreLocation storeLocation, X509FindType findType, string findValue)
	{
		if (string.IsNullOrEmpty(storeName))
		{
			throw new ArgumentNullException("storeName");
		}
		if (findValue == null)
		{
			throw new ArgumentNullException("findValue");
		}
		ULS.SendTraceTag(1731343218u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Unprovisioning certificates from store '{0}' at {1}.", storeName, storeLocation.ToString());
		using (ProvisioningLock.Acquire())
		{
			X509Store x509Store = new X509Store(storeName, storeLocation);
			try
			{
				ULS.SendTraceTag(1731343219u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Opening certificate store '{0}' at location {1}.", storeName, storeLocation.ToString());
				x509Store.Open(OpenFlags.ReadWrite);
				X509Certificate2Collection x509Certificate2Collection = x509Store.Certificates.Find(findType, findValue, validOnly: false);
				if (x509Certificate2Collection != null && 0 < x509Certificate2Collection.Count)
				{
					X509Certificate2Enumerator enumerator = x509Certificate2Collection.GetEnumerator();
					while (enumerator.MoveNext())
					{
						X509Certificate2 current = enumerator.Current;
						try
						{
							x509Store.Remove(current);
							ULS.SendTraceTag(1731343220u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Removed certificate with thumbprint '{0}' from store '{1}' at location {2}.", current.Thumbprint, storeName, storeLocation.ToString());
							if (current.PrivateKey is ICspAsymmetricAlgorithm cspAsymmetricAlgorithm)
							{
								CertificateManager.DeleteKeyContainer(cspAsymmetricAlgorithm.CspKeyContainerInfo);
								ULS.SendTraceTag(1731343221u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Removed key container for certificate with thumbprint '{0}' from store '{1}' at location {2}.", current.Thumbprint, storeName, storeLocation.ToString());
							}
							else
							{
								ULS.SendTraceTag(1731343222u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "The key container for certificate with thumbprint '{0}' was not removed.", current.Thumbprint);
							}
						}
						finally
						{
							current.Reset();
						}
					}
				}
			}
			finally
			{
				x509Store.Close();
			}
			ULS.SendTraceTag(1731343223u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Unprovisioned certificate from store '{0}' at {1}.", storeName, storeLocation.ToString());
		}
	}
}
