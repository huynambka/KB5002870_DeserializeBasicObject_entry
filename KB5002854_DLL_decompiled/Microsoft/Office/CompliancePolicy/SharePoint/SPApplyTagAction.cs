using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using Microsoft.Office.CompliancePolicy.PolicyEvaluation;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.CompliancePolicy.SharePoint;

public class SPApplyTagAction : ApplyTagAction
{
	public bool ComplianceTagBlockDelete
	{
		get
		{
			if (base.TagRetentionComplianceAction != RetentionComplianceAction.Keep)
			{
				return base.TagRetentionComplianceAction == RetentionComplianceAction.KeepAndDelete;
			}
			return true;
		}
	}

	public SPApplyTagAction(List<Argument> arguments, string externalName)
		: base(arguments, externalName)
	{
	}

	public SPApplyTagAction(ActionData actionData, CreationContext creationContext)
		: base(actionData, creationContext)
	{
	}

	public new static SPApplyTagAction Create(ActionData actionData, CreationContext creationContext)
	{
		return new SPApplyTagAction(actionData, creationContext);
	}

	protected override ExecutionControl OnExecute(PolicyEvaluationContext context)
	{
		return SetItemTag(context);
	}

	private ExecutionControl SetItemTag(PolicyEvaluationContext context)
	{
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Expected O, but got Unknown
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		if (context.SourceItem == null)
		{
			throw new ArgumentNullException("SourceItem");
		}
		Stopwatch stopwatch = new Stopwatch();
		stopwatch.Start();
		ULS.SendTraceTag(20460571u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Component={0} Begin SPTagAction.OnExecute for item {1}", "IPSiteLevelPolicy", context.SourceItem.Id);
		SPMonitoredScope val = new SPMonitoredScope("SPApplyTagAction:OnExecute");
		try
		{
			if (!(context.SourceItem is SPListItemComplianceItem sPListItemComplianceItem))
			{
				throw new PolicyEvaluationPermanentException("SPApplyTagAction can be invoked only on SPListItemPolicyItem");
			}
			if (sPListItemComplianceItem.ListItem == null)
			{
				throw new PolicyEvaluationPermanentException("Unable to retrieve List Item from SPListItemPolicyItem");
			}
			Guid guid = ((sPListItemComplianceItem.ListItem.ParentList.ParentWeb.Site.SiteSubscription != null) ? sPListItemComplianceItem.ListItem.ParentList.ParentWeb.Site.SiteSubscription.Id.Id : Guid.Empty);
			try
			{
				SPFolder folder = sPListItemComplianceItem.ListItem.Folder;
				if (folder != null)
				{
					ULS.SendTraceTag(20460572u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Tenant={0};Skip Policy Action for item {1 since it is a folder.", guid, context.SourceItem.Id);
					return ExecutionControl.Execute;
				}
				string complianceTag = sPListItemComplianceItem.ListItem.ComplianceInfo.ComplianceTag;
				ULS.SendTraceTag(20460573u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Tenant={0}; Set Compliance tag on  item {1}. Compliance Tag Id {2}", guid, context.SourceItem.Id, base.ComplianceTagId.ToString());
				if (!string.IsNullOrEmpty(base.TagName) && base.TagName != complianceTag)
				{
					if (ComplianceTagBlockDelete)
					{
						ULS.SendTraceTag(20460574u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Set blockdelete Compliance tag on  item {0}. Compliance Tag Name {1}", context.SourceItem.Id, base.TagName);
						sPListItemComplianceItem.ListItem.SetComplianceTagWithHold(base.TagName);
					}
					else
					{
						ULS.SendTraceTag(20460575u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Set non blockdelete Compliance tag on  item {0}. Compliance Tag Name {1}", context.SourceItem.Id, base.TagName);
						sPListItemComplianceItem.ListItem.SetComplianceTagWithNoHold(base.TagName);
					}
				}
			}
			catch (Exception ex)
			{
				stopwatch.Stop();
				ULS.SendTraceTag(20460576u, ULSCat.msoulscat_DLC_PerfOptics, ULSTraceLevel.Unexpected, "Tenant={0}; Error executing Delete Action on item {1} Exception: {2}. Execution time={3}", guid, sPListItemComplianceItem.ListItem.Url, ex, stopwatch.ElapsedMilliseconds);
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		stopwatch.Stop();
		ULS.SendTraceTag(20460577u, ULSCat.msoulscat_DLC_PerfOptics, ULSTraceLevel.Medium, OpticsUtility.GeneratePerfLog("IPSiteLevelPolicy", "SPApplyTagAction", "Tag", (int)stopwatch.ElapsedMilliseconds, string.Format(CultureInfo.InvariantCulture, "End SPTagAction.OnExecute for item {0}", new object[1] { context.SourceItem.Id })));
		return ExecutionControl.Execute;
	}
}
