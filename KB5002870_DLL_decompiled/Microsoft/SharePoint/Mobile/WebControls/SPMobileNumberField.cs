using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Mobile.Controls;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Mobile.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPMobileNumberField : SPMobileBaseNumberField
{
	private SPMobileNumberFieldValidator m_FieldValidator;

	protected override SPMobileFieldValidator FieldValidatorControl
	{
		get
		{
			if (m_FieldValidator == null && !SPReadOnly && (PageType == PAGETYPE.PAGE_NEWFORM || PageType == PAGETYPE.PAGE_EDITFORM))
			{
				m_FieldValidator = new SPMobileNumberFieldValidator();
				m_FieldValidator.FieldControl = this;
				m_FieldValidator.ControlToValidate = TextBoxControl.ID;
				m_FieldValidator.CssClass = "mb-form-field-validate";
				m_FieldValidator.Attributes.Add("style", "font-size:12px; color:red;");
				m_FieldValidator.Display = ValidatorDisplay.Dynamic;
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

	private Control AppendPercentSymbol(Control control)
	{
		if (NeedEllipsisRendering || NumberField == null || !NumberField.ShowAsPercentage)
		{
			return control;
		}
		Microsoft.SharePoint.Mobile.Controls.Label label = new Microsoft.SharePoint.Mobile.Controls.Label();
		label.Text = SPGlobalAdmin.ServerCulture.NumberFormat.PercentSymbol;
		label.BreakAfter = false;
		SPMobileControlContainer sPMobileControlContainer = new SPMobileControlContainer();
		sPMobileControlContainer.Controls.Add(control);
		sPMobileControlContainer.Controls.Add(label);
		return sPMobileControlContainer;
	}

	protected override Control CreateControlForNew()
	{
		return AppendPercentSymbol(base.CreateControlForNew());
	}

	protected override Control CreateControlForEdit()
	{
		return AppendPercentSymbol(base.CreateControlForEdit());
	}
}
