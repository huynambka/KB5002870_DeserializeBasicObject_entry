using System;
using System.Collections.ObjectModel;
using System.Security.Permissions;
using System.Web.UI;
using Microsoft.SharePoint.Publishing.Administration;
using Microsoft.SharePoint.Publishing.WebControls;
using Microsoft.SharePoint.WebControls;
using Microsoft.Web.CommandUI;

namespace Microsoft.SharePoint.Publishing.Internal.WebControls;

[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
public sealed class PublishingRibbonTrimmer : RibbonTrimmer
{
	private Page page;

	public PublishingRibbonTrimmer(Page page, SPRibbon ribbon)
		: base(ribbon)
	{
		this.page = page;
	}

	protected override void TrimPublishTab()
	{
		bool flag = true;
		flag &= ((RibbonTrimmer)this).TrimPublishingGroup();
		flag &= ((RibbonTrimmer)this).TrimWorkflowGroup();
		flag &= TrimVariationsGroup();
		if (flag & TrimTranslationGroup())
		{
			((Ribbon)(object)((RibbonTrimmer)this).Ribbon).TrimById("Ribbon.PublishTab", "PublishTabTrimmingVisibilityContext");
		}
	}

	private bool TrimVariationsGroup()
	{
		bool result = true;
		SPContext current = SPContext.Current;
		if (current != null)
		{
			PublishingWeb publishingWeb = PublishingWeb.GetPublishingWeb(ConsoleUtilities.ContextualWeb);
			if (!publishingWeb.IsInVariationHierarchy)
			{
				((Ribbon)(object)((RibbonTrimmer)this).Ribbon).TrimById("Ribbon.PublishTab.Variations", "WSSPageStateVisibilityContext");
			}
			else
			{
				result = false;
			}
		}
		else
		{
			result = false;
		}
		return result;
	}

	private bool TrimTranslationGroup()
	{
		bool result = true;
		SPContext current = SPContext.Current;
		if (current != null)
		{
			PublishingWeb publishingWeb = PublishingWeb.GetPublishingWeb(ConsoleUtilities.ContextualWeb);
			if (publishingWeb == null || publishingWeb.Label == null || publishingWeb.Label.TranslationSettings == null || (!publishingWeb.Label.TranslationSettings.IsHumanTranslationEnabled && !publishingWeb.Label.TranslationSettings.IsMachineTranslationEnabled))
			{
				((Ribbon)(object)((RibbonTrimmer)this).Ribbon).TrimById("Ribbon.PublishTab.Translation", "WSSPageStateVisibilityContext");
			}
			else
			{
				result = false;
			}
		}
		else
		{
			result = false;
		}
		return result;
	}

	protected override bool TrimPublishingGroup()
	{
		((Ribbon)(object)((RibbonTrimmer)this).Ribbon).TrimById("Ribbon.PublishTab.Workflow.ManageWorkflow", "WSSPageStateVisibilityContext");
		bool flag = true;
		flag &= ((RibbonTrimmer)this).TrimPublishingGroup();
		AuthoringStates currentState = ConsoleNode.CurrentState(page);
		if (ConsoleNode.IsValidStateForNode(AuthoringStates.IsSchedulingEnabledFalse, currentState))
		{
			((Ribbon)(object)((RibbonTrimmer)this).Ribbon).TrimById("Ribbon.PublishTab.Publishing.Schedule", "WSSPageStateVisibilityContext");
		}
		else
		{
			flag = false;
		}
		SPContext current = SPContext.Current;
		if (current != null)
		{
			Collection<Guid> enabledQuickDeployJobsForSite = ContentDeploymentJob.GetEnabledQuickDeployJobsForSite(current.Site);
			if (enabledQuickDeployJobsForSite == null || enabledQuickDeployJobsForSite.Count == 0)
			{
				((Ribbon)(object)((RibbonTrimmer)this).Ribbon).TrimById("Ribbon.PublishTab.Publishing.QuickDeploy", "WSSPageStateVisibilityContext");
			}
			else
			{
				flag = false;
			}
		}
		else
		{
			flag = false;
		}
		return flag;
	}

	protected override bool TrimWorkflowGroup()
	{
		bool result = true;
		ICachedListItem contextualListItemCached = ConsoleUtilities.ContextualListItemCached;
		if (contextualListItemCached != null && contextualListItemCached.ParentList != null && contextualListItemCached.ParentList.WorkflowAssociationsCount > 0 && ConsoleUtilities.CheckPermissions((SPBasePermissions)4))
		{
			result = false;
		}
		else
		{
			((Ribbon)(object)((RibbonTrimmer)this).Ribbon).TrimById("Ribbon.PublishTab.Workflow", "WSSPageStateVisibilityContext");
		}
		return result;
	}
}
