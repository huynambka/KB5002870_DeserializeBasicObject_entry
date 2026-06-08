using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Applications.HierarchyTasksList;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class SPHierarchyTaskListFeatureReceiver : SPFeatureReceiver
{
	public override void FeatureActivated(SPFeatureReceiverProperties properties)
	{
		base.FeatureActivated(properties);
		SPWeb web = (SPWeb)properties.Feature.Parent;
		AddReceivers(web);
	}

	internal static void AddReceivers(SPWeb web)
	{
		try
		{
			SPSecurity.RunWithElevatedPrivileges(delegate
			{
				using SPSite sPSite = new SPSite(web.Site.ID, SPUserToken.SystemAccount);
				using SPWeb web2 = sPSite.OpenWeb(web.ID);
				AddSiteEvents(web2);
				AddListEvents(web2);
			});
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(2484438u, ULSCatBase.msoulscat_Unknown, ULSTraceLevel.Medium, "Failure to add HierarchyTaskListFeatureReceiver on '{0}'. {1}", web.ID, ex);
		}
	}

	internal static void AddListEvents(SPWeb web)
	{
		web.EventReceivers.Add(SPEventReceiverType.ListAdded, typeof(SPHierarchyTaskListEventReceiver).Assembly.FullName, typeof(SPHierarchyTaskListEventReceiver).FullName);
	}

	internal static void AddSiteEvents(SPWeb web)
	{
		web.Site.EventReceivers.Add(SPEventReceiverType.WebProvisioned, typeof(SPHierarchyTaskListWebEventReceiver).Assembly.FullName, typeof(SPHierarchyTaskListWebEventReceiver).FullName);
	}
}
