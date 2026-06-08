using System.Collections.Generic;

namespace Microsoft.Office.Project.Server.Library.Slapi;

public class SPSimpleUsageEvent
{
	internal static readonly HashSet<string> OnPremEvents = new HashSet<string> { "UserEngagement", "RUMUsage", "SPUnifiedAuditEntry", "SPSecuredUnifiedAuditEntry", "PolicyDefinitionLog", "PolicyRuleDefinitionLog", "PolicyBindingDefinitionLog" };

	public virtual void WriteLog()
	{
	}
}
