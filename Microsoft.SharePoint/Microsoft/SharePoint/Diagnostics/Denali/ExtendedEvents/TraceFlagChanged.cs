using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002A67 RID: 10855
	internal sealed class TraceFlagChanged : SqlDenaliExtendedEvent
	{
		// Token: 0x1700835C RID: 33628
		// (get) Token: 0x0601A2F2 RID: 107250 RVA: 0x00943833 File Offset: 0x00941A33
		// (set) Token: 0x0601A2F3 RID: 107251 RVA: 0x0094383B File Offset: 0x00941A3B
		public uint Flag { get; set; }

		// Token: 0x1700835D RID: 33629
		// (get) Token: 0x0601A2F4 RID: 107252 RVA: 0x00943844 File Offset: 0x00941A44
		// (set) Token: 0x0601A2F5 RID: 107253 RVA: 0x0094384C File Offset: 0x00941A4C
		public SqlserverTraceFlagType Type { get; set; }

		// Token: 0x1700835E RID: 33630
		// (get) Token: 0x0601A2F6 RID: 107254 RVA: 0x00943855 File Offset: 0x00941A55
		// (set) Token: 0x0601A2F7 RID: 107255 RVA: 0x0094385D File Offset: 0x00941A5D
		public uint NewValue { get; set; }

		// Token: 0x1700835F RID: 33631
		// (get) Token: 0x0601A2F8 RID: 107256 RVA: 0x00943866 File Offset: 0x00941A66
		public override string EventName
		{
			get
			{
				return "sqlserver.trace_flag_changed";
			}
		}

		// Token: 0x0601A2F9 RID: 107257 RVA: 0x00943870 File Offset: 0x00941A70
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.Flag = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.Type = (SqlserverTraceFlagType)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.NewValue = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			default:
				return;
			}
		}
	}
}
