using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Mobile.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPMobileFieldValidator : BaseValidator, IValidator
{
	private SPMobileBaseFieldControl m_FieldControl;

	public virtual SPMobileBaseFieldControl FieldControl
	{
		get
		{
			return m_FieldControl;
		}
		set
		{
			m_FieldControl = value;
		}
	}

	protected virtual SPField Field => FieldControl.Field;

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override bool EvaluateIsValid()
	{
		return true;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public new virtual void Validate()
	{
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(EventArgs e)
	{
		base.ErrorMessage = SPHttpUtility.HtmlEncode(base.ErrorMessage);
		base.OnPreRender(e);
	}
}
