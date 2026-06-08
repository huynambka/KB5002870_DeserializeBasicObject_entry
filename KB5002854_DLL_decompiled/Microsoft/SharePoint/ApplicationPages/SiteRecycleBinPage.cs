namespace Microsoft.SharePoint.ApplicationPages;

public class SiteRecycleBinPage : RecycleBinPage
{
	protected override bool RequireSiteAdministrator => true;

	public SiteRecycleBinPage()
	{
		m_admin = true;
	}
}
