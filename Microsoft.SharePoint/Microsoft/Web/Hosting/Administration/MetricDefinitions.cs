using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Microsoft.Web.Hosting.Administration
{
	// Token: 0x02000CF1 RID: 3313
	[CollectionDataContract(Namespace = "http://schemas.microsoft.com/windowsazure")]
	public class MetricDefinitions : List<MetricDefinition>
	{
		// Token: 0x06008E0E RID: 36366 RVA: 0x003E1CF6 File Offset: 0x003DFEF6
		public MetricDefinitions()
		{
		}

		// Token: 0x06008E0F RID: 36367 RVA: 0x003E1CFE File Offset: 0x003DFEFE
		public MetricDefinitions(List<MetricDefinition> metricDefinitions)
			: base(metricDefinitions)
		{
		}
	}
}
