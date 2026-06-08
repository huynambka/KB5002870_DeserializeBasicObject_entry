using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.MobileControls;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.MobileControls
{
	// Token: 0x0200260F RID: 9743
	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPMobileTextField : SPMobileBaseTextField
	{
		// Token: 0x1700724C RID: 29260
		// (get) Token: 0x06017B85 RID: 97157 RVA: 0x009014E6 File Offset: 0x008FF6E6
		public SPFieldText TextField
		{
			get
			{
				return this.Field as SPFieldText;
			}
		}

		// Token: 0x1700724D RID: 29261
		// (get) Token: 0x06017B86 RID: 97158 RVA: 0x009014F3 File Offset: 0x008FF6F3
		protected override string TextLengthLimitKey
		{
			get
			{
				return "mobile_singlelinetextfieldtextlimit";
			}
		}

		// Token: 0x1700724E RID: 29262
		// (get) Token: 0x06017B87 RID: 97159 RVA: 0x009014FC File Offset: 0x008FF6FC
		protected override SPMobileFieldValidator FieldValidatorControl
		{
			get
			{
				if (this.m_FieldValidator == null && !this.ReadOnly && (this.PageType == PAGETYPE.PAGE_NEWFORM || this.PageType == PAGETYPE.PAGE_EDITFORM))
				{
					this.m_FieldValidator = new SPMobileTextFieldValidator();
					this.m_FieldValidator.FieldControl = this;
					this.m_FieldValidator.ControlToValidate = this.TextBoxControl.ID;
				}
				return this.m_FieldValidator;
			}
		}

		// Token: 0x1700724F RID: 29263
		// (get) Token: 0x06017B88 RID: 97160 RVA: 0x0090155E File Offset: 0x008FF75E
		protected override TextBox TextBoxControl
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

		// Token: 0x06017B89 RID: 97161 RVA: 0x0090158C File Offset: 0x008FF78C
		protected override MobileControl CreateControlForView()
		{
			MobileControl mobileControl = base.TryCreateMailToOrPhoneCallLink(this.FieldValueAsText);
			return mobileControl ?? base.CreateControlForView();
		}

		// Token: 0x17007250 RID: 29264
		// (get) Token: 0x06017B8A RID: 97162 RVA: 0x009015B1 File Offset: 0x008FF7B1
		internal override bool EnablePhoneCallLink
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17007251 RID: 29265
		// (get) Token: 0x06017B8B RID: 97163 RVA: 0x009015B4 File Offset: 0x008FF7B4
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

		// Token: 0x0400F2BD RID: 62141
		private SPMobileTextFieldValidator m_FieldValidator;

		// Token: 0x0400F2BE RID: 62142
		private string m_fieldValueAsText = string.Empty;
	}
}
