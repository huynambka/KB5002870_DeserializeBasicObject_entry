using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Microsoft.Web.Hosting.Administration
{
	// Token: 0x02000CF4 RID: 3316
	[CollectionDataContract(Namespace = "http://schemas.microsoft.com/windowsazure")]
	public class MetricSets : List<MetricSet>
	{
		// Token: 0x06008E2A RID: 36394 RVA: 0x003E1E32 File Offset: 0x003E0032
		public MetricSets()
		{
		}

		// Token: 0x06008E2B RID: 36395 RVA: 0x003E1E3A File Offset: 0x003E003A
		public MetricSets(List<MetricSet> metricSets)
			: base(metricSets)
		{
		}
	}
}
