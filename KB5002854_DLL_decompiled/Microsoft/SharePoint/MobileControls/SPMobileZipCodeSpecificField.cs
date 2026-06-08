using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.MobileControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPMobileZipCodeSpecificField : SPMobileBaseTextField
{
	private SPMobileTextFieldValidator m_fieldValidator;

	protected override string TextLengthLimitKey => "mobile_singlelinetextfieldtextlimit";

	protected override SPMobileFieldValidator FieldValidatorControl
	{
		get
		{
			if (m_fieldValidator == null && !ReadOnly && (PageType == PAGETYPE.PAGE_NEWFORM || PageType == PAGETYPE.PAGE_EDITFORM))
			{
				m_fieldValidator = new SPMobileTextFieldValidator
				{
					FieldControl = this,
					ControlToValidate = TextBoxControl.ID
				};
			}
			return m_fieldValidator;
		}
	}
}
