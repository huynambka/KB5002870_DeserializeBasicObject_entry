using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x020022D8 RID: 8920
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public sealed class FileUploadedMessage : FormComponent
	{
		// Token: 0x1700682A RID: 26666
		// (get) Token: 0x06015DF9 RID: 89593 RVA: 0x00860B41 File Offset: 0x0085ED41
		public override bool Visible
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				return base.ItemContext.FormContext.UploadMode;
			}
		}

		// Token: 0x1700682B RID: 26667
		// (get) Token: 0x06015DFA RID: 89594 RVA: 0x00860B53 File Offset: 0x0085ED53
		public override bool ComponentRequiresPostback
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06015DFB RID: 89595 RVA: 0x00860B58 File Offset: 0x0085ED58
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void Render(HtmlTextWriter output)
		{
			if (SPUtility.IsCheckedOut(base.ItemContext.Item))
			{
				output.Write(SPHttpUtility.HtmlEncode(SPResource.GetString("UploadMissingRequiredProperties", new object[0])));
				return;
			}
			if (base.List.BaseTemplate == SPListTemplateType.SolutionCatalog)
			{
				output.Write(SPHttpUtility.HtmlEncode(SPResource.GetString("UploadSolutionSucceeded", new object[0])));
				return;
			}
			output.Write(SPHttpUtility.HtmlEncode(SPResource.GetString("UploadSucceeded", new object[0])));
		}
	}
}
