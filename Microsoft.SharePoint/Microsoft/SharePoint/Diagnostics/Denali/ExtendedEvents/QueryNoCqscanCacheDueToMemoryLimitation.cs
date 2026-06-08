using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x020029ED RID: 10733
	internal sealed class QueryNoCqscanCacheDueToMemoryLimitation : SqlDenaliExtendedEvent
	{
		// Token: 0x170080EC RID: 33004
		// (get) Token: 0x06019D98 RID: 105880 RVA: 0x0093DE25 File Offset: 0x0093C025
		// (set) Token: 0x06019D99 RID: 105881 RVA: 0x0093DE2D File Offset: 0x0093C02D
		public uint CacheThresholdKb { get; set; }

		// Token: 0x170080ED RID: 33005
		// (get) Token: 0x06019D9A RID: 105882 RVA: 0x0093DE36 File Offset: 0x0093C036
		// (set) Token: 0x06019D9B RID: 105883 RVA: 0x0093DE3E File Offset: 0x0093C03E
		public ulong RequestedMemoryKb { get; set; }

		// Token: 0x170080EE RID: 33006
		// (get) Token: 0x06019D9C RID: 105884 RVA: 0x0093DE47 File Offset: 0x0093C047
		public override string EventName
		{
			get
			{
				return "sqlserver.query_no_cqscan_cache_due_to_memory_limitation";
			}
		}

		// Token: 0x06019D9D RID: 105885 RVA: 0x0093DE50 File Offset: 0x0093C050
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.CacheThresholdKb = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.RequestedMemoryKb = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			default:
				return;
			}
		}
	}
}
