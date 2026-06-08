using System;
using System.Security.Permissions;
using System.Web.UI;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Publishing.WebControls;

[MdsCompliant(IsCompliant = true)]
internal sealed class SeoKeywords : SeoBaseControl
{
	private string keywords;

	protected override void OnPreRender(EventArgs args)
	{
		string currentTermPropertyValue = SeoBaseControl.GetCurrentTermPropertyValue("_Sys_Seo_PropKeywords");
		if (!string.IsNullOrWhiteSpace(currentTermPropertyValue))
		{
			keywords = currentTermPropertyValue;
			return;
		}
		currentTermPropertyValue = SeoBaseControl.GetFieldContents("SeoKeywords") as string;
		if (!string.IsNullOrWhiteSpace(currentTermPropertyValue))
		{
			keywords = currentTermPropertyValue;
		}
	}

	[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
	protected override void Render(HtmlTextWriter writer)
	{
		string contextValue = CatalogSearchContext.Current.GetContextValue("SeoPropKeywords");
		if (!string.IsNullOrWhiteSpace(contextValue))
		{
			keywords = contextValue;
		}
		if (keywords != null)
		{
			writer.Write("<meta name=\"keywords\" content=\"" + HttpEncodingUtility.HtmlAttributeEncode(keywords) + "\" />");
		}
	}
}
