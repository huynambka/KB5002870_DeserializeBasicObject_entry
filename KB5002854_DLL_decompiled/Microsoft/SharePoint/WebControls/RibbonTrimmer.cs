using System;
using System.Security.Permissions;

namespace Microsoft.SharePoint.WebControls;

[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
public class RibbonTrimmer
{
	public const string PublishTabTrimmingVisibilityContext = "PublishTabTrimmingVisibilityContext";

	private SPRibbon ribbon;

	private SPList currentList;

	public SPRibbon Ribbon => ribbon;

	public SPList CurrentList => currentList;

	public RibbonTrimmer(SPRibbon ribbon)
	{
		if (ribbon == null)
		{
			throw new ArgumentNullException("ribbon");
		}
		this.ribbon = ribbon;
		currentList = SPContext.Current.List;
		this.ribbon.EnableVisibilityContext("PublishTabTrimmingVisibilityContext");
	}

	public void Trim()
	{
		if (ribbon != null && currentList != null)
		{
			TrimPublishTab();
			TrimPageTab();
			TrimFormatTextTab();
		}
	}

	protected virtual void TrimPublishTab()
	{
		bool flag = true;
		flag &= TrimPublishingGroup();
		if (flag & TrimWorkflowGroup())
		{
			ribbon.TrimById("Ribbon.PublishTab", "PublishTabTrimmingVisibilityContext");
		}
	}

	protected virtual bool TrimPublishingGroup()
	{
		bool result = true;
		if (currentList.EnableMinorVersions)
		{
			result = false;
		}
		else
		{
			ribbon.TrimById("Ribbon.PublishTab.Publishing.Publish", "WSSPageStateVisibilityContext");
		}
		if (currentList.EnableModeration)
		{
			result = false;
		}
		else
		{
			ribbon.TrimById("Ribbon.PublishTab.Publishing.Approve", "WSSPageStateVisibilityContext");
			ribbon.TrimById("Ribbon.PublishTab.Publishing.Reject", "WSSPageStateVisibilityContext");
		}
		return result;
	}

	protected virtual bool TrimWorkflowGroup()
	{
		bool result = true;
		if (currentList.WorkflowsAssociated)
		{
			result = false;
		}
		else
		{
			ribbon.TrimById("Ribbon.PublishTab.Workflow", "WSSPageStateVisibilityContext");
		}
		return result;
	}

	protected virtual void TrimPageTab()
	{
		if (!currentList.EnableMinorVersions)
		{
			ribbon.TrimById("Ribbon.WikiPageTab.EditAndCheckout.SaveAndPublish");
		}
	}

	protected virtual void TrimFormatTextTab()
	{
		if (!currentList.EnableMinorVersions)
		{
			ribbon.TrimById("Ribbon.EditingTools.CPEditTab.EditAndCheckout.SaveAndPublish");
		}
	}
}
