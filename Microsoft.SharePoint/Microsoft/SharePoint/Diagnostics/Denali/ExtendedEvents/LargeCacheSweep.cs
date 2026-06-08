using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002842 RID: 10306
	internal sealed class LargeCacheSweep : SqlDenaliExtendedEvent
	{
		// Token: 0x17007603 RID: 30211
		// (get) Token: 0x0601861B RID: 99867 RVA: 0x00924B95 File Offset: 0x00922D95
		// (set) Token: 0x0601861C RID: 99868 RVA: 0x00924B9D File Offset: 0x00922D9D
		public string CacheAddress { get; set; }

		// Token: 0x17007604 RID: 30212
		// (get) Token: 0x0601861D RID: 99869 RVA: 0x00924BA6 File Offset: 0x00922DA6
		// (set) Token: 0x0601861E RID: 99870 RVA: 0x00924BAE File Offset: 0x00922DAE
		public ulong EntriesSwept { get; set; }

		// Token: 0x17007605 RID: 30213
		// (get) Token: 0x0601861F RID: 99871 RVA: 0x00924BB7 File Offset: 0x00922DB7
		// (set) Token: 0x06018620 RID: 99872 RVA: 0x00924BBF File Offset: 0x00922DBF
		public ulong EntriesEvicted { get; set; }

		// Token: 0x17007606 RID: 30214
		// (get) Token: 0x06018621 RID: 99873 RVA: 0x00924BC8 File Offset: 0x00922DC8
		// (set) Token: 0x06018622 RID: 99874 RVA: 0x00924BD0 File Offset: 0x00922DD0
		public ulong PagesSwept { get; set; }

		// Token: 0x17007607 RID: 30215
		// (get) Token: 0x06018623 RID: 99875 RVA: 0x00924BD9 File Offset: 0x00922DD9
		// (set) Token: 0x06018624 RID: 99876 RVA: 0x00924BE1 File Offset: 0x00922DE1
		public ulong PagesEvicted { get; set; }

		// Token: 0x17007608 RID: 30216
		// (get) Token: 0x06018625 RID: 99877 RVA: 0x00924BEA File Offset: 0x00922DEA
		// (set) Token: 0x06018626 RID: 99878 RVA: 0x00924BF2 File Offset: 0x00922DF2
		public bool SimulationSweep { get; set; }

		// Token: 0x17007609 RID: 30217
		// (get) Token: 0x06018627 RID: 99879 RVA: 0x00924BFB File Offset: 0x00922DFB
		public override string EventName
		{
			get
			{
				return "sqlos.large_cache_sweep";
			}
		}

		// Token: 0x06018628 RID: 99880 RVA: 0x00924C04 File Offset: 0x00922E04
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.CacheAddress = value;
				return;
			case 1:
				this.EntriesSwept = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.EntriesEvicted = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 3:
				this.PagesSwept = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 4:
				this.PagesEvicted = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 5:
				this.SimulationSweep = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
				return;
			default:
				return;
			}
		}
	}
}
