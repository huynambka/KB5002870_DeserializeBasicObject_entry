using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class RatingCountFieldControl : BaseFieldControl
{
	public override object Value
	{
		get
		{
			((Control)(object)this).EnsureChildControls();
			return ((BaseFieldControl)this).ItemFieldValue;
		}
		set
		{
			((Control)(object)this).EnsureChildControls();
			((BaseFieldControl)this).ItemFieldValue = value;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override void RenderControl(HtmlTextWriter output)
	{
		InternalRender(output);
	}

	private void InternalRender(HtmlTextWriter output)
	{
		if (output != null)
		{
			double num = ((((BaseFieldControl)this).ItemFieldValue != null) ? ((double)((BaseFieldControl)this).ItemFieldValue) : 0.0);
			string value = Convert.ToString(num, CultureInfo.CurrentCulture);
			output.Write(value);
		}
	}
}
