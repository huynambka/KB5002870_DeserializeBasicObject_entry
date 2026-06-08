using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x020029E4 RID: 10724
	internal sealed class ProcessInvalidateCacheLogrec : SqlDenaliExtendedEvent
	{
		// Token: 0x170080C3 RID: 32963
		// (get) Token: 0x06019D3D RID: 105789 RVA: 0x0093D871 File Offset: 0x0093BA71
		// (set) Token: 0x06019D3E RID: 105790 RVA: 0x0093D879 File Offset: 0x0093BA79
		public uint CacheType { get; set; }

		// Token: 0x170080C4 RID: 32964
		// (get) Token: 0x06019D3F RID: 105791 RVA: 0x0093D882 File Offset: 0x0093BA82
		// (set) Token: 0x06019D40 RID: 105792 RVA: 0x0093D88A File Offset: 0x0093BA8A
		public string Keys { get; set; }

		// Token: 0x170080C5 RID: 32965
		// (get) Token: 0x06019D41 RID: 105793 RVA: 0x0093D893 File Offset: 0x0093BA93
		public override string EventName
		{
			get
			{
				return "sqlserver.process_invalidate_cache_logrec";
			}
		}

		// Token: 0x06019D42 RID: 105794 RVA: 0x0093D89C File Offset: 0x0093BA9C
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.CacheType = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.Keys = value;
				return;
			default:
				return;
			}
		}
	}
}
