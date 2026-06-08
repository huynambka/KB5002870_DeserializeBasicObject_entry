using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002BC5 RID: 11205
	internal sealed class TraceFlagChanged : SqlExtendedEvent
	{
		// Token: 0x17008A10 RID: 35344
		// (get) Token: 0x0601B179 RID: 110969 RVA: 0x00953193 File Offset: 0x00951393
		// (set) Token: 0x0601B17A RID: 110970 RVA: 0x0095319B File Offset: 0x0095139B
		public uint Flag { get; set; }

		// Token: 0x17008A11 RID: 35345
		// (get) Token: 0x0601B17B RID: 110971 RVA: 0x009531A4 File Offset: 0x009513A4
		// (set) Token: 0x0601B17C RID: 110972 RVA: 0x009531AC File Offset: 0x009513AC
		public SqlserverTraceFlagType Type { get; set; }

		// Token: 0x17008A12 RID: 35346
		// (get) Token: 0x0601B17D RID: 110973 RVA: 0x009531B5 File Offset: 0x009513B5
		// (set) Token: 0x0601B17E RID: 110974 RVA: 0x009531BD File Offset: 0x009513BD
		public uint NewValue { get; set; }

		// Token: 0x17008A13 RID: 35347
		// (get) Token: 0x0601B17F RID: 110975 RVA: 0x009531C6 File Offset: 0x009513C6
		public override string EventName
		{
			get
			{
				return "sqlserver.trace_flag_changed";
			}
		}

		// Token: 0x0601B180 RID: 110976 RVA: 0x009531D0 File Offset: 0x009513D0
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
