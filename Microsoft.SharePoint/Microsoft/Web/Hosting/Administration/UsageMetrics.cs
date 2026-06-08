using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Microsoft.Web.Hosting.Administration
{
	// Token: 0x02000D0B RID: 3339
	[CollectionDataContract]
	public class UsageMetrics : List<UsageMetric>
	{
		// Token: 0x06008EAF RID: 36527 RVA: 0x003E2296 File Offset: 0x003E0496
		public UsageMetrics()
		{
		}

		// Token: 0x06008EB0 RID: 36528 RVA: 0x003E229E File Offset: 0x003E049E
		public UsageMetrics(List<UsageMetric> usageMetrics)
			: base(usageMetrics)
		{
		}
	}
}
