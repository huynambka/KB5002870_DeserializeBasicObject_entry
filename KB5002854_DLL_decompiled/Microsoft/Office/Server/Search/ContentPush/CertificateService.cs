using System;
using System.Collections.Generic;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Encryption;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Client;

namespace Microsoft.Office.Server.Search.ContentPush;

[ClientCallableType(Name = "CertificateService", ServerTypeId = "{B9E0DB1D-0B4C-4010-9EA5-43E1BC7041D0}", ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
public sealed class CertificateService
{
	private readonly SPSiteSubscription siteSubscription;

	private readonly CertificateCache cache;

	[ClientCallable]
	public CertificateService()
		: this(SPContext.Current.Site)
	{
		ULS.SendTraceTag(7692567u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Admin, (ULSTraceLevel)50, "CertificateService default constructor!");
	}

	public CertificateService(SPSite SPSite)
	{
		if (SPSite == null)
		{
			throw new ArgumentNullException("SPSite", "Cannot initialize CertificateService object from null SPSite");
		}
		siteSubscription = SPSite.SiteSubscription;
		ULS.SendTraceTag(7692568u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Admin, (ULSTraceLevel)50, "CertificateService constructor with site!");
		ISearchServiceApplication proxy = SearchServiceApplicationProxy.GetProxy(SPServiceContext.Current);
		cache = new CertificateCache(proxy);
	}

	[ClientCallable]
	public IEnumerable<byte[]> ValidContentEncryptionCertificates()
	{
		Guid tenant = Guid.Empty;
		if (siteSubscription != null)
		{
			tenant = siteSubscription.Id.Id;
		}
		return cache.Lookup(tenant);
	}

	[ClientCallable]
	public IDictionary<string, object> CertificateSettings()
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add("CertificatePollIntervalInSeconds", (long)PushTenantManager.CertificatePollInterval.TotalSeconds);
		return dictionary;
	}
}
