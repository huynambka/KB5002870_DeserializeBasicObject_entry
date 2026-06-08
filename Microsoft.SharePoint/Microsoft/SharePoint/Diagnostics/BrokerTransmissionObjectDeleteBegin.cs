using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002B0F RID: 11023
	internal sealed class BrokerTransmissionObjectDeleteBegin : SqlExtendedEvent
	{
		// Token: 0x1700861A RID: 34330
		// (get) Token: 0x0601A8D7 RID: 108759 RVA: 0x00949DDA File Offset: 0x00947FDA
		// (set) Token: 0x0601A8D8 RID: 108760 RVA: 0x00949DE2 File Offset: 0x00947FE2
		public ulong AsbId { get; set; }

		// Token: 0x1700861B RID: 34331
		// (get) Token: 0x0601A8D9 RID: 108761 RVA: 0x00949DEB File Offset: 0x00947FEB
		// (set) Token: 0x0601A8DA RID: 108762 RVA: 0x00949DF3 File Offset: 0x00947FF3
		public uint DatabaseId { get; set; }

		// Token: 0x1700861C RID: 34332
		// (get) Token: 0x0601A8DB RID: 108763 RVA: 0x00949DFC File Offset: 0x00947FFC
		// (set) Token: 0x0601A8DC RID: 108764 RVA: 0x00949E04 File Offset: 0x00948004
		public bool InitiatorFlag { get; set; }

		// Token: 0x1700861D RID: 34333
		// (get) Token: 0x0601A8DD RID: 108765 RVA: 0x00949E0D File Offset: 0x0094800D
		// (set) Token: 0x0601A8DE RID: 108766 RVA: 0x00949E15 File Offset: 0x00948015
		public ulong UniqueId { get; set; }

		// Token: 0x1700861E RID: 34334
		// (get) Token: 0x0601A8DF RID: 108767 RVA: 0x00949E1E File Offset: 0x0094801E
		// (set) Token: 0x0601A8E0 RID: 108768 RVA: 0x00949E26 File Offset: 0x00948026
		public Guid DialogId { get; set; }

		// Token: 0x1700861F RID: 34335
		// (get) Token: 0x0601A8E1 RID: 108769 RVA: 0x00949E2F File Offset: 0x0094802F
		public override string EventName
		{
			get
			{
				return "sqlserver.broker_transmission_object_delete_begin";
			}
		}

		// Token: 0x0601A8E2 RID: 108770 RVA: 0x00949E38 File Offset: 0x00948038
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.AsbId = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.DatabaseId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.InitiatorFlag = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
				return;
			case 3:
				this.UniqueId = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 4:
				this.DialogId = Guid.Parse(value);
				return;
			default:
				return;
			}
		}
	}
}
