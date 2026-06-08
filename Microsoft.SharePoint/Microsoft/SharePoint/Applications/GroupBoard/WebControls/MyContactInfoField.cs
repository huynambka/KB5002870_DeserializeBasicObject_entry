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
	// Token: 0x02003588 RID: 13704
	[EditorBrowsable(EditorBrowsableState.Never)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class MyContactInfoField : FormComponent, IValidator
	{
		// Token: 0x1700A397 RID: 41879
		// (get) Token: 0x0601FDC0 RID: 130496 RVA: 0x00B0B443 File Offset: 0x00B09643
		protected override string DefaultTemplateName
		{
			get
			{
				return "GroupBoardMyContactInfoField";
			}
		}

		// Token: 0x1700A398 RID: 41880
		// (get) Token: 0x0601FDC1 RID: 130497 RVA: 0x00B0B44A File Offset: 0x00B0964A
		// (set) Token: 0x0601FDC2 RID: 130498 RVA: 0x00B0B452 File Offset: 0x00B09652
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

		// Token: 0x1700A399 RID: 41881
		// (get) Token: 0x0601FDC3 RID: 130499 RVA: 0x00B0B45B File Offset: 0x00B0965B
		// (set) Token: 0x0601FDC4 RID: 130500 RVA: 0x00B0B463 File Offset: 0x00B09663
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

		// Token: 0x0601FDC5 RID: 130501 RVA: 0x00B0B46C File Offset: 0x00B0966C
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnInit(EventArgs e)
		{
			base.OnInit(e);
			this.Page.Validators.Add(this);
		}

		// Token: 0x0601FDC6 RID: 130502 RVA: 0x00B0B488 File Offset: 0x00B09688
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnPreRender(EventArgs e)
		{
			base.OnPreRender(e);
			if (!this.Page.IsPostBack && base.ControlMode == SPControlMode.Edit)
			{
				string text = string.Empty;
				if (this.ListItem["MyContactInfo1"] != null)
				{
					text = text + Convert.ToString(this.ListItem["MyContactInfo1"], CultureInfo.InvariantCulture) + "\r\n";
				}
				if (this.ListItem["MyContactInfo2"] != null)
				{
					text = text + Convert.ToString(this.ListItem["MyContactInfo2"], CultureInfo.InvariantCulture) + "\r\n";
				}
				if (this.ListItem["MyContactInfo3"] != null)
				{
					text = text + Convert.ToString(this.ListItem["MyContactInfo3"], CultureInfo.InvariantCulture) + "\r\n";
				}
				if (this.ListItem["MyContactInfo4"] != null)
				{
					text = text + Convert.ToString(this.ListItem["MyContactInfo4"], CultureInfo.InvariantCulture) + "\r\n";
				}
				if (this.ListItem["MyContactInfo5"] != null)
				{
					text = text + Convert.ToString(this.ListItem["MyContactInfo5"], CultureInfo.InvariantCulture) + "\r\n";
				}
				this.m_myContactInfo.Text = text;
			}
		}

		// Token: 0x0601FDC7 RID: 130503 RVA: 0x00B0B5E4 File Offset: 0x00B097E4
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void CreateChildControls()
		{
			base.CreateChildControls();
			if (base.ControlMode != SPControlMode.Edit)
			{
				return;
			}
			this.m_myContactInfo = (TextBox)this.TemplateContainer.FindControl("txtMyContactInfo");
			if (this.m_myContactInfo == null)
			{
				throw new ArgumentException(SPResource.GetString("InvalidControlTemplate", new object[] { "txtMyContactInfo" }));
			}
		}

		// Token: 0x0601FDC8 RID: 130504 RVA: 0x00B0B644 File Offset: 0x00B09844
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

		// Token: 0x0601FDC9 RID: 130505 RVA: 0x00B0B6A8 File Offset: 0x00B098A8
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public void Validate()
		{
			if (!this.Visible)
			{
				return;
			}
			string text = this.m_myContactInfo.Text;
			string[] array = text.Split(new string[] { "\r\n" }, StringSplitOptions.RemoveEmptyEntries);
			int num = array.GetLength(0);
			if (num < 0 || num > 5)
			{
				this.IsValid = false;
				this.ErrorMessage = SPResource.GetString("WAMyContactInfoFieldValidateErrorMessage", new object[0]);
				return;
			}
			for (int i = 0; i < num; i++)
			{
				if (array[i].Length > 100)
				{
					this.IsValid = false;
					this.ErrorMessage = string.Format(CultureInfo.InvariantCulture, SPResource.GetString("WAMyContactInfoFieldValidateErrorMessage2", new object[0]), new object[] { Convert.ToString(100, CultureInfo.InvariantCulture) });
					return;
				}
			}
			if (this.IsValid)
			{
				this.ListItem["MyContactInfo1"] = ((num > 0) ? array[0] : null);
				num--;
				this.ListItem["MyContactInfo2"] = ((num > 0) ? array[1] : null);
				num--;
				this.ListItem["MyContactInfo3"] = ((num > 0) ? array[2] : null);
				num--;
				this.ListItem["MyContactInfo4"] = ((num > 0) ? array[3] : null);
				num--;
				this.ListItem["MyContactInfo5"] = ((num > 0) ? array[4] : null);
			}
		}

		// Token: 0x04019FCD RID: 106445
		private const int MAX_FIELD_LENGTH = 100;

		// Token: 0x04019FCE RID: 106446
		private TextBox m_myContactInfo;

		// Token: 0x04019FCF RID: 106447
		private bool m_fIsValid = true;

		// Token: 0x04019FD0 RID: 106448
		private string m_errorMessage;
	}
}
