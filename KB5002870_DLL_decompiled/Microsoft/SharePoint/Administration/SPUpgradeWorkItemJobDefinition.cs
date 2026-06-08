using System;
using System.Reflection;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Upgrade;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

[Guid("5DE946DD-13C2-45E6-9283-AED26027B42E")]
[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
internal class SPUpgradeWorkItemJobDefinition : SPWorkItemJobDefinition
{
	internal const string DefaultName = "job-upgrade-workitems";

	internal static readonly Guid UpgradeWorkItemType = new Guid("FE4FBE13-37E8-485A-88FA-FD329F65DB7B");

	public override string DisplayName => SPResource.GetString("TimerJobTitleUpgradeWorkItems");

	public override string Description => SPResource.GetString("TimerJobTitleUpgradeWorkItemsDescription");

	public override bool EnableBackup => true;

	public SPUpgradeWorkItemJobDefinition()
	{
	}

	public SPUpgradeWorkItemJobDefinition(SPWebApplication webApplication)
		: base("job-upgrade-workitems", webApplication)
	{
	}

	public override Guid WorkItemType()
	{
		return UpgradeWorkItemType;
	}

	protected override bool ProcessWorkItem(SPContentDatabase contentDatabase, SPWorkItemCollection workItems, SPWorkItem workItem, SPJobState jobState)
	{
		using (SPSite sPSite = new SPSite(workItem.SiteId))
		{
			using SPWeb web = sPSite.OpenWeb(workItem.WebId);
			try
			{
				SPManager.ParseUpgradeWorkItem(workItem.TextPayload, out var fullyQualifiedClassName, out var data);
				Type type = Type.GetType(fullyQualifiedClassName, throwOnError: true, ignoreCase: false);
				using (new SPMonitoredScope("Upgrade Work Item: " + type.FullName))
				{
					ULS.SendTraceTag(1680958822u, ULSCat.msoulscat_WSS_Upgrade, ULSTraceLevel.High, "Processing upgrade work item ({0}): {1}", type.FullName, data);
					IUpgradeWorkItem upgradeWorkItem = (IUpgradeWorkItem)Activator.CreateInstance(type);
					upgradeWorkItem.PerformUpgrade(web, data);
					ULS.SendTraceTag(1680958823u, ULSCat.msoulscat_WSS_Upgrade, ULSTraceLevel.Medium, "Processed upgrade work item ({0}): {1}", type.FullName, data);
				}
			}
			catch (Exception ex)
			{
				ULSEvent.eventWSSUpgradeWorkItemFailed_ss.Send(workItem.TextPayload, ex.Message);
			}
			finally
			{
				SPWorkItemCollection sPWorkItemCollection = workItems.SubCollection(sPSite, web, 0u, (uint)workItems.Count);
				sPWorkItemCollection.DeleteWorkItem(workItem.Id);
			}
		}
		return true;
	}
}
