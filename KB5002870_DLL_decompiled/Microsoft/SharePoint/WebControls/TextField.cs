using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class TextField : BaseTextField
{
	protected override string DefaultTemplateName => "TextField";

	public override string CssClass
	{
		get
		{
			if (base.CssClass != null)
			{
				if (base.CssClass.IndexOf("ms-spellcheck-true") != -1)
				{
					return base.CssClass;
				}
				return base.CssClass + " ms-spellcheck-true";
			}
			return "ms-spellcheck-true";
		}
		set
		{
			base.CssClass = value;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void CreateChildControls()
	{
		if (base.IsFieldValueCached)
		{
			base.CreateChildControls();
			return;
		}
		SPFieldText sPFieldText = (SPFieldText)Field;
		if (sPFieldText == null)
		{
			return;
		}
		base.CreateChildControls();
		if (base.ControlMode != SPControlMode.Display)
		{
			textBox.MaxLength = sPFieldText.MaxLength;
			if (!string.IsNullOrEmpty(sPFieldText.Direction) && !sPFieldText.Direction.Equals("none", StringComparison.OrdinalIgnoreCase))
			{
				textBox.Attributes["dir"] = SPHttpUtility.HtmlEncode(sPFieldText.Direction);
			}
		}
	}
}
