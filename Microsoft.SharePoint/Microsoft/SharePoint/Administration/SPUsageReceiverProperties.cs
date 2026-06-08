using System;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000C2E RID: 3118
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPUsageReceiverProperties
	{
		// Token: 0x060085F0 RID: 34288 RVA: 0x003BA57C File Offset: 0x003B877C
		internal SPUsageReceiverProperties(SPUsageDefinition usageDefinition, IEnumerator<SPUsageEntry> usageEntries)
		{
			if (usageDefinition == null)
			{
				throw new ArgumentNullException("usageDefinition");
			}
			this.m_UsageDefinition = usageDefinition;
			this.m_UsageEntries = usageEntries;
		}

		// Token: 0x170027D1 RID: 10193
		// (get) Token: 0x060085F1 RID: 34289 RVA: 0x003BA5A6 File Offset: 0x003B87A6
		public SPUsageDefinition UsageDefinition
		{
			get
			{
				return this.m_UsageDefinition;
			}
		}

		// Token: 0x170027D2 RID: 10194
		// (get) Token: 0x060085F2 RID: 34290 RVA: 0x003BA5AE File Offset: 0x003B87AE
		public IEnumerator<SPUsageEntry> UsageEntries
		{
			get
			{
				return this.m_UsageEntries;
			}
		}

		// Token: 0x04004B64 RID: 19300
		private SPUsageDefinition m_UsageDefinition;

		// Token: 0x04004B65 RID: 19301
		private IEnumerator<SPUsageEntry> m_UsageEntries;
	}
}
