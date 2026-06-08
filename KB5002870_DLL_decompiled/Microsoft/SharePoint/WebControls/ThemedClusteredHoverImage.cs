using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class ThemedClusteredHoverImage : ClusteredHyperlink
{
	public virtual int HoverOffsetX
	{
		get
		{
			object obj = ViewState["HoverOffsetX"];
			if (obj == null)
			{
				return 0;
			}
			return (int)obj;
		}
		set
		{
			ViewState["HoverOffsetX"] = value;
		}
	}

	public virtual int HoverOffsetY
	{
		get
		{
			object obj = ViewState["HoverOffsetY"];
			if (obj == null)
			{
				return 0;
			}
			return (int)obj;
		}
		set
		{
			ViewState["HoverOffsetY"] = value;
		}
	}

	protected override bool UseImportant => false;

	protected override void AddAttributesToRender(HtmlTextWriter writer)
	{
		string format = "this.firstChild.style.left='-{0}px'; this.firstChild.style.top='-{1}px';";
		string format2 = "this.firstChild.style.left='-{0}px'; this.firstChild.style.top='-{1}px';";
		if (base.TouchMode)
		{
			format = "this.firstChild.firstChild.firstChild.style.left='-{0}px'; this.firstChild.firstChild.firstChild.style.top='-{1}px';";
			format2 = "this.firstChild.firstChild.firstChild.style.left='-{0}px'; this.firstChild.firstChild.firstChild.style.top='-{1}px';";
		}
		writer.AddAttribute("onmouseover", string.Format(CultureInfo.InvariantCulture, format, new object[2] { HoverOffsetX, HoverOffsetY }));
		writer.AddAttribute("onmouseout", string.Format(CultureInfo.InvariantCulture, format2, new object[2] { OffsetX, OffsetY }));
		base.AddAttributesToRender(writer);
	}
}
