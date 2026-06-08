using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Applications.HierarchyTasksList
{
	// Token: 0x02001AF6 RID: 6902
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal sealed class SPHierarchyTaskListFeatureReceiver : SPFeatureReceiver
	{
		// Token: 0x060112DC RID: 70364 RVA: 0x006AA268 File Offset: 0x006A8468
		public override void FeatureActivated(SPFeatureReceiverProperties properties)
		{
			base.FeatureActivated(properties);
			SPWeb spweb = (SPWeb)properties.Feature.Parent;
			SPHierarchyTaskListFeatureReceiver.AddReceivers(spweb);
		}

		// Token: 0x060112DD RID: 70365 RVA: 0x006AA318 File Offset: 0x006A8518
		internal static void AddReceivers(SPWeb web)
		{
			try
			{
				SPSecurity.RunWithElevatedPrivileges(delegate
				{
					using (SPSite spsite = new SPSite(web.Site.ID, SPUserToken.SystemAccount))
					{
						using (SPWeb spweb = spsite.OpenWeb(web.ID))
						{
							SPHierarchyTaskListFeatureReceiver.AddSiteEvents(spweb);
							SPHierarchyTaskListFeatureReceiver.AddListEvents(spweb);
						}
					}
				});
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(2484438U, ULSCatBase.msoulscat_Unknown, ULSTraceLevel.Medium, "Failure to add HierarchyTaskListFeatureReceiver on '{0}'. {1}", new object[] { web.ID, ex });
			}
		}

		// Token: 0x060112DE RID: 70366 RVA: 0x006AA394 File Offset: 0x006A8594
		internal static void AddListEvents(SPWeb web)
		{
			web.EventReceivers.Add(SPEventReceiverType.ListAdded, typeof(SPHierarchyTaskListEventReceiver).Assembly.FullName, typeof(SPHierarchyTaskListEventReceiver).FullName);
		}

		// Token: 0x060112DF RID: 70367 RVA: 0x006AA3C9 File Offset: 0x006A85C9
		internal static void AddSiteEvents(SPWeb web)
		{
			web.Site.EventReceivers.Add(SPEventReceiverType.WebProvisioned, typeof(SPHierarchyTaskListWebEventReceiver).Assembly.FullName, typeof(SPHierarchyTaskListWebEventReceiver).FullName);
		}
	}
}
