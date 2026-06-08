using System.Security.Permissions;
using System.Web;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class ListMenu : System.Web.UI.WebControls.Menu
{
	private string m_strSelectedCssClass = string.Empty;

	public string SelectedCssClass
	{
		get
		{
			return m_strSelectedCssClass;
		}
		set
		{
			m_strSelectedCssClass = value;
		}
	}

	public string TextDirection { get; set; }
}
