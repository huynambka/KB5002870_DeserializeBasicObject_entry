using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration.Health;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public abstract class SPHealthAnalysisRule
{
	internal string ExceptionText { get; set; }

	public abstract string Summary { get; }

	public abstract string Explanation { get; }

	public abstract string Remedy { get; }

	public abstract SPHealthCheckErrorLevel ErrorLevel { get; }

	public abstract SPHealthCategory Category { get; }

	public virtual string CustomCategory { get; set; }

	public virtual SPHealthAnalysisRuleAutomaticExecutionParameters AutomaticExecutionParameters => null;

	public virtual Version Version => new Version(1, 0);

	public virtual long KnowledgeBaseArticleId => 0L;

	public virtual bool Enabled => true;

	public abstract SPHealthCheckStatus Check();
}
