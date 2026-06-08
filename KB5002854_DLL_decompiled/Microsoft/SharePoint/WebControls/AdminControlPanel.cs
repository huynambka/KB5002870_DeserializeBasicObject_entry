using System.Web.UI;

namespace Microsoft.SharePoint.WebControls;

public sealed class AdminControlPanel : FeatureLinkSections
{
	private SPAdministrationPermissionsValidator m_PermissionsValidator;

	public AdminControlPanel()
	{
		m_PermissionsValidator = new SPAdministrationPermissionsValidator();
		((FeatureLinkSections)this).AddGroup += ValidateGroup;
		((FeatureLinkSections)this).AddLink += ValidateLink;
	}

	private void ValidateGroup(object sender, AddGroupEventArgs e)
	{
		_ = (AdminControlPanel)sender;
		if (e.CustomActionGroupElement != null && ((Control)(object)e.LinkSection).Visible)
		{
			((Control)(object)e.LinkSection).Visible = m_PermissionsValidator.ValidateCustomActionGroup(e.CustomActionGroupElement);
		}
	}

	private void ValidateLink(object sender, AddLinkEventArgs e)
	{
		_ = (AdminControlPanel)sender;
		if (e.CustomActionElement != null && e.Link.Visible)
		{
			e.Link.Visible = m_PermissionsValidator.ValidateCustomAction(e.CustomActionElement);
		}
	}
}
