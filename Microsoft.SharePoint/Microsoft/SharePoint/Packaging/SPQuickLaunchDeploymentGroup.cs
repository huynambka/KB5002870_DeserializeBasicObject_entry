using System;
using System.Collections.Generic;
using System.IO;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Lifecycle;
using Microsoft.SharePoint.Navigation;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Packaging
{
	// Token: 0x02001DA1 RID: 7585
	internal sealed class SPQuickLaunchDeploymentGroup : SPAppDeploymentGroup
	{
		// Token: 0x06012BCF RID: 76751 RVA: 0x0072C999 File Offset: 0x0072AB99
		public SPQuickLaunchDeploymentGroup()
		{
			this.taskState = new SPQuickLaunchDeploymentGroupTaskData();
		}

		// Token: 0x06012BD0 RID: 76752 RVA: 0x0072C9AC File Offset: 0x0072ABAC
		public SPQuickLaunchDeploymentGroup(IEnumerable<SPAppPart> appParts)
			: base(appParts, new SPQuickLaunchDeploymentGroupTaskData())
		{
		}

		// Token: 0x17005AC5 RID: 23237
		// (get) Token: 0x06012BD1 RID: 76753 RVA: 0x0072C9BA File Offset: 0x0072ABBA
		// (set) Token: 0x06012BD2 RID: 76754 RVA: 0x0072C9C4 File Offset: 0x0072ABC4
		protected override ITaskData TaskState
		{
			get
			{
				return this.taskState;
			}
			set
			{
				SPQuickLaunchDeploymentGroupTaskData spquickLaunchDeploymentGroupTaskData = value as SPQuickLaunchDeploymentGroupTaskData;
				this.taskState = spquickLaunchDeploymentGroupTaskData;
			}
		}

		// Token: 0x06012BD3 RID: 76755 RVA: 0x0072C9DF File Offset: 0x0072ABDF
		public override int GetEstimatedDurationMinutes()
		{
			return 1;
		}

		// Token: 0x06012BD4 RID: 76756 RVA: 0x0072C9E4 File Offset: 0x0072ABE4
		public override TaskSuccess Deploy()
		{
			TaskSuccess taskSuccess;
			using (SPSite spsite = new SPSite(base.SiteId))
			{
				using (SPWeb spweb = spsite.OpenWeb(base.WebId))
				{
					ULS.SendTraceTag(2365408U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPQuickLaunchDeploymentGroup: Deploy: Deploying quick launch deployment group under web {0}", new object[] { spweb.Url });
					string text = null;
					using (new ThreadCultureScope(spweb))
					{
						SPAppInstance appInstance = SPAppCatalog.GetAppInstance(spweb, base.AppInstanceId);
						text = appInstance.Title;
					}
					string navigationNodeUrl = this.GetNavigationNodeUrl(spweb);
					SPNavigationNode spnavigationNode = new SPNavigationNode(text, navigationNodeUrl);
					spweb.Navigation.AddToQuickLaunch(spnavigationNode, SPQuickLaunchHeading.Recent);
					taskSuccess = new BooleanTaskSuccess(true);
				}
			}
			return taskSuccess;
		}

		// Token: 0x06012BD5 RID: 76757 RVA: 0x0072CAD0 File Offset: 0x0072ACD0
		public override TaskSuccess Rollback()
		{
			ULS.SendTraceTag(2365409U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPQuickLaunchDeploymentGroup: Rollback: Deleting navigation node.");
			return this.DeleteNavigationNode();
		}

		// Token: 0x06012BD6 RID: 76758 RVA: 0x0072CAEE File Offset: 0x0072ACEE
		public override TaskSuccess SetReadOnly()
		{
			ULS.SendTraceTag(2365410U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPQuickLaunchDeploymentGroup: SetReadOnly: Doing nothing for SetReadOnly");
			return new BooleanTaskSuccess(true);
		}

		// Token: 0x06012BD7 RID: 76759 RVA: 0x0072CB0C File Offset: 0x0072AD0C
		public override TaskSuccess UnSetReadOnly()
		{
			ULS.SendTraceTag(2365411U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPQuickLaunchDeploymentGroup: UnSetReadOnly: Doing nothing for UnSetReadOnly");
			return new BooleanTaskSuccess(true);
		}

		// Token: 0x06012BD8 RID: 76760 RVA: 0x0072CB2A File Offset: 0x0072AD2A
		public override TaskSuccess Restore()
		{
			ULS.SendTraceTag(2365440U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "SPQuickLaunchDeploymentGroup: Restore: Doing nothing for Restore");
			return new BooleanTaskSuccess(true);
		}

		// Token: 0x06012BD9 RID: 76761 RVA: 0x0072CB48 File Offset: 0x0072AD48
		public override TaskSuccess RollbackRestore()
		{
			ULS.SendTraceTag(2365441U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPQuickLaunchDeploymentGroup: RollbackRestore: Deleting navigation node.");
			using (SPSite spsite = SPSite.TryGetSiteById(base.SiteId))
			{
				if (spsite != null)
				{
					base.SetRollbackRestoreSkippedFlag(false);
					return this.DeleteNavigationNode(spsite);
				}
				if (base.IsSiteRecycled)
				{
					base.SetRollbackRestoreSkippedFlag(true);
					ULS.SendTraceTag(2762250U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "Skip RollbackRestore since the parent site is in recycle bin. InstanceId: {0}, SiteId : {1}", new object[] { base.AppInstanceId, base.SiteId });
				}
				else
				{
					base.SetRollbackRestoreSkippedFlag(false);
					ULS.SendTraceTag(2762251U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "Skip RollbackRestore since the parent site is deleted. InstanceId: {0}, SiteId : {1}", new object[] { base.AppInstanceId, base.SiteId });
				}
			}
			return new BooleanTaskSuccess(true);
		}

		// Token: 0x06012BDA RID: 76762 RVA: 0x0072CC40 File Offset: 0x0072AE40
		private TaskSuccess DeleteNavigationNode()
		{
			SPSite spsite = SPSite.TryGetSiteById(base.SiteId);
			if (spsite == null)
			{
				return new BooleanTaskSuccess(true);
			}
			return this.DeleteNavigationNode(spsite);
		}

		// Token: 0x06012BDB RID: 76763 RVA: 0x0072CC6C File Offset: 0x0072AE6C
		private TaskSuccess DeleteNavigationNode(SPSite site)
		{
			SPWeb spweb = null;
			try
			{
				spweb = site.OpenWeb(base.WebId);
			}
			catch (FileNotFoundException)
			{
				ULS.SendTraceTag(2365442U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPQuickLaunchDeploymentGroup: DeleteNavigationNode: Web '{0}' is not found", new object[] { base.WebId });
			}
			if (spweb == null)
			{
				return new BooleanTaskSuccess(true);
			}
			ULS.SendTraceTag(2365443U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPQuickLaunchDeploymentGroup: DeleteNavigationNode");
			string navigationNodeUrl = this.GetNavigationNodeUrl(spweb);
			int num = 0;
			SPNavigationNode spnavigationNode = spweb.Navigation.GetNodeByUrl(navigationNodeUrl);
			while (spnavigationNode != null && num < 100)
			{
				spnavigationNode.Delete();
				spnavigationNode = spweb.Navigation.GetNodeByUrl(navigationNodeUrl);
				num++;
			}
			return new BooleanTaskSuccess(true);
		}

		// Token: 0x06012BDC RID: 76764 RVA: 0x0072CD2C File Offset: 0x0072AF2C
		private string GetNavigationNodeUrl(SPWeb web)
		{
			string layoutsFolder = SPUtility.GetLayoutsFolder(web.Site);
			return SPUrlUtility.CombineUrl(layoutsFolder, "appredirect.aspx?instance_id=" + SPHttpUtility.UrlKeyValueEncode(base.AppInstanceId) + "&quick_launch=1");
		}

		// Token: 0x06012BDD RID: 76765 RVA: 0x0072CD67 File Offset: 0x0072AF67
		internal override Guid GenerateIsolationKey()
		{
			return new Guid("872211a4-ec0d-4374-a7da-d6e86c4c6922");
		}
	}
}
