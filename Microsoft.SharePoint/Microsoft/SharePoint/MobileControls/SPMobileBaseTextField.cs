using System;
using System.Collections;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.MobileControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.MobileControls
{
	// Token: 0x020025E7 RID: 9703
	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPMobileBaseTextField : SPMobileBaseFieldControl
	{
		// Token: 0x06017A58 RID: 96856 RVA: 0x008FCF6C File Offset: 0x008FB16C
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnPreRender(EventArgs e)
		{
			base.OnPreRender(e);
			if (!this.Page.IsPostBack && this.PageType == PAGETYPE.PAGE_NEWFORM && string.Compare(this.InternalName, "Title", StringComparison.OrdinalIgnoreCase) == 0)
			{
				string value = SPRequestParameterUtility.GetValue<string>(this.Context.Request, "Title");
				if (!string.IsNullOrEmpty(value))
				{
					this.Value = value;
				}
			}
		}

		// Token: 0x170071B6 RID: 29110
		// (get) Token: 0x06017A59 RID: 96857 RVA: 0x008FCFCE File Offset: 0x008FB1CE
		// (set) Token: 0x06017A5A RID: 96858 RVA: 0x008FCFDB File Offset: 0x008FB1DB
		public virtual string Text
		{
			get
			{
				return this.TextBoxControl.Text;
			}
			set
			{
				this.TextBoxControl.Text = value;
			}
		}

		// Token: 0x170071B7 RID: 29111
		// (get) Token: 0x06017A5B RID: 96859 RVA: 0x008FCFE9 File Offset: 0x008FB1E9
		// (set) Token: 0x06017A5C RID: 96860 RVA: 0x008FCFF1 File Offset: 0x008FB1F1
		public override object Value
		{
			get
			{
				return this.Text;
			}
			set
			{
				this.Text = Convert.ToString(value, CultureInfo.InvariantCulture);
			}
		}

		// Token: 0x06017A5D RID: 96861 RVA: 0x008FD004 File Offset: 0x008FB204
		protected override MobileControl CreateControlForNew()
		{
			if (this.Field == null)
			{
				return null;
			}
			if (!this.Page.IsPostBack)
			{
				this.TextBoxControl.Text = this.Field.GetFieldValueForEdit(this.ItemFieldValue);
			}
			return this.TextBoxControl;
		}

		// Token: 0x06017A5E RID: 96862 RVA: 0x008FD040 File Offset: 0x008FB240
		protected override MobileControl CreateControlForEdit()
		{
			MobileControl mobileControl = null;
			if (this.Item != null && this.Field != null)
			{
				if (this.NeedEllipsisRendering)
				{
					mobileControl = this.CreateControlForDisplay();
				}
				else
				{
					if (!this.Page.IsPostBack)
					{
						this.TextBoxControl.Text = this.Field.GetFieldValueForEdit(this.ItemFieldValue);
					}
					mobileControl = this.TextBoxControl;
				}
			}
			return mobileControl;
		}

		// Token: 0x06017A5F RID: 96863 RVA: 0x008FD0A4 File Offset: 0x008FB2A4
		protected override BaseValidator[] CreateValidators()
		{
			if (this.Field == null || this.ReadOnly)
			{
				return null;
			}
			ArrayList arrayList = new ArrayList();
			if (this.RequiredFieldValidatorControl != null)
			{
				arrayList.Add(this.RequiredFieldValidatorControl);
			}
			if (base.ListDataValidatorControl != null)
			{
				base.ListDataValidatorControl.ControlToValidate = this.ValidationControlId;
				arrayList.Add(base.ListDataValidatorControl);
			}
			if (base.UniqueFieldValidatorControl != null)
			{
				base.UniqueFieldValidatorControl.ControlToValidate = this.ValidationControlId;
				arrayList.Add(base.UniqueFieldValidatorControl);
			}
			if (this.FieldValidatorControl != null)
			{
				arrayList.Add(this.FieldValidatorControl);
			}
			BaseValidator[] array = null;
			if (arrayList.Count > 0)
			{
				array = new BaseValidator[arrayList.Count];
			}
			int num = 0;
			foreach (object obj in arrayList)
			{
				BaseValidator baseValidator = (BaseValidator)obj;
				array[num++] = baseValidator;
			}
			return array;
		}

		// Token: 0x170071B8 RID: 29112
		// (get) Token: 0x06017A60 RID: 96864 RVA: 0x008FD1A8 File Offset: 0x008FB3A8
		protected virtual string ValidationControlId
		{
			get
			{
				return this.TextBoxControl.ID;
			}
		}

		// Token: 0x170071B9 RID: 29113
		// (get) Token: 0x06017A61 RID: 96865 RVA: 0x008FD1B8 File Offset: 0x008FB3B8
		protected virtual RequiredFieldValidator RequiredFieldValidatorControl
		{
			get
			{
				if (base.Required && this.m_RequiredFieldValidatorControl == null)
				{
					this.m_RequiredFieldValidatorControl = new RequiredFieldValidator();
					this.m_RequiredFieldValidatorControl.ControlToValidate = this.ValidationControlId;
					this.m_RequiredFieldValidatorControl.ErrorMessage = SPResource.GetString("MissingRequiredField", new object[0]);
				}
				return this.m_RequiredFieldValidatorControl;
			}
		}

		// Token: 0x170071BA RID: 29114
		// (get) Token: 0x06017A62 RID: 96866 RVA: 0x008FD212 File Offset: 0x008FB412
		protected virtual SPMobileFieldValidator FieldValidatorControl
		{
			get
			{
				return null;
			}
		}

		// Token: 0x170071BB RID: 29115
		// (get) Token: 0x06017A63 RID: 96867 RVA: 0x008FD215 File Offset: 0x008FB415
		protected virtual TextBox TextBoxControl
		{
			get
			{
				if (this.m_TextBoxControl == null)
				{
					this.m_TextBoxControl = new SPMobileTextBox();
					this.m_TextBoxControl.ID = this.Field.InternalName + "_TextBox";
				}
				return this.m_TextBoxControl;
			}
		}

		// Token: 0x0400F28D RID: 62093
		private RequiredFieldValidator m_RequiredFieldValidatorControl;

		// Token: 0x0400F28E RID: 62094
		private SPMobileTextBox m_TextBoxControl;
	}
}
