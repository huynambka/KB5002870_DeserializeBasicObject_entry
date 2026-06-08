using System.Security.Cryptography.X509Certificates;

namespace Microsoft.AnalysisServices.AdomdClient;

internal static class CertUtils
{
	public static X509Certificate2 LoadCertificateByThumbprint(string thumbprint, bool requirePrivateKey)
	{
		StoreName[] array = new StoreName[2]
		{
			StoreName.My,
			StoreName.Root
		};
		StoreLocation[] array2 = new StoreLocation[2]
		{
			StoreLocation.CurrentUser,
			StoreLocation.LocalMachine
		};
		StoreName[] array3 = array;
		foreach (StoreName storeName in array3)
		{
			StoreLocation[] array4 = array2;
			foreach (StoreLocation storeLocation in array4)
			{
				X509Certificate2 x509Certificate = TryLoadCertificate(thumbprint, requirePrivateKey, storeName, storeLocation);
				if (x509Certificate != null)
				{
					return x509Certificate;
				}
			}
		}
		return null;
	}

	private static X509Certificate2 TryLoadCertificate(string thumbprint, bool requirePrivateKey, StoreName storeName, StoreLocation storeLocation)
	{
		X509Store x509Store = null;
		try
		{
			x509Store = new X509Store(storeName, storeLocation);
			x509Store.Open(OpenFlags.MaxAllowed);
			X509Certificate2Collection x509Certificate2Collection = x509Store.Certificates.Find(X509FindType.FindByThumbprint, thumbprint, validOnly: false);
			if (x509Certificate2Collection.Count == 0)
			{
				return null;
			}
			X509Certificate2 x509Certificate = x509Certificate2Collection[0];
			if (requirePrivateKey && !x509Certificate.HasPrivateKey)
			{
				return null;
			}
			return x509Certificate;
		}
		finally
		{
			x509Store?.Close();
		}
	}
}
