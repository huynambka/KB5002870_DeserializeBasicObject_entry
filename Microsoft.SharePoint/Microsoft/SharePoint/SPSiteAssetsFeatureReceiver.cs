using System;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint
{
	// Token: 0x020011F2 RID: 4594
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPSiteAssetsFeatureReceiver : SPFeatureReceiver
	{
		// Token: 0x0600B722 RID: 46882 RVA: 0x004981DC File Offset: 0x004963DC
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override void FeatureActivated(SPFeatureReceiverProperties properties)
		{
			SPWeb spweb = properties.Feature.Parent as SPWeb;
			if (spweb == null)
			{
				throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "NoWebException", new object[0]));
			}
			spweb.Lists.EnsureSiteAssetsLibrary();
		}
	}
}
