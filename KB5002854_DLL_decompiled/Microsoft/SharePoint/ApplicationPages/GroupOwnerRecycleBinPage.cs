namespace Microsoft.SharePoint.ApplicationPages;

public class GroupOwnerRecycleBinPage : RecycleBinPage
{
	protected override bool RequireSiteAdministrator => true;

	public GroupOwnerRecycleBinPage()
	{
		pageName = "GroupOwnerRecycleBin";
		m_group = true;
		m_admin = true;
	}
}
