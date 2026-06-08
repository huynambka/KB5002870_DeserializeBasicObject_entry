using System;
using System.Runtime.Remoting.Messaging;

namespace Microsoft.SharePoint.UserCode
{
	// Token: 0x02001F4A RID: 8010
	[Serializable]
	internal class SPUserCodeCorrelationIdContext : ILogicalThreadAffinative
	{
		// Token: 0x17005F96 RID: 24470
		// (get) Token: 0x06013D12 RID: 81170 RVA: 0x007AEFCD File Offset: 0x007AD1CD
		// (set) Token: 0x06013D13 RID: 81171 RVA: 0x007AEFD5 File Offset: 0x007AD1D5
		internal Guid CorrelationId
		{
			get
			{
				return this.m_correlationId;
			}
			set
			{
				this.m_correlationId = value;
			}
		}

		// Token: 0x06013D14 RID: 81172 RVA: 0x007AEFDE File Offset: 0x007AD1DE
		internal SPUserCodeCorrelationIdContext(Guid correlationId)
		{
			this.m_correlationId = correlationId;
		}

		// Token: 0x0400CF6A RID: 53098
		internal const string UserCodeCorrelationIdContextKey = "SP_USERCODE_CORRELATIONID_CONTEXT_ID";

		// Token: 0x0400CF6B RID: 53099
		private Guid m_correlationId = Guid.Empty;
	}
}
