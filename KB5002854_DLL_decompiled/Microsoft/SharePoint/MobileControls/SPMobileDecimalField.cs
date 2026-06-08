using System;
using System.Globalization;
using System.Security.Permissions;
using System.Threading;
using System.Web;
using System.Web.UI.MobileControls;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.MobileControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal class SPMobileDecimalField : SPMobileBaseTextField
{
	private SPMobileDecimalFieldValidator m_FieldValidator;

	public override object Value
	{
		get
		{
			if (!string.IsNullOrEmpty(Text))
			{
				try
				{
					return decimal.Parse(Text, NumberStyles.Any, Thread.CurrentThread.CurrentCulture);
				}
				catch (FormatException)
				{
					FieldValidatorControl.ErrorMessage = SPResource.GetString("NumberIncorrectFormat");
				}
				catch (OverflowException)
				{
					FieldValidatorControl.ErrorMessage = SPResource.GetString("NumberFieldValueOverflow");
				}
			}
			return null;
		}
	}

	protected override string TextLengthLimitKey => "mobile_singlelinetextfieldtextlimit";

	protected override SPMobileFieldValidator FieldValidatorControl
	{
		get
		{
			if (m_FieldValidator == null && !ReadOnly && (PageType == PAGETYPE.PAGE_NEWFORM || PageType == PAGETYPE.PAGE_EDITFORM))
			{
				m_FieldValidator = new SPMobileDecimalFieldValidator();
				m_FieldValidator.FieldControl = this;
				m_FieldValidator.ControlToValidate = TextBoxControl.ID;
			}
			return m_FieldValidator;
		}
	}

	protected override TextBox TextBoxControl
	{
		get
		{
			if (Field is SPFieldDecimal sPFieldDecimal)
			{
				base.TextBoxControl.MaxLength = sPFieldDecimal.MaxLength;
			}
			return base.TextBoxControl;
		}
	}
}
