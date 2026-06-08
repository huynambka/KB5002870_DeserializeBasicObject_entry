using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.MobileControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.MobileControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPMobileNumberField : SPMobileBaseNumberField
{
	private SPMobileNumberFieldValidator m_FieldValidator;

	protected override SPMobileFieldValidator FieldValidatorControl
	{
		get
		{
			if (m_FieldValidator == null && !ReadOnly && (PageType == PAGETYPE.PAGE_NEWFORM || PageType == PAGETYPE.PAGE_EDITFORM))
			{
				m_FieldValidator = new SPMobileNumberFieldValidator();
				m_FieldValidator.FieldControl = this;
				m_FieldValidator.ControlToValidate = TextBoxControl.ID;
			}
			return m_FieldValidator;
		}
	}

	public override object PostValue
	{
		get
		{
			object obj = Value;
			if (obj != null && NumberField != null && NumberField.ShowAsPercentage)
			{
				double num = Convert.ToDouble(obj, CultureInfo.InvariantCulture);
				obj = num / 100.0;
			}
			return obj;
		}
	}

	private MobileControl AppendPercentSymbol(MobileControl control)
	{
		if (NeedEllipsisRendering || NumberField == null || !NumberField.ShowAsPercentage)
		{
			return control;
		}
		control.BreakAfter = false;
		Label label = new Label();
		label.Text = SPGlobalAdmin.ServerCulture.NumberFormat.PercentSymbol;
		label.BreakAfter = false;
		Panel panel = new Panel();
		panel.Controls.Add(control);
		panel.Controls.Add(label);
		return panel;
	}

	protected override MobileControl CreateControlForNew()
	{
		return AppendPercentSymbol(base.CreateControlForNew());
	}

	protected override MobileControl CreateControlForEdit()
	{
		return AppendPercentSymbol(base.CreateControlForEdit());
	}
}
