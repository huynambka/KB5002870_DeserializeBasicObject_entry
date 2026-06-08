using System;
using System.Collections.Generic;
using System.IO;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Lifecycle;
using Microsoft.SharePoint.Navigation;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Packaging;

internal sealed class SPQuickLaunchDeploymentGroup : SPAppDeploymentGroup
{
	protected override ITaskData TaskState
	{
		get
		{
			return taskState;
		}
		set
		{
			SPQuickLaunchDeploymentGroupTaskData sPQuickLaunchDeploymentGroupTaskData = value as SPQuickLaunchDeploymentGroupTaskData;
			taskState = sPQuickLaunchDeploymentGroupTaskData;
		}
	}

	public SPQuickLaunchDeploymentGroup()
	{
		taskState = new SPQuickLaunchDeploymentGroupTaskData();
	}

	public SPQuickLaunchDeploymentGroup(IEnumerable<SPAppPart> appParts)
		: base(appParts, new SPQuickLaunchDeploymentGroupTaskData())
	{
	}

	public override int GetEstimatedDurationMinutes()
	{
		return 1;
	}

	public override TaskSuccess Deploy()
	{
		using SPSite sPSite = new SPSite(base.SiteId);
		using SPWeb sPWeb = sPSite.OpenWeb(base.WebId);
		ULS.SendTraceTag(2365408u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPQuickLaunchDeploymentGroup: Deploy: Deploying quick launch deployment group under web {0}", sPWeb.Url);
		string title = null;
		using (new ThreadCultureScope(sPWeb))
		{
			SPAppInstance appInstance = SPAppCatalog.GetAppInstance(sPWeb, base.AppInstanceId);
			title = appInstance.Title;
		}
		string navigationNodeUrl = GetNavigationNodeUrl(sPWeb);
		SPNavigationNode node = new SPNavigationNode(title, navigationNodeUrl);
		sPWeb.Navigation.AddToQuickLaunch(node, SPQuickLaunchHeading.Recent);
		return new BooleanTaskSuccess(s: true);
	}

	public override TaskSuccess Rollback()
	{
		ULS.SendTraceTag(2365409u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPQuickLaunchDeploymentGroup: Rollback: Deleting navigation node.");
		return DeleteNavigationNode();
	}

	public override TaskSuccess SetReadOnly()
	{
		ULS.SendTraceTag(2365410u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPQuickLaunchDeploymentGroup: SetReadOnly: Doing nothing for SetReadOnly");
		return new BooleanTaskSuccess(s: true);
	}

	public override TaskSuccess UnSetReadOnly()
	{
		ULS.SendTraceTag(2365411u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPQuickLaunchDeploymentGroup: UnSetReadOnly: Doing nothing for UnSetReadOnly");
		return new BooleanTaskSuccess(s: true);
	}

	public override TaskSuccess Restore()
	{
		ULS.SendTraceTag(2365440u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "SPQuickLaunchDeploymentGroup: Restore: Doing nothing for Restore");
		return new BooleanTaskSuccess(s: true);
	}

	public override TaskSuccess RollbackRestore()
	{
		ULS.SendTraceTag(2365441u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPQuickLaunchDeploymentGroup: RollbackRestore: Deleting navigation node.");
		using (SPSite sPSite = SPSite.TryGetSiteById(base.SiteId))
		{
			if (sPSite != null)
			{
				SetRollbackRestoreSkippedFlag(skipped: false);
				return DeleteNavigationNode(sPSite);
			}
			if (base.IsSiteRecycled)
			{
				SetRollbackRestoreSkippedFlag(skipped: true);
				ULS.SendTraceTag(2762250u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "Skip RollbackRestore since the parent site is in recycle bin. InstanceId: {0}, SiteId : {1}", base.AppInstanceId, base.SiteId);
			}
			else
			{
				SetRollbackRestoreSkippedFlag(skipped: false);
				ULS.SendTraceTag(2762251u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "Skip RollbackRestore since the parent site is deleted. InstanceId: {0}, SiteId : {1}", base.AppInstanceId, base.SiteId);
			}
		}
		return new BooleanTaskSuccess(s: true);
	}

	private TaskSuccess DeleteNavigationNode()
	{
		SPSite sPSite = SPSite.TryGetSiteById(base.SiteId);
		if (sPSite == null)
		{
			return new BooleanTaskSuccess(s: true);
		}
		return DeleteNavigationNode(sPSite);
	}

	private TaskSuccess DeleteNavigationNode(SPSite site)
	{
		SPWeb sPWeb = null;
		try
		{
			sPWeb = site.OpenWeb(base.WebId);
		}
		catch (FileNotFoundException)
		{
			ULS.SendTraceTag(2365442u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPQuickLaunchDeploymentGroup: DeleteNavigationNode: Web '{0}' is not found", base.WebId);
		}
		if (sPWeb == null)
		{
			return new BooleanTaskSuccess(s: true);
		}
		ULS.SendTraceTag(2365443u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPQuickLaunchDeploymentGroup: DeleteNavigationNode");
		string navigationNodeUrl = GetNavigationNodeUrl(sPWeb);
		int num = 0;
		SPNavigationNode nodeByUrl = sPWeb.Navigation.GetNodeByUrl(navigationNodeUrl);
		while (nodeByUrl != null && num < 100)
		{
			nodeByUrl.Delete();
			nodeByUrl = sPWeb.Navigation.GetNodeByUrl(navigationNodeUrl);
			num++;
		}
		return new BooleanTaskSuccess(s: true);
	}

	private string GetNavigationNodeUrl(SPWeb web)
	{
		string layoutsFolder = SPUtility.GetLayoutsFolder(web.Site);
		return SPUrlUtility.CombineUrl(layoutsFolder, "appredirect.aspx?instance_id=" + SPHttpUtility.UrlKeyValueEncode(base.AppInstanceId) + "&quick_launch=1");
	}

	internal override Guid GenerateIsolationKey()
	{
		return new Guid("872211a4-ec0d-4374-a7da-d6e86c4c6922");
	}
}
