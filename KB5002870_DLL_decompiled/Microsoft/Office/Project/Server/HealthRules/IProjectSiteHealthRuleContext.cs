using System;
using Microsoft.Office.Project.Server.DataAccessLayer;

namespace Microsoft.Office.Project.Server.HealthRules;

internal interface IProjectSiteHealthRuleContext
{
	Guid SiteId { get; }

	IProjectServerSqlSession Session { get; }
}
