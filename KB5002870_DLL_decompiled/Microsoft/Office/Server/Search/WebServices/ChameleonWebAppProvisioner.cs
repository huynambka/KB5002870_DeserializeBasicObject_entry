using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using Microsoft.Office.Server.ApplicationRegistry.Runtime;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;
using Microsoft.Web.Administration;

namespace Microsoft.Office.Server.Search.WebServices;

public static class ChameleonWebAppProvisioner
{
	private static string SiteName = "Sharepoint Search Admin Settings Service";

	public static string InstallPath => SPUtility.GetCurrentGenericSetupPath("WebServices\\Chameleon");

	public static void Provision(SearchServiceApplication application)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		ServerManager val = new ServerManager();
		try
		{
			if (val.Sites == null)
			{
				return;
			}
			if (((IEnumerable<Site>)val.Sites).FirstOrDefault((Site s) => s.Name == SiteName) == null)
			{
				X509Certificate searchEndpointCertificate = GetSearchEndpointCertificate();
				if (searchEndpointCertificate != null)
				{
					Site val2 = val.Sites.Add(SiteName, string.Format(CultureInfo.InvariantCulture, "{0}:{1}:", new object[2] { "*", 443 }), InstallPath, searchEndpointCertificate.GetCertHash());
					SPIisWebServiceApplicationPool applicationPool = ((SPIisWebServiceApplication)application).ApplicationPool;
					val2.ApplicationDefaults.ApplicationPoolName = applicationPool.Name;
					val2.ApplicationDefaults.EnabledProtocols = "https";
					ULS.SendTraceTag(25186887u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "ChameleonWebApi: Endpoint provisioned.");
					val.CommitChanges();
				}
			}
			else
			{
				ULS.SendTraceTag(25186889u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "ChameleonWebApi: Endpoint already provisioned.");
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private static X509Certificate GetSearchEndpointCertificate()
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		X509Certificate x509Certificate = null;
		X509Store x509Store = new X509Store(StoreName.My, StoreLocation.LocalMachine);
		try
		{
			SPFarm local = SPFarm.Local;
			string text = ((Dictionary<string, string>)(object)local.InitializationSettings)["SearchEndpointCertThumbprint"].Trim().ToUpper();
			if (string.IsNullOrEmpty(text))
			{
				throw new RuntimeException("Was not able to find thumbprint in farm settings");
			}
			x509Store.Open(OpenFlags.ReadOnly);
			IEnumerable<X509Certificate> source = x509Store.Certificates.Find(X509FindType.FindByThumbprint, text, validOnly: false).OfType<X509Certificate>();
			x509Certificate = source.FirstOrDefault();
			if (x509Certificate == null)
			{
				throw new RuntimeException("Was not able to find certificate in the store. Thumbprint: " + text);
			}
			return x509Certificate;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(25186891u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "ChameleonWebApi: Failed to load certificate: {0}", ex);
			throw;
		}
		finally
		{
			x509Store.Close();
		}
	}

	public static void UnProvision()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		ServerManager val = new ServerManager();
		try
		{
			if (val.Sites == null)
			{
				return;
			}
			List<Site> list = ((IEnumerable<Site>)val.Sites).Where((Site s) => s.Name == SiteName).ToList();
			foreach (Site item in list)
			{
				val.Sites.Remove(item);
				val.CommitChanges();
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}
}
