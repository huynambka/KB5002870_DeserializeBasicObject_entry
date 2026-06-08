namespace Microsoft.Office.Project.Server.HealthRules;

public enum ProjectSiteHealthRuleName
{
	All,
	ProjectBICenterExistenceHealthRule,
	QueueJobs,
	QueueMissingTriggers,
	QueueStaleServerGroups,
	ProjectWorkspacesExistenceHealthRule,
	ProjectInstanceSiteIdSavedHealthRule,
	ProjectRDBUserViewsRepairableHealthRule
}
