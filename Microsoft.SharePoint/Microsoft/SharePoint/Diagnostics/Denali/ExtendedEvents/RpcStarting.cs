using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002A3D RID: 10813
	internal sealed class RpcStarting : SqlDenaliExtendedEvent
	{
		// Token: 0x1700825F RID: 33375
		// (get) Token: 0x0601A0CE RID: 106702 RVA: 0x0094138A File Offset: 0x0093F58A
		// (set) Token: 0x0601A0CF RID: 106703 RVA: 0x00941392 File Offset: 0x0093F592
		public SqlserverConnectionResetOption ConnectionResetOption { get; set; }

		// Token: 0x17008260 RID: 33376
		// (get) Token: 0x0601A0D0 RID: 106704 RVA: 0x0094139B File Offset: 0x0093F59B
		// (set) Token: 0x0601A0D1 RID: 106705 RVA: 0x009413A3 File Offset: 0x0093F5A3
		public string ObjectName { get; set; }

		// Token: 0x17008261 RID: 33377
		// (get) Token: 0x0601A0D2 RID: 106706 RVA: 0x009413AC File Offset: 0x0093F5AC
		// (set) Token: 0x0601A0D3 RID: 106707 RVA: 0x009413B4 File Offset: 0x0093F5B4
		public string Statement { get; set; }

		// Token: 0x17008262 RID: 33378
		// (get) Token: 0x0601A0D4 RID: 106708 RVA: 0x009413BD File Offset: 0x0093F5BD
		// (set) Token: 0x0601A0D5 RID: 106709 RVA: 0x009413C5 File Offset: 0x0093F5C5
		public byte[] DataStream { get; set; }

		// Token: 0x17008263 RID: 33379
		// (get) Token: 0x0601A0D6 RID: 106710 RVA: 0x009413CE File Offset: 0x0093F5CE
		public override string EventName
		{
			get
			{
				return "sqlserver.rpc_starting";
			}
		}

		// Token: 0x0601A0D7 RID: 106711 RVA: 0x009413D8 File Offset: 0x0093F5D8
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.ConnectionResetOption = (SqlserverConnectionResetOption)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.ObjectName = value;
				return;
			case 2:
				this.Statement = value;
				return;
			case 3:
				this.DataStream = SqlExtendedEvent.ConvertStringToByteArray(value);
				return;
			default:
				return;
			}
		}
	}
}
