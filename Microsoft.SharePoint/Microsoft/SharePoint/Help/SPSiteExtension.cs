using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Help
{
	// Token: 0x02001AF1 RID: 6897
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public static class SPSiteExtension
	{
		// Token: 0x060112B9 RID: 70329 RVA: 0x006A930C File Offset: 0x006A750C
		public static void ActivateHelpCollection(this SPSite site, string helpCollectionProduct)
		{
			if (string.IsNullOrEmpty(helpCollectionProduct))
			{
				throw new ArgumentNullException("helpCollectionProduct");
			}
			List<string> list = new List<string>();
			List<string> list2 = new List<string>();
			string[] array = HelpContextManager.GetSiteEnabledHelpCollections(site);
			if (array != null)
			{
				list.AddRange(array);
			}
			array = HelpContextManager.GetSiteDisabledHelpCollections(site);
			if (array != null)
			{
				list2.AddRange(array);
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
			ULS.SendTraceTag(1664300085U, ULSCat.msoulscat_WSS_ServerHelp, ULSTraceLevel.Medium, SPResource.GetString("HelpCollectionActivatedOnSite", new object[] { helpCollectionProduct, site.Url }));
		}

		// Token: 0x060112BA RID: 70330 RVA: 0x006A93D0 File Offset: 0x006A75D0
		public static void DeactivateHelpCollection(this SPSite site, string helpCollectionProduct)
		{
			if (string.IsNullOrEmpty(helpCollectionProduct))
			{
				throw new ArgumentNullException("helpCollectionProduct");
			}
			List<string> list = new List<string>();
			List<string> list2 = new List<string>();
			string[] array = HelpContextManager.GetSiteEnabledHelpCollections(site);
			if (array != null)
			{
				list.AddRange(array);
			}
			array = HelpContextManager.GetSiteDisabledHelpCollections(site);
			if (array != null)
			{
				list2.AddRange(array);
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
			ULS.SendTraceTag(1664300086U, ULSCat.msoulscat_WSS_ServerHelp, ULSTraceLevel.Medium, SPResource.GetString("HelpCollectionDeactivatedOnSite", new object[] { helpCollectionProduct, site.Url }));
		}
	}
}
