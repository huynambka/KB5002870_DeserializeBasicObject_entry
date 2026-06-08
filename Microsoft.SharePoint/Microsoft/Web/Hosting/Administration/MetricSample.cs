using System;
using System.Runtime.Serialization;

namespace Microsoft.Web.Hosting.Administration
{
	// Token: 0x02000CF3 RID: 3315
	[DataContract(Namespace = "http://schemas.microsoft.com/windowsazure")]
	public class MetricSample
	{
		// Token: 0x17002A86 RID: 10886
		// (get) Token: 0x06008E1E RID: 36382 RVA: 0x003E1DAD File Offset: 0x003DFFAD
		// (set) Token: 0x06008E1F RID: 36383 RVA: 0x003E1DB5 File Offset: 0x003DFFB5
		[DataMember]
		public DateTime TimeCreated { get; set; }

		// Token: 0x17002A87 RID: 10887
		// (get) Token: 0x06008E20 RID: 36384 RVA: 0x003E1DBE File Offset: 0x003DFFBE
		// (set) Token: 0x06008E21 RID: 36385 RVA: 0x003E1DC6 File Offset: 0x003DFFC6
		[DataMember]
		public long? Total { get; set; }

		// Token: 0x17002A88 RID: 10888
		// (get) Token: 0x06008E22 RID: 36386 RVA: 0x003E1DCF File Offset: 0x003DFFCF
		// (set) Token: 0x06008E23 RID: 36387 RVA: 0x003E1DD7 File Offset: 0x003DFFD7
		[DataMember]
		public long? Minimum { get; set; }

		// Token: 0x17002A89 RID: 10889
		// (get) Token: 0x06008E24 RID: 36388 RVA: 0x003E1DE0 File Offset: 0x003DFFE0
		// (set) Token: 0x06008E25 RID: 36389 RVA: 0x003E1DE8 File Offset: 0x003DFFE8
		[DataMember]
		public long? Maximum { get; set; }

		// Token: 0x17002A8A RID: 10890
		// (get) Token: 0x06008E26 RID: 36390 RVA: 0x003E1DF1 File Offset: 0x003DFFF1
		// (set) Token: 0x06008E27 RID: 36391 RVA: 0x003E1DF9 File Offset: 0x003DFFF9
		[DataMember]
		public long? Count { get; set; }

		// Token: 0x06008E28 RID: 36392 RVA: 0x003E1E02 File Offset: 0x003E0002
		public MetricSample()
		{
		}

		// Token: 0x06008E29 RID: 36393 RVA: 0x003E1E0A File Offset: 0x003E000A
		public MetricSample(long total, DateTime timeCreated)
		{
			this.Total = new long?(total);
			this.TimeCreated = timeCreated;
			this.Count = new long?(1L);
		}
	}
}
