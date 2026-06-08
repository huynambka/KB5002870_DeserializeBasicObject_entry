using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Publishing.WebControls;

[MdsCompliant(IsCompliant = true)]
internal sealed class SeoBrowserTitle : SeoBaseControl
{
	private const string PageTitleName = "PlaceHolderPageTitle";

	private string browserTitle;

	protected override void OnPreRender(EventArgs args)
	{
		if (CatalogSearchContext.Current.GetContextValue("IsSearchPage") == bool.TrueString)
		{
			SetRenderDelegate();
			return;
		}
		string currentTermPropertyValue = SeoBaseControl.GetCurrentTermPropertyValue("_Sys_Seo_PropBrowserTitle");
		if (!string.IsNullOrWhiteSpace(currentTermPropertyValue))
		{
			browserTitle = currentTermPropertyValue;
			SetRenderDelegate();
			return;
		}
		currentTermPropertyValue = SeoBaseControl.GetFieldContents("SeoBrowserTitle") as string;
		if (!string.IsNullOrWhiteSpace(currentTermPropertyValue))
		{
			browserTitle = currentTermPropertyValue;
			SetRenderDelegate();
		}
	}

	private void SetRenderDelegate()
	{
		if (Page.Master.FindControl("PlaceHolderPageTitle") is ContentPlaceHolder contentPlaceHolder)
		{
			contentPlaceHolder.SetRenderMethodDelegate(RenderBrowserTitle);
		}
	}

	protected override void Render(HtmlTextWriter writer)
	{
	}

	private void RenderBrowserTitle(HtmlTextWriter writer, Control control)
	{
		string contextValue = CatalogSearchContext.Current.GetContextValue("SeoPropBrowserTitle");
		if (!string.IsNullOrWhiteSpace(contextValue))
		{
			browserTitle = contextValue;
		}
		writer.Write(SPHttpUtility.HtmlEncode(browserTitle));
	}
}
