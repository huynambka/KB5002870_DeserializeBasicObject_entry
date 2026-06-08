using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x020022DF RID: 8927
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class CreationType : FormComponent
	{
		// Token: 0x1700683D RID: 26685
		// (get) Token: 0x06015E1B RID: 89627 RVA: 0x00861061 File Offset: 0x0085F261
		public override bool ComponentRequiresPostback
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06015E1C RID: 89628 RVA: 0x00861064 File Offset: 0x0085F264
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void Render(HtmlTextWriter output)
		{
			SPListItem splistItem = base.Item as SPListItem;
			string text = SPUtility.EmailSender(splistItem);
			if (!string.IsNullOrEmpty(text))
			{
				string text2 = string.Concat(new string[]
				{
					this.Web.Url,
					"/",
					SPUtility.ContextLayoutsFolder,
					"/EmailDetails.aspx?List=",
					base.List.ID.ToString(),
					"&Item=",
					splistItem.ID.ToString(CultureInfo.InvariantCulture)
				});
				output.Write(string.Concat(new string[]
				{
					"<a href=\"",
					SPHttpUtility.HtmlUrlAttributeEncode(SPHttpUtility.UrlPathEncode(text2, false)),
					"\" rel=\"sp_DialogLinkInternal\">",
					SPHttpUtility.HtmlEncode(SPResource.GetString("CreationTypeEmailed", new object[0])),
					"</a>"
				}));
			}
		}
	}
}
