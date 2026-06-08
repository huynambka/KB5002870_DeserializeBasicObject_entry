using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.WebControls;

public class SuiteBarBrandingElement : WebControl
{
	protected override void Render(HtmlTextWriter writer)
	{
		SPWebApplication context = SPWebApplication.Context;
		string text = ((context != null) ? context.SuiteBarBrandingElementHtml : null);
		if (text != null)
		{
			writer.WriteLine(text);
		}
	}
}
