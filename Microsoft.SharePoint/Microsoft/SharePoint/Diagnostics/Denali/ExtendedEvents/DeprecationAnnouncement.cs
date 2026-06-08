using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x020028FC RID: 10492
	internal sealed class DeprecationAnnouncement : SqlDenaliExtendedEvent
	{
		// Token: 0x17007A68 RID: 31336
		// (get) Token: 0x06018F9F RID: 102303 RVA: 0x0092EE53 File Offset: 0x0092D053
		// (set) Token: 0x06018FA0 RID: 102304 RVA: 0x0092EE5B File Offset: 0x0092D05B
		public uint FeatureId { get; set; }

		// Token: 0x17007A69 RID: 31337
		// (get) Token: 0x06018FA1 RID: 102305 RVA: 0x0092EE64 File Offset: 0x0092D064
		// (set) Token: 0x06018FA2 RID: 102306 RVA: 0x0092EE6C File Offset: 0x0092D06C
		public string Feature { get; set; }

		// Token: 0x17007A6A RID: 31338
		// (get) Token: 0x06018FA3 RID: 102307 RVA: 0x0092EE75 File Offset: 0x0092D075
		// (set) Token: 0x06018FA4 RID: 102308 RVA: 0x0092EE7D File Offset: 0x0092D07D
		public string Message { get; set; }

		// Token: 0x17007A6B RID: 31339
		// (get) Token: 0x06018FA5 RID: 102309 RVA: 0x0092EE86 File Offset: 0x0092D086
		public override string EventName
		{
			get
			{
				return "sqlserver.deprecation_announcement";
			}
		}

		// Token: 0x06018FA6 RID: 102310 RVA: 0x0092EE90 File Offset: 0x0092D090
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.FeatureId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.Feature = value;
				return;
			case 2:
				this.Message = value;
				return;
			default:
				return;
			}
		}
	}
}
