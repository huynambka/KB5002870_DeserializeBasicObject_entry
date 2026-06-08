using System;
using System.Reflection;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Upgrade;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000AB3 RID: 2739
	[Guid("5DE946DD-13C2-45E6-9283-AED26027B42E")]
	[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
	internal class SPUpgradeWorkItemJobDefinition : SPWorkItemJobDefinition
	{
		// Token: 0x06007443 RID: 29763 RVA: 0x00357FF0 File Offset: 0x003561F0
		public SPUpgradeWorkItemJobDefinition()
		{
		}

		// Token: 0x06007444 RID: 29764 RVA: 0x00357FF8 File Offset: 0x003561F8
		public SPUpgradeWorkItemJobDefinition(SPWebApplication webApplication)
			: base("job-upgrade-workitems", webApplication)
		{
		}

		// Token: 0x170021A6 RID: 8614
		// (get) Token: 0x06007445 RID: 29765 RVA: 0x00358006 File Offset: 0x00356206
		public override string DisplayName
		{
			get
			{
				return SPResource.GetString("TimerJobTitleUpgradeWorkItems", new object[0]);
			}
		}

		// Token: 0x06007446 RID: 29766 RVA: 0x00358018 File Offset: 0x00356218
		public override Guid WorkItemType()
		{
			return SPUpgradeWorkItemJobDefinition.UpgradeWorkItemType;
		}

		// Token: 0x06007447 RID: 29767 RVA: 0x00358020 File Offset: 0x00356220
		protected override bool ProcessWorkItem(SPContentDatabase contentDatabase, SPWorkItemCollection workItems, SPWorkItem workItem, SPJobState jobState)
		{
			using (SPSite spsite = new SPSite(workItem.SiteId))
			{
				using (SPWeb spweb = spsite.OpenWeb(workItem.WebId))
				{
					try
					{
						string text;
						string text2;
						SPManager.ParseUpgradeWorkItem(workItem.TextPayload, out text, out text2);
						Type type = Type.GetType(text, true, false);
						using (new SPMonitoredScope("Upgrade Work Item: " + type.FullName))
						{
							ULS.SendTraceTag(1680958822U, ULSCat.msoulscat_WSS_Upgrade, ULSTraceLevel.High, "Processing upgrade work item ({0}): {1}", new object[] { type.FullName, text2 });
							IUpgradeWorkItem upgradeWorkItem = (IUpgradeWorkItem)Activator.CreateInstance(type);
							upgradeWorkItem.PerformUpgrade(spweb, text2);
							ULS.SendTraceTag(1680958823U, ULSCat.msoulscat_WSS_Upgrade, ULSTraceLevel.Medium, "Processed upgrade work item ({0}): {1}", new object[] { type.FullName, text2 });
						}
					}
					catch (Exception ex)
					{
						ULSEvent.eventWSSUpgradeWorkItemFailed_ss.Send(workItem.TextPayload, ex.Message);
					}
					finally
					{
						SPWorkItemCollection spworkItemCollection = workItems.SubCollection(spsite, spweb, 0U, (uint)workItems.Count);
						spworkItemCollection.DeleteWorkItem(workItem.Id);
					}
				}
			}
			return true;
		}

		// Token: 0x170021A7 RID: 8615
		// (get) Token: 0x06007448 RID: 29768 RVA: 0x003581D0 File Offset: 0x003563D0
		public override string Description
		{
			get
			{
				return SPResource.GetString("TimerJobTitleUpgradeWorkItemsDescription", new object[0]);
			}
		}

		// Token: 0x170021A8 RID: 8616
		// (get) Token: 0x06007449 RID: 29769 RVA: 0x003581E2 File Offset: 0x003563E2
		public override bool EnableBackup
		{
			get
			{
				return true;
			}
		}

		// Token: 0x04004337 RID: 17207
		internal const string DefaultName = "job-upgrade-workitems";

		// Token: 0x04004338 RID: 17208
		internal static readonly Guid UpgradeWorkItemType = new Guid("FE4FBE13-37E8-485A-88FA-FD329F65DB7B");
	}
}
