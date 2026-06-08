using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02000F60 RID: 3936
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class DialogMaster : MasterPage
	{
		// Token: 0x170030BB RID: 12475
		// (get) Token: 0x06009FED RID: 40941 RVA: 0x0040F9BA File Offset: 0x0040DBBA
		// (set) Token: 0x06009FEE RID: 40942 RVA: 0x0040F9D1 File Offset: 0x0040DBD1
		public string HelpKey
		{
			get
			{
				return this.ViewState["HelpKey"] as string;
			}
			set
			{
				this.ViewState["HelpKey"] = value;
			}
		}

		// Token: 0x170030BC RID: 12476
		// (get) Token: 0x06009FEF RID: 40943 RVA: 0x0040F9E4 File Offset: 0x0040DBE4
		// (set) Token: 0x06009FF0 RID: 40944 RVA: 0x0040F9EC File Offset: 0x0040DBEC
		public bool StrictMode { get; set; }

		// Token: 0x170030BD RID: 12477
		// (get) Token: 0x06009FF1 RID: 40945 RVA: 0x0040F9F8 File Offset: 0x0040DBF8
		// (set) Token: 0x06009FF2 RID: 40946 RVA: 0x0040FA2D File Offset: 0x0040DC2D
		public string Target
		{
			get
			{
				object obj = this.ViewState["Target"];
				if (obj != null && obj is string)
				{
					return (string)obj;
				}
				return "_self";
			}
			set
			{
				this.ViewState["Target"] = value;
			}
		}

		// Token: 0x170030BE RID: 12478
		// (get) Token: 0x06009FF3 RID: 40947 RVA: 0x0040FA40 File Offset: 0x0040DC40
		// (set) Token: 0x06009FF4 RID: 40948 RVA: 0x0040FA71 File Offset: 0x0040DC71
		public string FormTarget
		{
			get
			{
				object obj = this.ViewState["FormTarget"];
				if (obj != null && obj is string)
				{
					return (string)obj;
				}
				return null;
			}
			set
			{
				this.ViewState["FormTarget"] = value;
			}
		}

		// Token: 0x06009FF5 RID: 40949 RVA: 0x0040FA84 File Offset: 0x0040DC84
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnInit(EventArgs e)
		{
			base.OnInit(e);
		}

		// Token: 0x06009FF6 RID: 40950 RVA: 0x0040FA8D File Offset: 0x0040DC8D
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnLoad(EventArgs e)
		{
			base.OnLoad(e);
			SPPageContentManager.RegisterStartupScript(this.Page, base.GetType(), "ClientIDVariables", "var dialogMasterOkButtonClientId = \"" + this.OkButton.ClientID + "\";");
		}

		// Token: 0x06009FF7 RID: 40951 RVA: 0x0040FAC8 File Offset: 0x0040DCC8
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnPreRender(EventArgs e)
		{
			base.OnPreRender(e);
			this.DialogForm.Target = this.FormTarget;
			this.Page.Header.Controls.Add(new LiteralControl("<base target=\"" + this.Target + "\">"));
		}

		// Token: 0x06009FF8 RID: 40952 RVA: 0x0040FB1C File Offset: 0x0040DD1C
		protected void OkButton_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x06009FF9 RID: 40953 RVA: 0x0040FB1E File Offset: 0x0040DD1E
		protected string GetControlIdOrNullForClientScript(Control control)
		{
			if (control == null || string.IsNullOrEmpty(control.ClientID))
			{
				return "null";
			}
			return control.ClientID;
		}

		// Token: 0x04005BDF RID: 23519
		public Button OkButton;

		// Token: 0x04005BE0 RID: 23520
		public HtmlForm DialogForm;
	}
}
