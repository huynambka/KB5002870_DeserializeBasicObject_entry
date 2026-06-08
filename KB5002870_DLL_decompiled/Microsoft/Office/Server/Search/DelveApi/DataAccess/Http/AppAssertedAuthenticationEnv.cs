using System;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Search.DelveApi.DataAccess.Http;

internal class AppAssertedAuthenticationEnv
{
	private const string OfficeGraphCertThumbprintKey = "Certificate_OfficeGraph_PrimaryCertThumbprint";

	private const string CertThumbprintPpe = "2A36772D5C0456716B4A0D1997EF90316CBA2A1A";

	private const string EdogTenantDns = "spoppe.com";

	private const string CertSerialNumberPpe = "d60def237f3fe093451c711d99aa4648";

	private const string CertThumbprintProd = "5F89FCEBBDEF4F139E5A622F340B2D1CEDE16711";

	private static readonly object CertLocker = new object();

	private static X509Certificate2 certificate;

	internal X509Certificate2 Certificate
	{
		get
		{
			lock (CertLocker)
			{
				return certificate ?? (certificate = GetCertificateFromStore());
			}
		}
	}

	internal bool IsPpeEnvironment { get; private set; }

	internal AppAssertedAuthenticationEnv(Uri apiRootUrl)
	{
		IsPpeEnvironment = IsRunningOnSpoPpe(apiRootUrl);
	}

	private string GetCertificateThumbprint()
	{
		SPFarm local = SPFarm.Local;
		string text = (((SPPersistedObject)(object)local != (SPPersistedObject)null) ? local.InitializationSettings.GetValue<string>("Certificate_OfficeGraph_PrimaryCertThumbprint") : null);
		if (string.IsNullOrEmpty(text))
		{
			text = (IsPpeEnvironment ? "2A36772D5C0456716B4A0D1997EF90316CBA2A1A" : "5F89FCEBBDEF4F139E5A622F340B2D1CEDE16711");
			ULS.SendTraceTag(20247964u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Medium, "Certificate thumbprint fallback");
		}
		return text;
	}

	private X509Certificate2 GetCertificateFromStore()
	{
		X509Store x509Store = new X509Store(StoreName.My, StoreLocation.LocalMachine);
		try
		{
			x509Store.Open(OpenFlags.ReadOnly);
			X509Certificate2Collection x509Certificate2Collection = x509Store.Certificates.Find(X509FindType.FindByThumbprint, GetCertificateThumbprint(), validOnly: false);
			if (x509Certificate2Collection.Count == 0 && IsPpeEnvironment)
			{
				x509Certificate2Collection = x509Store.Certificates.Find(X509FindType.FindBySerialNumber, "d60def237f3fe093451c711d99aa4648", validOnly: false);
			}
			X509Certificate2 x509Certificate = x509Certificate2Collection.OfType<X509Certificate2>().FirstOrDefault();
			if (x509Certificate != null)
			{
				ULS.SendTraceTag(17356290u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Medium, "Certificate PPE={0} Private={1}", IsPpeEnvironment ? "yes" : "no", x509Certificate.HasPrivateKey);
			}
			return x509Certificate;
		}
		finally
		{
			x509Store.Close();
		}
	}

	private bool IsRunningOnSpoPpe(Uri apiRootUrl)
	{
		return apiRootUrl.Authority.Contains("spoppe.com");
	}
}
