using System;

namespace Microsoft.SharePoint.Portal.WebControls;

internal class ProjectSummaryLatePanel : ProjectSummaryPanelInfo
{
	protected override string CssClassForPanelTitleItemCount => "ms-psum-late ms-psum-heading-number";

	protected override string CssClassForPreviewItemCount => "ms-psum-late";

	public override string NoItemsText => StringResourceManager.GetString((LocStringId)8243);

	public override string PanelInternalName => "LatePanel";

	public ProjectSummaryLatePanel(ProjectSummaryInfo info, ProjectSummaryPanelConfig panelConfig, string baseId)
		: base(info, panelConfig, baseId)
	{
	}

	protected override bool DoesItemBelongToPanel(SPListItem item)
	{
		if (ProjectSummaryPanelInfo.DoesItemHaveDate(item))
		{
			DateTime dateForItem = ProjectSummaryPanelInfo.GetDateForItem(item);
			if (ProjectSummaryPanelInfo.IsItemIncompleted(item))
			{
				return dateForItem < ProjectSite.SharePointToday;
			}
			return false;
		}
		return false;
	}

	protected override string GetPanelTitleLinkUrl()
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Expected O, but got Unknown
		if (_info.PrimaryTaskList == null)
		{
			return null;
		}
		foreach (SPView item in (SPBaseCollection)_info.PrimaryTaskList.Views)
		{
			SPView val = item;
			if (val.Url.EndsWith("/late.aspx", StringComparison.Ordinal))
			{
				return val.ServerRelativeUrl;
			}
		}
		return null;
	}
}
