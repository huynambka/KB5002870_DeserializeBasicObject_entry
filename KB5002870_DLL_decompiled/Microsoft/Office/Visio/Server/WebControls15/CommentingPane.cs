using System.Globalization;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.Office.Visio.Server.Internal.Resources;

namespace Microsoft.Office.Visio.Server.WebControls15;

internal sealed class CommentingPane : Frame
{
	private HtmlTableCell newCommentControl;

	public HtmlTableCell NewCommentControl => newCommentControl;

	public CommentingPane()
	{
		base.AllowResize = false;
	}

	protected override HtmlControl CreateTitleBar()
	{
		HtmlControl result = base.CreateTitleBar();
		HtmlTableRow htmlTableRow = new HtmlTableRow();
		titleBarControl.Rows.Add(htmlTableRow);
		newCommentControl = new HtmlTableCell();
		htmlTableRow.Cells.Add(newCommentControl);
		return result;
	}

	protected override void CreateContent()
	{
		CssClass = string.Format(CultureInfo.InvariantCulture, "VwaFrame VwaCommentingPane {0}", new object[1] { (Direction == ContentDirection.RightToLeft) ? "VwaCommentingPaneRtl" : "VwaCommentingPaneLtr" });
		base.TitleBarControl.Attributes.Add("class", "VwaFrameTitleBar VwaCommentingTitleBar");
		base.TitleControl.Attributes.Add("class", "VwaCommentingTitle");
		base.TitleControl.InnerText = StringResourceManager.GetString("CommentingPaneTitle");
		NewCommentControl.Attributes.Add("class", "VwaNewCommentButton");
		NewCommentControl.Controls.Add(CreateNewCommentButton());
		Controls.Add(CreateCommentingPart());
		ProgressControl progressControl = new ProgressControl();
		Controls.Add(progressControl);
		progressControl.ID = "ProgressControl";
	}

	private static HtmlControl CreateCommentingPart()
	{
		HtmlGenericControl htmlGenericControl = new HtmlGenericControl("div");
		try
		{
			htmlGenericControl.ID = "CommentingPart";
			htmlGenericControl.Attributes.Add("class", "VwaCommentingPart");
			HtmlGenericControl result = htmlGenericControl;
			htmlGenericControl = null;
			return result;
		}
		finally
		{
			htmlGenericControl?.Dispose();
		}
	}

	private HtmlControl CreateNewCommentButton()
	{
		string text = "NewComment";
		string textResourceName = string.Format(CultureInfo.InvariantCulture, "{0}ButtonText", new object[1] { text });
		string tooltipTextResourceName = string.Format(CultureInfo.InvariantCulture, "{0}ButtonTooltipText", new object[1] { text });
		string cssClassName = string.Format(CultureInfo.InvariantCulture, "VwaToolbarButton Vwa{0}Button", new object[1] { text });
		string imageUrl = null;
		if (Page != null && Page.ClientScript != null)
		{
			imageUrl = Page.ClientScript.GetWebResourceUrl(GetType(), "Microsoft.Office.Visio.Server.WebControls15.Images.AllImages.png");
		}
		return Button.CreateLabeledImageButton(text, imageUrl, cssClassName, textResourceName, tooltipTextResourceName);
	}
}
