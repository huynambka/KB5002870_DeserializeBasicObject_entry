using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Help;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public static class SPSiteExtension
{
	public static void ActivateHelpCollection(this SPSite site, string helpCollectionProduct)
	{
		if (string.IsNullOrEmpty(helpCollectionProduct))
		{
			throw new ArgumentNullException("helpCollectionProduct");
		}
		List<string> list = new List<string>();
		List<string> list2 = new List<string>();
		string[] siteEnabledHelpCollections = HelpContextManager.GetSiteEnabledHelpCollections(site);
		if (siteEnabledHelpCollections != null)
		{
			list.AddRange(siteEnabledHelpCollections);
		}
		siteEnabledHelpCollections = HelpContextManager.GetSiteDisabledHelpCollections(site);
		if (siteEnabledHelpCollections != null)
		{
			list2.AddRange(siteEnabledHelpCollections);
		}
		if (!list.Contains(helpCollectionProduct, StringComparer.OrdinalIgnoreCase))
		{
			list.Add(helpCollectionProduct);
		}
		if (list2.Contains(helpCollectionProduct, StringComparer.OrdinalIgnoreCase))
		{
			list2.Remove(helpCollectionProduct);
		}
		HelpContextManager.SetSiteEnabledHelpCollections(site, list.ToArray());
		HelpContextManager.SetSiteDisabledHelpCollections(site, list2.ToArray());
		ULS.SendTraceTag(1664300085u, ULSCat.msoulscat_WSS_ServerHelp, ULSTraceLevel.Medium, SPResource.GetString("HelpCollectionActivatedOnSite", helpCollectionProduct, site.Url));
	}

	public static void DeactivateHelpCollection(this SPSite site, string helpCollectionProduct)
	{
		if (string.IsNullOrEmpty(helpCollectionProduct))
		{
			throw new ArgumentNullException("helpCollectionProduct");
		}
		List<string> list = new List<string>();
		List<string> list2 = new List<string>();
		string[] siteEnabledHelpCollections = HelpContextManager.GetSiteEnabledHelpCollections(site);
		if (siteEnabledHelpCollections != null)
		{
			list.AddRange(siteEnabledHelpCollections);
		}
		siteEnabledHelpCollections = HelpContextManager.GetSiteDisabledHelpCollections(site);
		if (siteEnabledHelpCollections != null)
		{
			list2.AddRange(siteEnabledHelpCollections);
		}
		if (list.Contains(helpCollectionProduct, StringComparer.OrdinalIgnoreCase))
		{
			list.Remove(helpCollectionProduct);
		}
		if (!list2.Contains(helpCollectionProduct, StringComparer.OrdinalIgnoreCase))
		{
			list2.Add(helpCollectionProduct);
		}
		HelpContextManager.SetSiteEnabledHelpCollections(site, list.ToArray());
		HelpContextManager.SetSiteDisabledHelpCollections(site, list2.ToArray());
		ULS.SendTraceTag(1664300086u, ULSCat.msoulscat_WSS_ServerHelp, ULSTraceLevel.Medium, SPResource.GetString("HelpCollectionDeactivatedOnSite", helpCollectionProduct, site.Url));
	}
}
