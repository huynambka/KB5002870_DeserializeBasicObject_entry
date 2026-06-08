using System;
using System.Security.Permissions;
using System.Web.UI;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Publishing.WebControls;

[MdsCompliant(IsCompliant = true)]
internal sealed class SeoNoIndex : SeoBaseControl
{
	private bool robotsNoIndex;

	protected override void OnPreRender(EventArgs args)
	{
		string currentTermPropertyValue = SeoBaseControl.GetCurrentTermPropertyValue("_Sys_Seo_PropSitemapNoIndex");
		if (!string.IsNullOrEmpty(currentTermPropertyValue))
		{
			if (bool.TryParse(currentTermPropertyValue, out var result))
			{
				robotsNoIndex = result;
			}
			return;
		}
		object fieldContents = SeoBaseControl.GetFieldContents("RobotsNoIndex");
		if (fieldContents != null)
		{
			robotsNoIndex = fieldContents.ToString().Equals("1", StringComparison.OrdinalIgnoreCase);
		}
	}

	[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
	protected override void Render(HtmlTextWriter writer)
	{
		if (robotsNoIndex)
		{
			writer.Write("<meta name=\"robots\" content=\"noindex\" />");
		}
	}
}
