using Microsoft.SharePoint.Administration.Backup;

namespace Microsoft.SharePoint.Deployment;

internal class DeploymentStreamingContext
{
	private DataFileManager m_fileManager;

	private ObjectManager m_objectManager;

	private ViewFormsList m_viewFormsList;

	private int m_defaultUserId;

	private bool m_isSiteAdmin;

	private bool m_isSiteAdminOrAuditor;

	private bool m_hasAddAndCustomizePagesPermission;

	internal SPSite Site => m_objectManager.Site;

	internal ViewFormsList ViewForms => m_viewFormsList;

	internal DataFileManager FileManager => m_fileManager;

	internal ObjectManager ObjectManager => m_objectManager;

	internal int CurrentUserId => m_defaultUserId;

	internal bool IsCurrentUserSiteAdmin => m_isSiteAdmin;

	internal bool IsCurrentUserSiteAdminOrAuditor => m_isSiteAdminOrAuditor;

	internal bool HasAddAndCustomizePagesPermission => m_hasAddAndCustomizePagesPermission;

	public DeploymentStreamingContext()
	{
	}

	public DeploymentStreamingContext(ObjectManager objectManager, DataFileManager fileManager, ViewFormsList viewForms)
	{
		m_fileManager = fileManager;
		m_objectManager = objectManager;
		m_viewFormsList = viewForms;
		using SPSite sPSite = new SPSite(Site.ID);
		if (sPSite.RootWeb.CurrentUser == null)
		{
			throw new SPException(SPResource.GetString("UserCouldNotBeFound", SPBackupRestore.GetRequestedBy()));
		}
		m_defaultUserId = sPSite.RootWeb.CurrentUser.ID;
		m_isSiteAdmin = sPSite.RootWeb.CurrentUser.IsSiteAdmin;
		m_isSiteAdminOrAuditor = sPSite.RootWeb.CurrentUser.IsSiteAdmin || sPSite.RootWeb.CurrentUser.IsSiteAuditor;
		m_hasAddAndCustomizePagesPermission = sPSite.RootWeb.DoesUserHavePermissions(SPBasePermissions.AddAndCustomizePages);
	}
}
