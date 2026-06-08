using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x020028FD RID: 10493
	internal sealed class DeprecationFinalSupport : SqlDenaliExtendedEvent
	{
		// Token: 0x17007A6C RID: 31340
		// (get) Token: 0x06018FA8 RID: 102312 RVA: 0x0092EEDB File Offset: 0x0092D0DB
		// (set) Token: 0x06018FA9 RID: 102313 RVA: 0x0092EEE3 File Offset: 0x0092D0E3
		public uint FeatureId { get; set; }

		// Token: 0x17007A6D RID: 31341
		// (get) Token: 0x06018FAA RID: 102314 RVA: 0x0092EEEC File Offset: 0x0092D0EC
		// (set) Token: 0x06018FAB RID: 102315 RVA: 0x0092EEF4 File Offset: 0x0092D0F4
		public string Feature { get; set; }

		// Token: 0x17007A6E RID: 31342
		// (get) Token: 0x06018FAC RID: 102316 RVA: 0x0092EEFD File Offset: 0x0092D0FD
		// (set) Token: 0x06018FAD RID: 102317 RVA: 0x0092EF05 File Offset: 0x0092D105
		public string Message { get; set; }

		// Token: 0x17007A6F RID: 31343
		// (get) Token: 0x06018FAE RID: 102318 RVA: 0x0092EF0E File Offset: 0x0092D10E
		public override string EventName
		{
			get
			{
				return "sqlserver.deprecation_final_support";
			}
		}

		// Token: 0x06018FAF RID: 102319 RVA: 0x0092EF18 File Offset: 0x0092D118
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
