using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Microsoft.Web.Hosting.Administration
{
	// Token: 0x02000CF2 RID: 3314
	[DataContract(Namespace = "http://schemas.microsoft.com/windowsazure")]
	public class MetricSet
	{
		// Token: 0x17002A80 RID: 10880
		// (get) Token: 0x06008E10 RID: 36368 RVA: 0x003E1D07 File Offset: 0x003DFF07
		// (set) Token: 0x06008E11 RID: 36369 RVA: 0x003E1D0F File Offset: 0x003DFF0F
		[DataMember]
		public string Name { get; set; }

		// Token: 0x17002A81 RID: 10881
		// (get) Token: 0x06008E12 RID: 36370 RVA: 0x003E1D18 File Offset: 0x003DFF18
		// (set) Token: 0x06008E13 RID: 36371 RVA: 0x003E1D20 File Offset: 0x003DFF20
		[DataMember]
		public string Unit { get; set; }

		// Token: 0x17002A82 RID: 10882
		// (get) Token: 0x06008E14 RID: 36372 RVA: 0x003E1D29 File Offset: 0x003DFF29
		// (set) Token: 0x06008E15 RID: 36373 RVA: 0x003E1D31 File Offset: 0x003DFF31
		[DataMember]
		public DateTime StartTime { get; set; }

		// Token: 0x17002A83 RID: 10883
		// (get) Token: 0x06008E16 RID: 36374 RVA: 0x003E1D3A File Offset: 0x003DFF3A
		// (set) Token: 0x06008E17 RID: 36375 RVA: 0x003E1D42 File Offset: 0x003DFF42
		[DataMember]
		public DateTime EndTime { get; set; }

		// Token: 0x17002A84 RID: 10884
		// (get) Token: 0x06008E18 RID: 36376 RVA: 0x003E1D4B File Offset: 0x003DFF4B
		// (set) Token: 0x06008E19 RID: 36377 RVA: 0x003E1D53 File Offset: 0x003DFF53
		[DataMember]
		public TimeSpan TimeGrain { get; set; }

		// Token: 0x17002A85 RID: 10885
		// (get) Token: 0x06008E1A RID: 36378 RVA: 0x003E1D5C File Offset: 0x003DFF5C
		// (set) Token: 0x06008E1B RID: 36379 RVA: 0x003E1D64 File Offset: 0x003DFF64
		[DataMember]
		public List<MetricSample> Values { get; set; }

		// Token: 0x06008E1C RID: 36380 RVA: 0x003E1D6D File Offset: 0x003DFF6D
		public MetricSet()
		{
			this.Values = new List<MetricSample>();
		}

		// Token: 0x06008E1D RID: 36381 RVA: 0x003E1D80 File Offset: 0x003DFF80
		public MetricSet(string name, string units, DateTime startTime, DateTime endTime, TimeSpan timeGrain)
			: this()
		{
			this.Name = name;
			this.Unit = units;
			this.StartTime = startTime;
			this.EndTime = endTime;
			this.TimeGrain = timeGrain;
		}
	}
}
