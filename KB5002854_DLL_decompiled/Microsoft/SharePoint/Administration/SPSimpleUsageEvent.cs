using System.Collections.Generic;

namespace Microsoft.SharePoint.Administration;

public class SPSimpleUsageEvent
{
	internal static readonly HashSet<string> OnPremEvents = new HashSet<string> { "UserEngagement", "RUMUsage", "SPUnifiedAuditEntry", "SPSecuredUnifiedAuditEntry", "PolicyDefinitionLog", "PolicyRuleDefinitionLog", "PolicyBindingDefinitionLog" };

	public virtual void WriteLog()
	{
	}
}
