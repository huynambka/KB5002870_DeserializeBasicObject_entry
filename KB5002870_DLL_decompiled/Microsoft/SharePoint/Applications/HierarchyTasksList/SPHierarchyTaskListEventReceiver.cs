using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Applications.HierarchyTasksList;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class SPHierarchyTaskListEventReceiver : SPListEventReceiver
{
	public override void ListAdded(SPListEventProperties properties)
	{
		base.ListAdded(properties);
		if (properties.List.BaseTemplate == SPListTemplateType.TasksWithTimelineAndHierarchy)
		{
			CleanupNewHierarchyList(properties.List);
		}
	}

	internal static void CleanupNewHierarchyList(SPList list)
	{
		SPField fieldByInternalName = list.Fields.GetFieldByInternalName("SyncedProjectGUID", bThrowException: false);
		if (fieldByInternalName != null)
		{
			ULS.SendTraceTag(1384527u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Removing SyncedProjectGUID field from list {0}", list.ID);
			list.Fields.Delete("SyncedProjectGUID");
		}
	}
}
