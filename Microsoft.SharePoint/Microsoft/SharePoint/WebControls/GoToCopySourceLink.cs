using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x020022D2 RID: 8914
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public sealed class GoToCopySourceLink : FormComponent
	{
		// Token: 0x17006819 RID: 26649
		// (get) Token: 0x06015DD9 RID: 89561 RVA: 0x0086071F File Offset: 0x0085E91F
		// (set) Token: 0x06015DDA RID: 89562 RVA: 0x00860751 File Offset: 0x0085E951
		public override bool Visible
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				return base.ControlMode != SPControlMode.New && !base.ItemContext.InSavePostBack && CopySourceInfo.IsCopySourceValid(this.ListItem.CopySource) && base.Visible;
			}
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			set
			{
				base.Visible = value;
			}
		}

		// Token: 0x1700681A RID: 26650
		// (get) Token: 0x06015DDB RID: 89563 RVA: 0x0086075A File Offset: 0x0085E95A
		public override bool ComponentRequiresPostback
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06015DDC RID: 89564 RVA: 0x00860760 File Offset: 0x0085E960
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void Render(HtmlTextWriter output)
		{
			SPHttpUtility.NoEncode("<a href=\"", output);
			Uri uri = new Uri(this.ListItem.CopySource);
			string text = uri.Scheme + "://" + uri.Host;
			if (uri.Port != 80)
			{
				text = text + ":" + uri.Port;
			}
			SPHttpUtility.HtmlEncode(text, output);
			SPHttpUtility.NoEncode("/" + SPUtility.ContextLayoutsFolder + "/copyutil.aspx?GoToDispForm=1&Use=url&ItemUrl=", output);
			SPHttpUtility.UrlKeyValueEncode(this.ListItem.CopySource, output);
			SPHttpUtility.NoEncode("\">", output);
			SPHttpUtility.HtmlEncode(SPResource.GetString("CopyGoToCopySource", new object[0]), output);
			SPHttpUtility.NoEncode("</a>", output);
		}
	}
}
