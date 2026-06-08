using System;
using System.Security.Permissions;
using System.Web.UI;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Publishing.WebControls;

[MdsCompliant(IsCompliant = true)]
internal sealed class SeoMetaDescription : SeoBaseControl
{
	private string metaDescription;

	protected override void OnPreRender(EventArgs args)
	{
		string currentTermPropertyValue = SeoBaseControl.GetCurrentTermPropertyValue("_Sys_Seo_PropDescription");
		if (!string.IsNullOrWhiteSpace(currentTermPropertyValue))
		{
			metaDescription = currentTermPropertyValue;
			return;
		}
		currentTermPropertyValue = SeoBaseControl.GetFieldContents("SeoMetaDescription") as string;
		if (!string.IsNullOrWhiteSpace(currentTermPropertyValue))
		{
			metaDescription = currentTermPropertyValue;
		}
	}

	[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
	protected override void Render(HtmlTextWriter writer)
	{
		string contextValue = CatalogSearchContext.Current.GetContextValue("SeoPropDescription");
		if (!string.IsNullOrWhiteSpace(contextValue))
		{
			metaDescription = contextValue;
		}
		if (metaDescription != null)
		{
			writer.Write("<meta name=\"description\" content=\"" + HttpEncodingUtility.HtmlAttributeEncode(metaDescription) + "\" />");
		}
	}
}
