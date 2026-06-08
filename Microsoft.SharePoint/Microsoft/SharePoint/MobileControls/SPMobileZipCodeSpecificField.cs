using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.MobileControls
{
	// Token: 0x020025E8 RID: 9704
	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPMobileZipCodeSpecificField : SPMobileBaseTextField
	{
		// Token: 0x170071BC RID: 29116
		// (get) Token: 0x06017A65 RID: 96869 RVA: 0x008FD258 File Offset: 0x008FB458
		protected override string TextLengthLimitKey
		{
			get
			{
				return "mobile_singlelinetextfieldtextlimit";
			}
		}

		// Token: 0x170071BD RID: 29117
		// (get) Token: 0x06017A66 RID: 96870 RVA: 0x008FD260 File Offset: 0x008FB460
		protected override SPMobileFieldValidator FieldValidatorControl
		{
			get
			{
				if (this.m_fieldValidator == null && !this.ReadOnly && (this.PageType == PAGETYPE.PAGE_NEWFORM || this.PageType == PAGETYPE.PAGE_EDITFORM))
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

		// Token: 0x0400F28F RID: 62095
		private SPMobileTextFieldValidator m_fieldValidator;
	}
}
