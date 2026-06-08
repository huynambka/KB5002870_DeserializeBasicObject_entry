using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.MobileControls;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.MobileControls
{
	// Token: 0x020025FE RID: 9726
	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPMobileMultiTextBox : MobileControl
	{
		// Token: 0x17007208 RID: 29192
		// (get) Token: 0x06017AF4 RID: 97012 RVA: 0x008FF524 File Offset: 0x008FD724
		protected global::System.Web.UI.WebControls.TextBox MultiTextBoxControl
		{
			get
			{
				if (this.m_textBoxControl == null)
				{
					this.m_textBoxControl = new global::System.Web.UI.WebControls.TextBox();
					this.m_textBoxControl.TextMode = TextBoxMode.MultiLine;
				}
				return this.m_textBoxControl;
			}
		}

		// Token: 0x06017AF5 RID: 97013 RVA: 0x008FF54C File Offset: 0x008FD74C
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnInit(EventArgs e)
		{
			base.OnInit(e);
			global::System.Web.UI.MobileControls.Panel panel = new global::System.Web.UI.MobileControls.Panel();
			panel.BreakAfter = this.BreakAfter;
			panel.Controls.Add(this.MultiTextBoxControl);
			this.Controls.Add(panel);
		}

		// Token: 0x17007209 RID: 29193
		// (get) Token: 0x06017AF6 RID: 97014 RVA: 0x008FF58F File Offset: 0x008FD78F
		// (set) Token: 0x06017AF7 RID: 97015 RVA: 0x008FF59C File Offset: 0x008FD79C
		public override string ID
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				return this.MultiTextBoxControl.ID;
			}
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			set
			{
				this.MultiTextBoxControl.ID = value;
			}
		}

		// Token: 0x1700720A RID: 29194
		// (get) Token: 0x06017AF8 RID: 97016 RVA: 0x008FF5AA File Offset: 0x008FD7AA
		// (set) Token: 0x06017AF9 RID: 97017 RVA: 0x008FF5B7 File Offset: 0x008FD7B7
		public string Text
		{
			get
			{
				return this.MultiTextBoxControl.Text;
			}
			set
			{
				this.MultiTextBoxControl.Text = value;
			}
		}

		// Token: 0x1700720B RID: 29195
		// (get) Token: 0x06017AFA RID: 97018 RVA: 0x008FF5C5 File Offset: 0x008FD7C5
		// (set) Token: 0x06017AFB RID: 97019 RVA: 0x008FF5D2 File Offset: 0x008FD7D2
		public int Rows
		{
			get
			{
				return this.MultiTextBoxControl.Rows;
			}
			set
			{
				this.MultiTextBoxControl.Rows = value;
			}
		}

		// Token: 0x06017AFC RID: 97020 RVA: 0x008FF5E0 File Offset: 0x008FD7E0
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void LoadPrivateViewState(object state)
		{
			this.MultiTextBoxControl.Text = Convert.ToString(state, CultureInfo.InvariantCulture);
		}

		// Token: 0x06017AFD RID: 97021 RVA: 0x008FF5F8 File Offset: 0x008FD7F8
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override object SavePrivateViewState()
		{
			return this.MultiTextBoxControl.Text;
		}

		// Token: 0x0400F2A9 RID: 62121
		private global::System.Web.UI.WebControls.TextBox m_textBoxControl;
	}
}
