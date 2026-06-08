using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class ThemedForegroundImage : Image
{
	private bool m_imageUrlIsThemed;

	public string ThemeKey
	{
		get
		{
			object obj = ViewState["ThemeKey"];
			return obj as string;
		}
		set
		{
			ViewState["ThemeKey"] = value;
		}
	}

	public override string ImageUrl
	{
		get
		{
			return base.ImageUrl;
		}
		set
		{
			m_imageUrlIsThemed = false;
			base.ImageUrl = value;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void Render(HtmlTextWriter output)
	{
		if (!m_imageUrlIsThemed)
		{
			base.ImageUrl = SPUtility.GetThemedImageUrl(base.ImageUrl, ThemeKey);
			m_imageUrlIsThemed = true;
		}
		base.Render(output);
	}
}
