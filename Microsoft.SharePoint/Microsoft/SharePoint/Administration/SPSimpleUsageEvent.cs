using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x0200002C RID: 44
	public class SPSimpleUsageEvent
	{
		// Token: 0x06000293 RID: 659 RVA: 0x00073406 File Offset: 0x00071606
		public virtual void WriteLog()
		{
		}

		// Token: 0x04000069 RID: 105
		internal static readonly HashSet<string> OnPremEvents = new HashSet<string> { "UserEngagement", "RUMUsage", "SPUnifiedAuditEntry", "SPSecuredUnifiedAuditEntry", "PolicyDefinitionLog", "PolicyRuleDefinitionLog", "PolicyBindingDefinitionLog" };
	}
}
