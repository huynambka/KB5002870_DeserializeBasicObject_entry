using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.Office.Visio.Server.Internal.Resources;

namespace Microsoft.Office.Visio.Server.WebControls15;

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
		HtmlControl htmlControl = CreateSilverlightDeprecateBarBody();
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
		htmlControl = CreateCompatibilityBarBody();
		try
		{
			notificationBarEntry = new NotificationBarEntry("Compatibility", NotificationBarEntry.EntryType.Informational, StringResourceManager.GetString("CompatibilityBarEntryTitle"), htmlControl);
			Controls.Add(notificationBarEntry);
			htmlControl = null;
		}
		finally
		{
			htmlControl?.Dispose();
		}
		htmlControl = CreateDataBindingConflictBarBody();
		try
		{
			notificationBarEntry = new NotificationBarEntry("DataBindingConflict", NotificationBarEntry.EntryType.Informational, StringResourceManager.GetString("DataBindingConflictBarEntryTitle"), htmlControl);
			Controls.Add(notificationBarEntry);
			htmlControl = null;
		}
		finally
		{
			htmlControl?.Dispose();
		}
		htmlControl = CreateRefreshBarBody();
		try
		{
			notificationBarEntry = new NotificationBarEntry("Refresh", NotificationBarEntry.EntryType.Critical, StringResourceManager.GetString("RefreshBarEntryTitle_15"), htmlControl);
			Controls.Add(notificationBarEntry);
			htmlControl = null;
		}
		finally
		{
			htmlControl?.Dispose();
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
			InitializeEntryTable(htmlTable, out var htmlTableRow);
			AddEntryTextAsTableCell(htmlTableRow, "RefreshBarEntryText_15");
			AddNormalButtonAsTableCell(htmlTableRow, "Details", "Details", "RefreshDetailsText", "RefreshDetailsTooltipText");
			AddNormalButtonAsTableCell(htmlTableRow, "AllowRefresh", "AllowRefresh", "AllowRefreshText", "AllowRefreshTooltipText");
			HtmlTable result = htmlTable;
			htmlTable = null;
			return result;
		}
		finally
		{
			htmlTable?.Dispose();
		}
	}

	private static HtmlControl CreateCompatibilityBarBody()
	{
		HtmlTable htmlTable = new HtmlTable();
		try
		{
			InitializeEntryTable(htmlTable, out var htmlTableRow);
			AddEntryTextAsTableCell(htmlTableRow, "CompatibilityBarEntryText");
			AddNormalButtonAsTableCell(htmlTableRow, "Details", "Details", "CompatibilityBarDetailsText", "CompatibilityBarDetailsTooltipText");
			HtmlTable result = htmlTable;
			htmlTable = null;
			return result;
		}
		finally
		{
			htmlTable?.Dispose();
		}
	}

	private static HtmlControl CreateDataBindingConflictBarBody()
	{
		HtmlTable htmlTable = new HtmlTable();
		try
		{
			InitializeEntryTable(htmlTable, out var htmlTableRow);
			AddEntryTextAsTableCell(htmlTableRow, "DataBindingConflictBarEntryText");
			AddNormalButtonAsTableCell(htmlTableRow, "Details", "Details", "DataBindingConflictBarDetailsText", "DataBindingConflictBarTooltipText");
			HtmlTable result = htmlTable;
			htmlTable = null;
			return result;
		}
		finally
		{
			htmlTable?.Dispose();
		}
	}

	private static void InitializeEntryTable(HtmlTable htmlTable, out HtmlTableRow htmlTableRow)
	{
		htmlTable.CellPadding = 0;
		htmlTable.CellSpacing = 0;
		htmlTable.Attributes.Add("summary", string.Empty);
		htmlTable.Attributes.Add("class", "VwaNotifButtonGroup");
		htmlTableRow = new HtmlTableRow();
		htmlTable.Rows.Add(htmlTableRow);
	}

	private static void AddEntryTextAsTableCell(HtmlTableRow htmlTableRow, string barEntrytextID)
	{
		HtmlTableCell htmlTableCell = new HtmlTableCell();
		htmlTableRow.Cells.Add(htmlTableCell);
		htmlTableCell.Attributes.Add("class", "VwaNotificationText");
		htmlTableCell.InnerText = StringResourceManager.GetString(barEntrytextID);
	}

	private static void AddNormalButtonAsTableCell(HtmlTableRow htmlTableRow, string buttonID, string buttonName, string buttonTextID, string buttonTooltipTextID)
	{
		HtmlTableCell htmlTableCell = new HtmlTableCell();
		htmlTableRow.Cells.Add(htmlTableCell);
		htmlTableCell.Attributes.Add("nowrap", "true");
		HtmlGenericControl htmlGenericControl = new HtmlGenericControl("div");
		htmlTableCell.Controls.Add(htmlGenericControl);
		htmlGenericControl.ID = buttonID;
		htmlGenericControl.Attributes.Add("name", buttonName);
		htmlGenericControl.Attributes.Add("class", "VwaNotificationButton VwaNotifButtonNormal");
		htmlGenericControl.InnerText = StringResourceManager.GetString(buttonTextID);
		htmlGenericControl.Attributes.Add("title", StringResourceManager.GetString(buttonTooltipTextID));
	}
}
