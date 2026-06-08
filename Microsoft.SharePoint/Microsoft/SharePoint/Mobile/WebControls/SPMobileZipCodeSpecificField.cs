using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Mobile.WebControls
{
	// Token: 0x02002532 RID: 9522
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPMobileZipCodeSpecificField : SPMobileBaseTextField
	{
		// Token: 0x17006FF0 RID: 28656
		// (get) Token: 0x06017643 RID: 95811 RVA: 0x008ED12F File Offset: 0x008EB32F
		protected override string TextLengthLimitKey
		{
			get
			{
				return "mobile_singlelinetextfieldtextlimit";
			}
		}

		// Token: 0x17006FF1 RID: 28657
		// (get) Token: 0x06017644 RID: 95812 RVA: 0x008ED138 File Offset: 0x008EB338
		protected override SPMobileFieldValidator FieldValidatorControl
		{
			get
			{
				if (this.m_fieldValidator == null && !this.SPReadOnly && (this.PageType == PAGETYPE.PAGE_NEWFORM || this.PageType == PAGETYPE.PAGE_EDITFORM))
				{
					this.m_fieldValidator = new SPMobileTextFieldValidator
					{
						FieldControl = this,
						ControlToValidate = this.TextBoxControl.ID
					};
				}
				return this.m_fieldValidator;
			}
		}

		// Token: 0x0400F19B RID: 61851
		private SPMobileTextFieldValidator m_fieldValidator;
	}
}
