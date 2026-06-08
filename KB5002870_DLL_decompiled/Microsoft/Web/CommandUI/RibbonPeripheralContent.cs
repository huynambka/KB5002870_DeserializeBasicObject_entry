using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Microsoft.Web.CommandUI;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[ParseChildren(ChildrenAsProperties = false)]
public class RibbonPeripheralContent : WebControl
{
	private string _location;

	public string Location
	{
		get
		{
			return _location;
		}
		set
		{
			switch (value)
			{
			case "TabRowLeft":
			case "TabRowInline":
			case "TabRowRight":
			case "QATRowLeft":
			case "QATRowCenter":
			case "QATRowRight":
				_location = value;
				break;
			default:
				throw new ArgumentException("Invalid location identifier", "value");
			}
		}
	}

	protected override void Render(HtmlTextWriter writer)
	{
		foreach (Control control in Controls)
		{
			control.RenderControl(writer);
		}
	}
}
