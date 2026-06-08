using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.Office.Visio.Server.Internal.Resources;

namespace Microsoft.Office.Visio.Server.WebControls15;

internal class NotificationBarEntry : Panel, INamingContainer
{
	public enum EntryType
	{
		Normal,
		Informational,
		Critical
	}

	private EntryType type;

	private string title;

	private HtmlControl body;

	protected override HtmlTextWriterTag TagKey => HtmlTextWriterTag.Div;

	public NotificationBarEntry(string id, EntryType type, string title, HtmlControl body)
	{
		ID = id;
		this.type = type;
		this.title = title;
		this.body = body;
		CssClass = ((this.type == EntryType.Critical) ? "VwaNotificationBarEntry VwaNotificationCritical" : ((this.type == EntryType.Normal) ? "VwaNotificationBarEntry VwaNotificationNormal" : "VwaNotificationBarEntry VwaNotificationInformational"));
	}

	protected override void CreateChildControls()
	{
		base.CreateChildControls();
		EnsureID();
		HtmlTable htmlTable = new HtmlTable();
		Controls.Add(htmlTable);
		htmlTable.Attributes.Add("class", "VwaNotificationBarEntry");
		htmlTable.CellPadding = 0;
		htmlTable.CellSpacing = 0;
		htmlTable.Attributes.Add("summary", string.Empty);
		HtmlTableRow htmlTableRow = new HtmlTableRow();
		htmlTable.Rows.Add(htmlTableRow);
		htmlTableRow.Controls.Add(CreateImageControl());
		htmlTableRow.Controls.Add(CreateTitleControl());
		htmlTableRow.Controls.Add(CreateBodyControl());
		htmlTableRow.Controls.Add(CreateCloseButton());
	}

	private HtmlControl CreateImageControl()
	{
		string src = null;
		if (Page != null && Page.ClientScript != null)
		{
			src = Page.ClientScript.GetWebResourceUrl(GetType(), "Microsoft.Office.Visio.Server.WebControls15.Images.AllImages.png");
		}
		HtmlTableCell htmlTableCell = new HtmlTableCell();
		try
		{
			HtmlGenericControl htmlGenericControl = new HtmlGenericControl("div");
			htmlTableCell.Controls.Add(htmlGenericControl);
			htmlGenericControl.Attributes.Add("class", "VwaNotificationImage");
			HtmlImage htmlImage = new HtmlImage();
			htmlGenericControl.Controls.Add(htmlImage);
			htmlImage.ID = "Image";
			htmlImage.Attributes.Add("class", (type == EntryType.Critical) ? "VwaNotificationCritical" : ((type == EntryType.Normal) ? "VwaNotificationNormal" : "VwaNotificationInformational"));
			htmlImage.Src = src;
			HtmlTableCell result = htmlTableCell;
			htmlTableCell = null;
			return result;
		}
		finally
		{
			htmlTableCell?.Dispose();
		}
	}

	private HtmlControl CreateTitleControl()
	{
		HtmlTableCell htmlTableCell = new HtmlTableCell();
		try
		{
			htmlTableCell.Attributes.Add("nowrap", "true");
			HtmlGenericControl htmlGenericControl = new HtmlGenericControl("span");
			htmlTableCell.Controls.Add(htmlGenericControl);
			htmlGenericControl.ID = "Title";
			htmlGenericControl.Attributes.Add("class", "VwaNotificationTitle");
			htmlGenericControl.InnerText = title;
			HtmlTableCell result = htmlTableCell;
			htmlTableCell = null;
			return result;
		}
		finally
		{
			htmlTableCell?.Dispose();
		}
	}

	private HtmlControl CreateBodyControl()
	{
		HtmlTableCell htmlTableCell = new HtmlTableCell();
		try
		{
			htmlTableCell.Attributes.Add("class", "VwaNotificationBody");
			htmlTableCell.Controls.Add(body);
			HtmlTableCell result = htmlTableCell;
			htmlTableCell = null;
			return result;
		}
		finally
		{
			htmlTableCell?.Dispose();
		}
	}

	private HtmlControl CreateCloseButton()
	{
		string src = null;
		if (Page != null && Page.ClientScript != null)
		{
			src = Page.ClientScript.GetWebResourceUrl(GetType(), "Microsoft.Office.Visio.Server.WebControls15.Images.AllImages.png");
		}
		HtmlTableCell htmlTableCell = new HtmlTableCell();
		try
		{
			HtmlGenericControl htmlGenericControl = new HtmlGenericControl("div");
			htmlTableCell.Controls.Add(htmlGenericControl);
			htmlGenericControl.ID = "CloseButton";
			htmlGenericControl.Attributes.Add("class", "VwaNotificationClose");
			htmlGenericControl.Attributes.Add("name", "NotificationClose");
			htmlGenericControl.Attributes.Add("title", StringResourceManager.GetString("CloseButtonTooltipText"));
			HtmlImage htmlImage = new HtmlImage();
			htmlGenericControl.Controls.Add(htmlImage);
			htmlImage.Src = src;
			HtmlTableCell result = htmlTableCell;
			htmlTableCell = null;
			return result;
		}
		finally
		{
			htmlTableCell?.Dispose();
		}
	}
}
