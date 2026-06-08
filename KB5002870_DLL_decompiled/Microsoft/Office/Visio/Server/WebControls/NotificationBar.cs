using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.Office.Visio.Server.Internal.Resources;

namespace Microsoft.Office.Visio.Server.WebControls;

internal sealed class NotificationBar : Panel, INamingContainer
{
	protected override HtmlTextWriterTag TagKey => HtmlTextWriterTag.Div;

	public NotificationBar()
	{
		CssClass = "VwaNotificationBar";
	}

	protected override void CreateChildControls()
	{
		base.CreateChildControls();
		EnsureID();
		NotificationBarEntry notificationBarEntry = null;
		HtmlControl htmlControl = CreateRefreshBarBody();
		try
		{
			notificationBarEntry = new NotificationBarEntry("Refresh", NotificationBarEntry.EntryType.Critical, StringResourceManager.GetString("RefreshBarEntryTitle"), htmlControl);
			Controls.Add(notificationBarEntry);
			htmlControl = null;
		}
		finally
		{
			htmlControl?.Dispose();
		}
		htmlControl = CreateSilverlightBarBody();
		try
		{
			notificationBarEntry = new NotificationBarEntry("Silverlight", NotificationBarEntry.EntryType.Normal, StringResourceManager.GetString("SilverlightBarEntryTitle"), htmlControl);
			Controls.Add(notificationBarEntry);
			htmlControl = null;
		}
		finally
		{
			htmlControl?.Dispose();
		}
		htmlControl = CreateSilverlightDeprecateBarBody();
		try
		{
			notificationBarEntry = new NotificationBarEntry("SilverlightDeprecate", NotificationBarEntry.EntryType.Critical, "", htmlControl);
			Controls.Add(notificationBarEntry);
			htmlControl = null;
		}
		finally
		{
			htmlControl?.Dispose();
		}
		if (notificationBarEntry.FindControl("Image") is HtmlImage htmlImage)
		{
			htmlImage.Attributes.Add("class", "VwaNotificationSilverlight");
		}
	}

	private static HtmlControl CreateSilverlightBarBody()
	{
		HtmlGenericControl htmlGenericControl = new HtmlGenericControl("span");
		try
		{
			htmlGenericControl.InnerText = StringResourceManager.GetString("SilverlightBarEntryText");
			HtmlAnchor htmlAnchor = new HtmlAnchor();
			htmlGenericControl.Controls.Add(htmlAnchor);
			htmlAnchor.ID = "Download";
			htmlAnchor.Attributes.Add("class", "VwaSilverlightDownload");
			htmlAnchor.HRef = "javascript:";
			htmlAnchor.InnerText = StringResourceManager.GetString("SilverlightDownloadText");
			HtmlGenericControl result = htmlGenericControl;
			htmlGenericControl = null;
			return result;
		}
		finally
		{
			htmlGenericControl?.Dispose();
		}
	}

	private static HtmlControl CreateSilverlightDeprecateBarBody()
	{
		HtmlGenericControl htmlGenericControl = new HtmlGenericControl("span");
		try
		{
			htmlGenericControl.InnerText = StringResourceManager.GetString("SilverlightDeprecatedBarEntryText");
			HtmlAnchor htmlAnchor = new HtmlAnchor();
			htmlGenericControl.Controls.Add(htmlAnchor);
			htmlAnchor.ID = "learnMore";
			htmlAnchor.Attributes.Add("class", "VwaSilverlightDeprecate");
			htmlAnchor.HRef = "javascript:";
			htmlAnchor.InnerText = StringResourceManager.GetString("SilverlightDeprecatedLearnMoreText");
			HtmlGenericControl result = htmlGenericControl;
			htmlGenericControl = null;
			return result;
		}
		finally
		{
			htmlGenericControl?.Dispose();
		}
	}

	private static HtmlControl CreateRefreshBarBody()
	{
		HtmlTable htmlTable = new HtmlTable();
		try
		{
			htmlTable.CellPadding = 0;
			htmlTable.CellSpacing = 0;
			htmlTable.Attributes.Add("summary", string.Empty);
			htmlTable.Attributes.Add("class", "VwaNotifButtonGroup");
			HtmlTableRow htmlTableRow = new HtmlTableRow();
			htmlTable.Rows.Add(htmlTableRow);
			HtmlTableCell htmlTableCell = new HtmlTableCell();
			htmlTableRow.Cells.Add(htmlTableCell);
			htmlTableCell.Attributes.Add("class", "VwaNotificationText");
			htmlTableCell.InnerText = StringResourceManager.GetString("RefreshBarEntryText");
			htmlTableCell = new HtmlTableCell();
			htmlTableRow.Cells.Add(htmlTableCell);
			htmlTableCell.Attributes.Add("nowrap", "true");
			HtmlGenericControl htmlGenericControl = new HtmlGenericControl("div");
			htmlTableCell.Controls.Add(htmlGenericControl);
			htmlGenericControl.ID = "Once";
			htmlGenericControl.Attributes.Add("name", "RefreshOnce");
			htmlGenericControl.Attributes.Add("class", "VwaNotificationButton VwaNotifButtonNormal");
			htmlGenericControl.InnerText = StringResourceManager.GetString("RefreshOnceText");
			htmlGenericControl.Attributes.Add("title", StringResourceManager.GetString("RefreshOnceTooltipText"));
			htmlTableCell = new HtmlTableCell();
			htmlTableRow.Cells.Add(htmlTableCell);
			htmlTableCell.Attributes.Add("nowrap", "true");
			htmlGenericControl = new HtmlGenericControl("div");
			htmlTableCell.Controls.Add(htmlGenericControl);
			htmlGenericControl.ID = "Always";
			htmlGenericControl.Attributes.Add("name", "RefreshAlways");
			htmlGenericControl.Attributes.Add("class", "VwaNotificationButton VwaNotifButtonNormal");
			htmlGenericControl.InnerText = StringResourceManager.GetString("RefreshAlwaysText");
			htmlGenericControl.Attributes.Add("title", StringResourceManager.GetString("RefreshAlwaysTooltipText"));
			HtmlTable result = htmlTable;
			htmlTable = null;
			return result;
		}
		finally
		{
			htmlTable?.Dispose();
		}
	}
}
