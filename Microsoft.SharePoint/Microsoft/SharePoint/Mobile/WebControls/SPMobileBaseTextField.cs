using System;
using System.Collections;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Mobile.Controls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Mobile.WebControls
{
	// Token: 0x02002531 RID: 9521
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPMobileBaseTextField : SPMobileBaseFieldControl
	{
		// Token: 0x06017636 RID: 95798 RVA: 0x008ECE08 File Offset: 0x008EB008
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

		// Token: 0x17006FEA RID: 28650
		// (get) Token: 0x06017637 RID: 95799 RVA: 0x008ECE6A File Offset: 0x008EB06A
		// (set) Token: 0x06017638 RID: 95800 RVA: 0x008ECE77 File Offset: 0x008EB077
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

		// Token: 0x17006FEB RID: 28651
		// (get) Token: 0x06017639 RID: 95801 RVA: 0x008ECE85 File Offset: 0x008EB085
		// (set) Token: 0x0601763A RID: 95802 RVA: 0x008ECE8D File Offset: 0x008EB08D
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

		// Token: 0x0601763B RID: 95803 RVA: 0x008ECEA0 File Offset: 0x008EB0A0
		protected override Control CreateControlForNew()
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

		// Token: 0x0601763C RID: 95804 RVA: 0x008ECEDC File Offset: 0x008EB0DC
		protected override Control CreateControlForEdit()
		{
			Control control = null;
			if (this.Item != null && this.Field != null)
			{
				if (this.NeedEllipsisRendering)
				{
					control = this.CreateControlForDisplay();
				}
				else
				{
					if (!this.Page.IsPostBack)
					{
						this.TextBoxControl.Text = this.Field.GetFieldValueForEdit(this.ItemFieldValue);
					}
					control = this.TextBoxControl;
				}
			}
			return control;
		}

		// Token: 0x0601763D RID: 95805 RVA: 0x008ECF40 File Offset: 0x008EB140
		protected override BaseValidator[] CreateValidators()
		{
			if (this.Field == null || this.SPReadOnly)
			{
				return null;
			}
			ArrayList arrayList = new ArrayList();
			if (this.FieldValidatorControl != null)
			{
				arrayList.Add(this.FieldValidatorControl);
			}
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

		// Token: 0x17006FEC RID: 28652
		// (get) Token: 0x0601763E RID: 95806 RVA: 0x008ED044 File Offset: 0x008EB244
		protected virtual string ValidationControlId
		{
			get
			{
				return this.TextBoxControl.ID;
			}
		}

		// Token: 0x17006FED RID: 28653
		// (get) Token: 0x0601763F RID: 95807 RVA: 0x008ED054 File Offset: 0x008EB254
		protected virtual RequiredFieldValidator RequiredFieldValidatorControl
		{
			get
			{
				if (base.Required && this.m_RequiredFieldValidatorControl == null)
				{
					this.m_RequiredFieldValidatorControl = new RequiredFieldValidator();
					this.m_RequiredFieldValidatorControl.ControlToValidate = this.ValidationControlId;
					this.m_RequiredFieldValidatorControl.ErrorMessage = SPResource.GetString(CultureInfo.CurrentUICulture, "MissingRequiredField", new object[0]);
					this.m_RequiredFieldValidatorControl.CssClass = "mb-form-required-validate";
					this.m_RequiredFieldValidatorControl.Attributes.Add("style", "font-size:12px; color:red;");
					this.m_RequiredFieldValidatorControl.Display = ValidatorDisplay.Dynamic;
				}
				return this.m_RequiredFieldValidatorControl;
			}
		}

		// Token: 0x17006FEE RID: 28654
		// (get) Token: 0x06017640 RID: 95808 RVA: 0x008ED0E9 File Offset: 0x008EB2E9
		protected virtual SPMobileFieldValidator FieldValidatorControl
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17006FEF RID: 28655
		// (get) Token: 0x06017641 RID: 95809 RVA: 0x008ED0EC File Offset: 0x008EB2EC
		protected virtual Microsoft.SharePoint.Mobile.Controls.TextBox TextBoxControl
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

		// Token: 0x0400F199 RID: 61849
		private RequiredFieldValidator m_RequiredFieldValidatorControl;

		// Token: 0x0400F19A RID: 61850
		private SPMobileTextBox m_TextBoxControl;
	}
}
