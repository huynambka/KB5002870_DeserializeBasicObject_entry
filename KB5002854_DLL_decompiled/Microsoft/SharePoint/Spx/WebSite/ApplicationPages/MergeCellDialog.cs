using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Spx.WebSite.Controls;
using Microsoft.SharePoint.Spx.WebsiteCore;
using Microsoft.SharePoint.Spx.WebsiteCore.Controls;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Spx.WebSite.ApplicationPages;

public class MergeCellDialog : WebHostingDialogBase
{
	protected ResourceImage resourceImage1;

	protected string title = string.Empty;

	protected string label = string.Empty;

	protected string header = string.Empty;

	protected string icon = string.Empty;

	private static string ImageUrl => SPUtility.ContextLayoutsFolder + "/#LCID#/wh/images/spxpubeditor.png";

	protected override string ResourcePrefix => "MergeCellDialog";

	protected override void OnInit(EventArgs e)
	{
		InitializeComponent();
		((AdminPageBase)this).OnInit(e);
	}

	private void InitializeComponent()
	{
		((Control)(object)this).Load += Page_Load;
	}

	private void Page_Load(object sender, EventArgs e)
	{
		string text = ((Page)(object)this).Request.QueryString["mode"];
		if (string.IsNullOrEmpty(text))
		{
			throw new WebSiteException("This page requires query string parameter \"mode\"");
		}
		if (text != null && string.CompareOrdinal(text, "row") == 0)
		{
			title = GetString("MergeRowsTitle");
			header = GetString("MergeRowsHeader");
			label = GetString("EnterNumRows");
			icon = "merge_cell_vert32";
		}
		else
		{
			title = GetString("MergeColsTitle");
			header = GetString("MergeColsHeader");
			label = GetString("EnterNumCols");
			icon = "merge_cell_horiz32";
		}
		((Image)(object)resourceImage1).ImageUrl = ResourceUtility.GetResourceUrl((ResourceType)2, ImageUrl, true, false).ToString();
		((WebControl)(object)resourceImage1).CssClass = "spxpubeditor_" + icon;
		((Image)(object)resourceImage1).AlternateText = header;
	}
}
