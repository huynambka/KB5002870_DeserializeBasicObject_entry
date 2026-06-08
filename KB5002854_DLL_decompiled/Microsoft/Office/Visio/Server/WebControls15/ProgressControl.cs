using System.Globalization;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.Office.Visio.Server.Internal.Resources;

namespace Microsoft.Office.Visio.Server.WebControls15;

internal sealed class ProgressControl : Panel
{
	internal const string LoadingImage = "Microsoft.Office.Visio.Server.WebControls15.Images.Loading.gif";

	internal const string StoppedImage = "Microsoft.Office.Visio.Server.WebControls15.Images.CloseButton.png";

	protected override HtmlTextWriterTag TagKey => HtmlTextWriterTag.Div;

	public ProgressControl()
	{
		CssClass = "VwaProgressControl VwaProgressLoading";
	}

	protected override void CreateChildControls()
	{
		base.CreateChildControls();
		EnsureID();
		HtmlTable htmlTable = new HtmlTable();
		Controls.Add(htmlTable);
		htmlTable.Attributes.Add("class", "VwaProgressControl");
		htmlTable.Attributes.Add("aria-live", "Saving");
		htmlTable.Attributes.Add("role", "alert");
		htmlTable.CellPadding = 0;
		htmlTable.CellSpacing = 0;
		htmlTable.Attributes.Add("summary", string.Empty);
		HtmlTableRow htmlTableRow = new HtmlTableRow();
		htmlTable.Rows.Add(htmlTableRow);
		htmlTableRow.Cells.Add(CreateImageControl());
		htmlTableRow.Cells.Add(CreateTextControl());
		htmlTableRow.Cells.Add(CreateCancelButton());
	}

	private static HtmlTableCell CreateTextControl()
	{
		HtmlTableCell htmlTableCell = new HtmlTableCell();
		try
		{
			HtmlGenericControl htmlGenericControl = new HtmlGenericControl("span");
			htmlTableCell.Controls.Add(htmlGenericControl);
			htmlGenericControl.Attributes.Add("class", "VwaProgressControl");
			HtmlTableCell result = htmlTableCell;
			htmlTableCell = null;
			return result;
		}
		finally
		{
			htmlTableCell?.Dispose();
		}
	}

	private static HtmlTableCell CreateCancelButton()
	{
		HtmlTableCell htmlTableCell = new HtmlTableCell();
		try
		{
			htmlTableCell.ColSpan = 2;
			HtmlInputButton htmlInputButton = new HtmlInputButton();
			htmlTableCell.Controls.Add(htmlInputButton);
			htmlInputButton.Attributes.Add("class", "VwaProgressControl VwaProgressLoading");
			htmlInputButton.Value = StringResourceManager.GetString("CancelButtonText");
			HtmlTableCell result = htmlTableCell;
			htmlTableCell = null;
			return result;
		}
		finally
		{
			htmlTableCell?.Dispose();
		}
	}

	private HtmlTableCell CreateImageControl()
	{
		string src = null;
		string src2 = null;
		if (Page != null && Page.ClientScript != null)
		{
			src = Page.ClientScript.GetWebResourceUrl(GetType(), "Microsoft.Office.Visio.Server.WebControls15.Images.Loading.gif");
			src2 = Page.ClientScript.GetWebResourceUrl(GetType(), "Microsoft.Office.Visio.Server.WebControls15.Images.CloseButton.png");
		}
		string resourceName = string.Format(CultureInfo.InvariantCulture, "LoadingImageTipText");
		string resourceName2 = string.Format(CultureInfo.InvariantCulture, "StoppedImageTipText");
		HtmlTableCell htmlTableCell = new HtmlTableCell();
		try
		{
			HtmlImage htmlImage = new HtmlImage();
			htmlTableCell.Controls.Add(htmlImage);
			htmlImage.Attributes.Add("class", "VwaProgressControl");
			htmlImage.Attributes.Add("alt", "");
			htmlImage.Attributes.Add("title", StringResourceManager.GetString(resourceName));
			htmlImage.Src = src;
			HtmlImage htmlImage2 = new HtmlImage();
			htmlTableCell.Controls.Add(htmlImage2);
			htmlImage2.Attributes.Add("class", "VwaProgressControl");
			htmlImage2.Attributes.Add("alt", "");
			htmlImage2.Attributes.Add("title", StringResourceManager.GetString(resourceName2));
			htmlImage2.Src = src2;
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
