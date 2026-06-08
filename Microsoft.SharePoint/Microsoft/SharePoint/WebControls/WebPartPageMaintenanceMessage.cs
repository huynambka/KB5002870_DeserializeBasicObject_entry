using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x020022E2 RID: 8930
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public sealed class WebPartPageMaintenanceMessage : FormComponent
	{
		// Token: 0x17006845 RID: 26693
		// (get) Token: 0x06015E2E RID: 89646 RVA: 0x00861321 File Offset: 0x0085F521
		protected override string DefaultTemplateName
		{
			get
			{
				return "WebPartPageMaintenanceMessage";
			}
		}

		// Token: 0x17006846 RID: 26694
		// (get) Token: 0x06015E2F RID: 89647 RVA: 0x00861328 File Offset: 0x0085F528
		public override bool ComponentRequiresPostback
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17006847 RID: 26695
		// (get) Token: 0x06015E30 RID: 89648 RVA: 0x0086132B File Offset: 0x0085F52B
		// (set) Token: 0x06015E31 RID: 89649 RVA: 0x0086134D File Offset: 0x0085F54D
		public override bool Visible
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				return !base.ItemContext.InSavePostBack && base.ControlMode == SPControlMode.Edit && base.Visible;
			}
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			set
			{
				base.Visible = value;
			}
		}

		// Token: 0x06015E32 RID: 89650 RVA: 0x00861358 File Offset: 0x0085F558
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void CreateChildControls()
		{
			if (base.ControlMode == SPControlMode.Display || base.ControlMode == SPControlMode.New)
			{
				return;
			}
			SPListItem listItem = base.ItemContext.ListItem;
			if (listItem == null)
			{
				return;
			}
			string text = (string)listItem["FileLeafRef"];
			if (string.IsNullOrEmpty(text))
			{
				return;
			}
			if (!text.EndsWith(".aspx", StringComparison.OrdinalIgnoreCase))
			{
				return;
			}
			base.CreateChildControls();
			HyperLink hyperLink = (HyperLink)this.TemplateContainer.FindControl("WebPartMaintenancePageLink");
			if (hyperLink == null)
			{
				throw new ArgumentException("Corrupted WebPartEditMessage template.");
			}
			hyperLink.NavigateUrl = this.Web.GetServerRelativeUrlFromUrl(SPUtility.ContextLayoutsFolder + "/spcontnt.aspx") + "?url=" + SPHttpUtility.UrlKeyValueEncode((string)listItem["ServerUrl"]);
		}
	}
}
