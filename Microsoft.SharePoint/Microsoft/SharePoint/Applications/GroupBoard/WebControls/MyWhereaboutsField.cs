using System;
using System.ComponentModel;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Applications.GroupBoard.WebControls
{
	// Token: 0x02003590 RID: 13712
	[EditorBrowsable(EditorBrowsableState.Never)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class MyWhereaboutsField : FormComponent, IValidator
	{
		// Token: 0x1700A3BD RID: 41917
		// (get) Token: 0x0601FE20 RID: 130592 RVA: 0x00B0C3C5 File Offset: 0x00B0A5C5
		protected override string DefaultTemplateName
		{
			get
			{
				return "GroupBoardMyWhereaboutsField";
			}
		}

		// Token: 0x1700A3BE RID: 41918
		// (get) Token: 0x0601FE21 RID: 130593 RVA: 0x00B0C3CC File Offset: 0x00B0A5CC
		// (set) Token: 0x0601FE22 RID: 130594 RVA: 0x00B0C3D4 File Offset: 0x00B0A5D4
		public bool IsValid
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				return this.m_fIsValid;
			}
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			set
			{
				this.m_fIsValid = value;
			}
		}

		// Token: 0x1700A3BF RID: 41919
		// (get) Token: 0x0601FE23 RID: 130595 RVA: 0x00B0C3DD File Offset: 0x00B0A5DD
		// (set) Token: 0x0601FE24 RID: 130596 RVA: 0x00B0C3E5 File Offset: 0x00B0A5E5
		public string ErrorMessage
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				return this.m_errorMessage;
			}
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			set
			{
				this.m_errorMessage = value;
			}
		}

		// Token: 0x0601FE25 RID: 130597 RVA: 0x00B0C3EE File Offset: 0x00B0A5EE
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnInit(EventArgs e)
		{
			base.OnInit(e);
			this.Page.Validators.Add(this);
		}

		// Token: 0x0601FE26 RID: 130598 RVA: 0x00B0C408 File Offset: 0x00B0A608
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnPreRender(EventArgs e)
		{
			base.OnPreRender(e);
			if (!this.Page.IsPostBack && base.ControlMode == SPControlMode.Edit)
			{
				string text = string.Empty;
				if (this.ListItem["MyWhereabout1"] != null)
				{
					text = text + Convert.ToString(this.ListItem["MyWhereabout1"], CultureInfo.InvariantCulture) + "\r\n";
				}
				if (this.ListItem["MyWhereabout2"] != null)
				{
					text = text + Convert.ToString(this.ListItem["MyWhereabout2"], CultureInfo.InvariantCulture) + "\r\n";
				}
				if (this.ListItem["MyWhereabout3"] != null)
				{
					text = text + Convert.ToString(this.ListItem["MyWhereabout3"], CultureInfo.InvariantCulture) + "\r\n";
				}
				if (this.ListItem["MyWhereabout4"] != null)
				{
					text = text + Convert.ToString(this.ListItem["MyWhereabout4"], CultureInfo.InvariantCulture) + "\r\n";
				}
				if (this.ListItem["MyWhereabout5"] != null)
				{
					text = text + Convert.ToString(this.ListItem["MyWhereabout5"], CultureInfo.InvariantCulture) + "\r\n";
				}
				this.m_myWhereabouts.Text = text;
			}
		}

		// Token: 0x0601FE27 RID: 130599 RVA: 0x00B0C564 File Offset: 0x00B0A764
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void CreateChildControls()
		{
			base.CreateChildControls();
			if (base.ControlMode != SPControlMode.Edit)
			{
				return;
			}
			this.m_myWhereabouts = (TextBox)this.TemplateContainer.FindControl("txtMyWhereabouts");
			if (this.m_myWhereabouts == null)
			{
				throw new ArgumentException(SPResource.GetString("InvalidControlTemplate", new object[] { "txtMyWhereabouts" }));
			}
		}

		// Token: 0x0601FE28 RID: 130600 RVA: 0x00B0C5C4 File Offset: 0x00B0A7C4
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void Render(HtmlTextWriter output)
		{
			base.Render(output);
			if (!this.IsValid)
			{
				if (string.IsNullOrEmpty(this.ErrorMessage))
				{
					this.ErrorMessage = SPResource.GetString("InvalidFieldValue", new object[0]);
				}
				output.Write("<span class=\"ms-formvalidation\">");
				SPHttpUtility.HtmlEncode(this.ErrorMessage, output);
				output.Write("</span><br>");
			}
		}

		// Token: 0x0601FE29 RID: 130601 RVA: 0x00B0C628 File Offset: 0x00B0A828
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public void Validate()
		{
			if (!this.Visible)
			{
				return;
			}
			string text = this.m_myWhereabouts.Text;
			string[] array = text.Split(new string[] { "\r\n" }, StringSplitOptions.RemoveEmptyEntries);
			int num = array.GetLength(0);
			if (num < 0 || num > 5)
			{
				this.IsValid = false;
				this.ErrorMessage = SPResource.GetString("WAMyWhereaboutsFieldValidateErrorMessage", new object[0]);
				return;
			}
			for (int i = 0; i < num; i++)
			{
				if (array[i].Length > 100)
				{
					this.IsValid = false;
					this.ErrorMessage = string.Format(CultureInfo.InvariantCulture, SPResource.GetString("WAMyWhereaboutsFieldValidateErrorMessage2", new object[0]), new object[] { Convert.ToString(100, CultureInfo.InvariantCulture) });
					return;
				}
			}
			if (this.IsValid)
			{
				this.ListItem["MyWhereabout1"] = ((num > 0) ? array[0] : null);
				num--;
				this.ListItem["MyWhereabout2"] = ((num > 0) ? array[1] : null);
				num--;
				this.ListItem["MyWhereabout3"] = ((num > 0) ? array[2] : null);
				num--;
				this.ListItem["MyWhereabout4"] = ((num > 0) ? array[3] : null);
				num--;
				this.ListItem["MyWhereabout5"] = ((num > 0) ? array[4] : null);
			}
		}

		// Token: 0x04019FEA RID: 106474
		private const int MAX_FIELD_LENGTH = 100;

		// Token: 0x04019FEB RID: 106475
		private TextBox m_myWhereabouts;

		// Token: 0x04019FEC RID: 106476
		private bool m_fIsValid = true;

		// Token: 0x04019FED RID: 106477
		private string m_errorMessage;
	}
}
