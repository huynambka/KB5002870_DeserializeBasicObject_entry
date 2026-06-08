using System;
using System.Security.Permissions;
using System.Web.UI;

namespace Microsoft.SharePoint.ApplicationPages;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class ProxyPage : Page
{
	private string m_master;

	public string DynamicMasterPageFile
	{
		get
		{
			return m_master;
		}
		set
		{
			m_master = value;
		}
	}

	protected override void OnLoad(EventArgs e)
	{
		((SPSecurableObject)SPContext.Current.Web).CheckPermissions((SPBasePermissions)4096);
		Page.Response.Expires = -1;
		base.OnLoad(e);
	}
}
