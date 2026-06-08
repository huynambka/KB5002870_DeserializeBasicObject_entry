using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Microsoft.Web.Hosting.Administration
{
	// Token: 0x02000CEF RID: 3311
	[DataContract(Namespace = "http://schemas.microsoft.com/windowsazure")]
	public class MetricDefinition
	{
		// Token: 0x17002A7B RID: 10875
		// (get) Token: 0x06008E00 RID: 36352 RVA: 0x003E1C5A File Offset: 0x003DFE5A
		// (set) Token: 0x06008E01 RID: 36353 RVA: 0x003E1C62 File Offset: 0x003DFE62
		[DataMember]
		public string Name { get; set; }

		// Token: 0x17002A7C RID: 10876
		// (get) Token: 0x06008E02 RID: 36354 RVA: 0x003E1C6B File Offset: 0x003DFE6B
		// (set) Token: 0x06008E03 RID: 36355 RVA: 0x003E1C73 File Offset: 0x003DFE73
		[DataMember]
		public string Unit { get; set; }

		// Token: 0x17002A7D RID: 10877
		// (get) Token: 0x06008E04 RID: 36356 RVA: 0x003E1C7C File Offset: 0x003DFE7C
		// (set) Token: 0x06008E05 RID: 36357 RVA: 0x003E1C84 File Offset: 0x003DFE84
		[DataMember]
		public List<MetricAvailabilily> MetricAvailabilities { get; set; }

		// Token: 0x06008E06 RID: 36358 RVA: 0x003E1C8D File Offset: 0x003DFE8D
		public MetricDefinition()
		{
			this.MetricAvailabilities = new List<MetricAvailabilily>();
		}

		// Token: 0x06008E07 RID: 36359 RVA: 0x003E1CA0 File Offset: 0x003DFEA0
		public MetricDefinition(string name, string unit)
			: this()
		{
			this.Name = name;
			this.Unit = unit;
		}
	}
}
