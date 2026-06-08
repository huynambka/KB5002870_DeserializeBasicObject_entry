using System;
using Microsoft.SharePoint.Utilities.SequenceNumbers;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x02002087 RID: 8327
	internal class SPNonAuditSequenceNumberAgent : SPSequenceNumberAgent
	{
		// Token: 0x06014786 RID: 83846 RVA: 0x007ED382 File Offset: 0x007EB582
		private SPNonAuditSequenceNumberAgent()
			: base("SPNonAudit")
		{
		}

		// Token: 0x0400D611 RID: 54801
		private const string AgentName = "SPNonAudit";

		// Token: 0x0400D612 RID: 54802
		internal static readonly SPNonAuditSequenceNumberAgent LocalAgent = new SPNonAuditSequenceNumberAgent();
	}
}
