using System;
using Microsoft.Office.Project.Server.Administration;
using Microsoft.Office.Project.Server.DataAccessLayer;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Project.Server.HealthRules;

internal class ProjectSiteHealthRuleContext : IProjectSiteHealthRuleContext
{
	private ProjectInstance _projectInstance;

	private readonly Lazy<IProjectServerSqlSession> _sessionWithoutSiteAffinity;

	public Guid SiteId => _projectInstance.SiteId;

	public IProjectServerSqlSession Session => _sessionWithoutSiteAffinity.Value;

	public static ProjectSiteHealthRuleContext GetInstance(ProjectInstance projectInstance)
	{
		return new ProjectSiteHealthRuleContext(projectInstance);
	}

	protected ProjectSiteHealthRuleContext(ProjectInstance projectInstance)
	{
		if (projectInstance == null)
		{
			throw new ArgumentNullException("projectInstance");
		}
		_sessionWithoutSiteAffinity = new Lazy<IProjectServerSqlSession>(InstantiateDatabaseSession);
		_projectInstance = projectInstance;
	}

	private IProjectServerSqlSession InstantiateDatabaseSession()
	{
		try
		{
			return SqlSessionManager.GetSessionWithoutSiteAffinity(_projectInstance.ProjectServiceDatabase, DatabaseAccessLevel.Admin);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(3213387u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.Medium, "[ProjectSiteHealthRule] Exception encountered when trying to instantiate the SqlSession object for Project database ({0}): {1}", ((SPPersistedObject)_projectInstance.ProjectServiceDatabase.SPDatabase).Name, ex);
			throw;
		}
	}
}
