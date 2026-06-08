using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.SharePoint.Publishing.Internal.WebControls;

internal class SmtControlParameter : ControlParameter
{
	internal SmtControlParameter(string name, string controlid, string propertyname)
		: base(name, controlid, propertyname)
	{
	}

	protected override object Evaluate(HttpContext context, Control control)
	{
		Control control2 = FindControlByWalking(control, base.ControlID);
		if (control2 != null)
		{
			return base.Evaluate(context, control2);
		}
		return null;
	}

	internal static Control FindControlByWalking(Control namingContainer, string id)
	{
		Control control = null;
		ULS.ShipAssertTag(895841648u, ULSCat.msoulscat_CMS_SiteManagement, namingContainer != null, "The namingContainer parameter cannot be null");
		ULS.ShipAssertTag(895841649u, ULSCat.msoulscat_CMS_SiteManagement, !string.IsNullOrEmpty(id), "The id parameter cannot be null or empty");
		do
		{
			if (namingContainer != null)
			{
				control = namingContainer.FindControl(id);
				if (control == null)
				{
					namingContainer = namingContainer.NamingContainer;
				}
			}
		}
		while (control == null && namingContainer != null);
		return control;
	}
}
