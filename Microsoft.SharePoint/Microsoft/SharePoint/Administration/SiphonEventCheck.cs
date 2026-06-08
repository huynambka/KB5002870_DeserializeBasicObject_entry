using System;
using Cil;
using Cil.Events.Internal;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000C35 RID: 3125
	internal sealed class SiphonEventCheck : IMetricEvent
	{
		// Token: 0x0600862C RID: 34348 RVA: 0x003BB268 File Offset: 0x003B9468
		public SiphonEventCheck(bool result, bool nonAudit = false, int count = 1)
		{
			this.Result = result;
			this.NonAudit = nonAudit;
			this.Count = count;
		}

		// Token: 0x170027E8 RID: 10216
		// (get) Token: 0x0600862D RID: 34349 RVA: 0x003BB285 File Offset: 0x003B9485
		// (set) Token: 0x0600862E RID: 34350 RVA: 0x003BB28D File Offset: 0x003B948D
		[LoggingField(LogProperty = true, FieldType = FieldType.Dimension)]
		public bool Result { get; set; }

		// Token: 0x170027E9 RID: 10217
		// (get) Token: 0x0600862F RID: 34351 RVA: 0x003BB296 File Offset: 0x003B9496
		// (set) Token: 0x06008630 RID: 34352 RVA: 0x003BB29E File Offset: 0x003B949E
		[LoggingField(LogProperty = true, FieldType = FieldType.Dimension)]
		public bool NonAudit { get; set; }

		// Token: 0x170027EA RID: 10218
		// (get) Token: 0x06008631 RID: 34353 RVA: 0x003BB2A7 File Offset: 0x003B94A7
		// (set) Token: 0x06008632 RID: 34354 RVA: 0x003BB2AF File Offset: 0x003B94AF
		[LoggingField(LogProperty = true, FieldType = FieldType.Metric)]
		public int Count { get; set; }
	}
}
