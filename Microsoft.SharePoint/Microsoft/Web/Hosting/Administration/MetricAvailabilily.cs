using System;
using System.Runtime.Serialization;

namespace Microsoft.Web.Hosting.Administration
{
	// Token: 0x02000CF0 RID: 3312
	[DataContract(Namespace = "http://schemas.microsoft.com/windowsazure")]
	public class MetricAvailabilily
	{
		// Token: 0x17002A7E RID: 10878
		// (get) Token: 0x06008E08 RID: 36360 RVA: 0x003E1CB6 File Offset: 0x003DFEB6
		// (set) Token: 0x06008E09 RID: 36361 RVA: 0x003E1CBE File Offset: 0x003DFEBE
		[DataMember]
		public TimeSpan TimeGrain { get; set; }

		// Token: 0x17002A7F RID: 10879
		// (get) Token: 0x06008E0A RID: 36362 RVA: 0x003E1CC7 File Offset: 0x003DFEC7
		// (set) Token: 0x06008E0B RID: 36363 RVA: 0x003E1CCF File Offset: 0x003DFECF
		[DataMember]
		public TimeSpan Retention { get; set; }

		// Token: 0x06008E0C RID: 36364 RVA: 0x003E1CD8 File Offset: 0x003DFED8
		public MetricAvailabilily()
		{
		}

		// Token: 0x06008E0D RID: 36365 RVA: 0x003E1CE0 File Offset: 0x003DFEE0
		public MetricAvailabilily(TimeSpan timeGrain, TimeSpan retention)
		{
			this.TimeGrain = timeGrain;
			this.Retention = retention;
		}
	}
}
