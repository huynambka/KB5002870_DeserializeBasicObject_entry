using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Mobile.Controls;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Mobile.WebControls
{
	// Token: 0x02002558 RID: 9560
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPMobileTextField : SPMobileBaseTextField
	{
		// Token: 0x17007074 RID: 28788
		// (get) Token: 0x06017744 RID: 96068 RVA: 0x008F0DDA File Offset: 0x008EEFDA
		public SPFieldText TextField
		{
			get
			{
				return this.Field as SPFieldText;
			}
		}

		// Token: 0x17007075 RID: 28789
		// (get) Token: 0x06017745 RID: 96069 RVA: 0x008F0DE7 File Offset: 0x008EEFE7
		protected override string TextLengthLimitKey
		{
			get
			{
				return "mobile_singlelinetextfieldtextlimit";
			}
		}

		// Token: 0x17007076 RID: 28790
		// (get) Token: 0x06017746 RID: 96070 RVA: 0x008F0DF0 File Offset: 0x008EEFF0
		protected override SPMobileFieldValidator FieldValidatorControl
		{
			get
			{
				if (this.m_FieldValidator == null && !this.SPReadOnly && (this.PageType == PAGETYPE.PAGE_NEWFORM || this.PageType == PAGETYPE.PAGE_EDITFORM))
				{
					this.m_FieldValidator = new SPMobileTextFieldValidator();
					this.m_FieldValidator.FieldControl = this;
					this.m_FieldValidator.ControlToValidate = this.TextBoxControl.ID;
					this.m_FieldValidator.CssClass = "mb-form-field-validate";
					this.m_FieldValidator.Attributes.Add("style", "font-size:12px; color:red;");
					this.m_FieldValidator.Display = ValidatorDisplay.Dynamic;
				}
				return this.m_FieldValidator;
			}
		}

		// Token: 0x17007077 RID: 28791
		// (get) Token: 0x06017747 RID: 96071 RVA: 0x008F0E88 File Offset: 0x008EF088
		protected override Microsoft.SharePoint.Mobile.Controls.TextBox TextBoxControl
		{
			get
			{
				if (base.TextBoxControl != null && this.TextField != null)
				{
					base.TextBoxControl.MaxLength = this.TextField.MaxLength;
				}
				return base.TextBoxControl;
			}
		}

		// Token: 0x06017748 RID: 96072 RVA: 0x008F0EB8 File Offset: 0x008EF0B8
		protected override Control CreateControlForView()
		{
			Control control = base.TryCreateMailToOrPhoneCallLink(this.FieldValueAsText);
			return control ?? base.CreateControlForView();
		}

		// Token: 0x17007078 RID: 28792
		// (get) Token: 0x06017749 RID: 96073 RVA: 0x008F0EDD File Offset: 0x008EF0DD
		internal override bool EnablePhoneCallLink
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17007079 RID: 28793
		// (get) Token: 0x0601774A RID: 96074 RVA: 0x008F0EE0 File Offset: 0x008EF0E0
		private string FieldValueAsText
		{
			get
			{
				if (string.IsNullOrEmpty(this.m_fieldValueAsText))
				{
					this.m_fieldValueAsText = this.Field.GetFieldValueAsText(this.ItemFieldValue);
				}
				return this.m_fieldValueAsText;
			}
		}

		// Token: 0x0400F1CD RID: 61901
		private SPMobileTextFieldValidator m_FieldValidator;

		// Token: 0x0400F1CE RID: 61902
		private string m_fieldValueAsText = string.Empty;
	}
}
