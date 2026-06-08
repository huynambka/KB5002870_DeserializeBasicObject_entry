using System;
using System.Security.Permissions;
using System.Web.UI;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02002429 RID: 9257
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal sealed class SearchAreaHyperlink : ClusteredHyperlink
	{
		// Token: 0x06016C10 RID: 93200 RVA: 0x008B03C7 File Offset: 0x008AE5C7
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void AddAttributesToRender(HtmlTextWriter writer)
		{
			base.AddAttributesToRender(writer);
			writer.AddAttribute(HtmlTextWriterAttribute.Title, this.Text);
			writer.AddAttribute("id", "onetIDGoSearch");
		}

		// Token: 0x0400E894 RID: 59540
		internal const string HyperlinkID = "onetIDGoSearch";
	}
}
