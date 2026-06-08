using System.Security.Permissions;
using System.Web.UI;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class SearchAreaHyperlink : ClusteredHyperlink
{
	internal const string HyperlinkID = "onetIDGoSearch";

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void AddAttributesToRender(HtmlTextWriter writer)
	{
		base.AddAttributesToRender(writer);
		writer.AddAttribute(HtmlTextWriterAttribute.Title, Text);
		writer.AddAttribute("id", "onetIDGoSearch");
	}
}
