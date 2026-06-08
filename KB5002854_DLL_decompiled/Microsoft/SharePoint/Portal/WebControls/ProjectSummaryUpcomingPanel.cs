using System;
using System.Globalization;

namespace Microsoft.SharePoint.Portal.WebControls;

internal class ProjectSummaryUpcomingPanel : ProjectSummaryPanelInfo
{
	protected override string CssClassForPanelTitleItemCount => "ms-psum-heading-number";

	public override string NoItemsText => StringResourceManager.GetString((LocStringId)8247);

	public override string PanelInternalName => "UpcomingPanel";

	public ProjectSummaryUpcomingPanel(ProjectSummaryInfo info, ProjectSummaryPanelConfig panelConfig, string baseId)
		: base(info, panelConfig, baseId)
	{
	}

	public override string GetDateTextForItem(SPListItem item)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Invalid comparison between Unknown and I4
		if ((int)item.ParentList.BaseTemplate == 106)
		{
			DateTime dateTime = (DateTime)item[SPBuiltInFieldId.StartDate];
			DateTime dateTime2 = (DateTime)item[SPBuiltInFieldId.EndDate];
			string text = dateTime.ToString("g", CultureInfo.CurrentCulture);
			string text2 = ((!(dateTime.Date == dateTime2.Date)) ? dateTime2.ToString("g", CultureInfo.CurrentCulture) : dateTime2.ToString("t", CultureInfo.CurrentCulture));
			return string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString((LocStringId)8249), new object[2] { text, text2 });
		}
		return base.GetDateTextForItem(item);
	}

	protected override bool DoesItemBelongToPanel(SPListItem item)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Invalid comparison between Unknown and I4
		if ((int)item.ParentList.BaseTemplate == 106)
		{
			DateTime dateTime = SPContext.Current.RegionalSettings.TimeZone.UTCToLocalTime(DateTime.UtcNow);
			DateTime dateTime2 = dateTime.AddDays(_panelConfig.DaysToSearch);
			if ((DateTime)item[SPBuiltInFieldId.EndDate] >= dateTime)
			{
				return (DateTime)item[SPBuiltInFieldId.EndDate] <= dateTime2;
			}
			return false;
		}
		if (ProjectSummaryPanelInfo.DoesItemHaveDate(item))
		{
			DateTime dateForItem = ProjectSummaryPanelInfo.GetDateForItem(item);
			if (ProjectSummaryPanelInfo.IsItemIncompleted(item) && dateForItem >= ProjectSite.SharePointToday)
			{
				return dateForItem <= ProjectSite.SharePointToday.AddDays(_panelConfig.DaysToSearch);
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
			if (val.Url.EndsWith("/Upcoming.aspx", StringComparison.Ordinal))
			{
				return val.ServerRelativeUrl;
			}
		}
		return null;
	}
}
