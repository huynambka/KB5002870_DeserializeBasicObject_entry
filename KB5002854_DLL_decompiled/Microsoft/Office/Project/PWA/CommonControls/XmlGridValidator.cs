using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Project.PWA.CommonControls;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class XmlGridValidator : BaseValidator
{
	private XmlGrid control;

	private bool _bShowCellErrors;

	public bool ShowCellErrors
	{
		get
		{
			return _bShowCellErrors;
		}
		set
		{
			_bShowCellErrors = value;
		}
	}

	public XmlGridValidator()
	{
		_bShowCellErrors = true;
		base.ErrorMessage = PJUtility.GetLocalizedString("WEBCONTROLS_XMLGRIDVALIDATOR_ERRORS_TEXT");
	}

	protected override void OnInit(EventArgs e)
	{
		base.OnInit(e);
		control = NamingContainer.FindControl(base.ControlToValidate) as XmlGrid;
		if (_bShowCellErrors)
		{
			string script = $"{base.ControlToValidate}.AttachEvent(XmlGrid.ClientEvents.OnInvalidCellValue, function(event) {{ {ClientID}.innerHTML = event.getAttribute('Message'); }});";
			Page.ClientScript.RegisterStartupScript(typeof(Page), ClientID, script, addScriptTags: true);
		}
	}

	protected override bool EvaluateIsValid()
	{
		return !control.HasErrors;
	}

	protected override bool ControlPropertiesValid()
	{
		if (control == null)
		{
			throw new Exception("XmlGridValidator control can only be used to validate XmlGrid controls.");
		}
		return true;
	}
}
