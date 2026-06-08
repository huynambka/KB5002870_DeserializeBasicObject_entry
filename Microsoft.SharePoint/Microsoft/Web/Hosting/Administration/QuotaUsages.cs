using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Microsoft.Web.Hosting.Administration
{
	// Token: 0x02000CFF RID: 3327
	[CollectionDataContract]
	public class QuotaUsages : List<QuotaUsage>
	{
		// Token: 0x06008E5C RID: 36444 RVA: 0x003E1FD8 File Offset: 0x003E01D8
		public QuotaUsages()
		{
		}

		// Token: 0x06008E5D RID: 36445 RVA: 0x003E1FE0 File Offset: 0x003E01E0
		public QuotaUsages(List<QuotaUsage> quotaUsages)
			: base(quotaUsages)
		{
		}
	}
}
