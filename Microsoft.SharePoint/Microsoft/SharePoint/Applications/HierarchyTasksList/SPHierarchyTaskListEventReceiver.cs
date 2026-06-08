using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Applications.HierarchyTasksList
{
	// Token: 0x02001AF8 RID: 6904
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal sealed class SPHierarchyTaskListEventReceiver : SPListEventReceiver
	{
		// Token: 0x060112EA RID: 70378 RVA: 0x006AA73D File Offset: 0x006A893D
		public override void ListAdded(SPListEventProperties properties)
		{
			base.ListAdded(properties);
			if (properties.List.BaseTemplate == SPListTemplateType.TasksWithTimelineAndHierarchy)
			{
				SPHierarchyTaskListEventReceiver.CleanupNewHierarchyList(properties.List);
			}
		}

		// Token: 0x060112EB RID: 70379 RVA: 0x006AA764 File Offset: 0x006A8964
		internal static void CleanupNewHierarchyList(SPList list)
		{
			SPField fieldByInternalName = list.Fields.GetFieldByInternalName("SyncedProjectGUID", false);
			if (fieldByInternalName != null)
			{
				ULS.SendTraceTag(1384527U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Removing SyncedProjectGUID field from list {0}", new object[] { list.ID });
				list.Fields.Delete("SyncedProjectGUID");
			}
		}
	}
}
