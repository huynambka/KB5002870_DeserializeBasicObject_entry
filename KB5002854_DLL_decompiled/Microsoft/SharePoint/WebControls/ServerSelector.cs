using System.Globalization;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class ServerSelector : PersistedObjectContextSelector<SPServer>
{
	private bool m_DefaultSelectionIsAll;

	internal bool DefaultSelectionIsAll
	{
		get
		{
			return m_DefaultSelectionIsAll;
		}
		set
		{
			m_DefaultSelectionIsAll = value;
		}
	}

	protected override string NavigateUrl => "/_admin/SelectServer.aspx";

	protected override string TypeName => SPResource.GetString("ServerTypeName");

	protected override string Key => "ServerId";

	public ServerSelector()
	{
		base.DialogHeight = uint.Parse(SPResource.GetString("SiteSelectorHeight"), NumberFormatInfo.InvariantInfo);
		base.DialogWidth = uint.Parse(SPResource.GetString("SiteSelectorWidth"), NumberFormatInfo.InvariantInfo);
	}

	protected override string DefaultSelectionId()
	{
		if (DefaultSelectionIsAll)
		{
			return string.Empty;
		}
		SPServer local = SPServer.Local;
		if (local == null)
		{
			return null;
		}
		return local.Id.ToString();
	}
}
