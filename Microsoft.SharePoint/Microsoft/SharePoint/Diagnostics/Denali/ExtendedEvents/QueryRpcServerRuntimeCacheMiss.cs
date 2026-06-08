using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002A1F RID: 10783
	internal sealed class QueryRpcServerRuntimeCacheMiss : SqlDenaliExtendedEvent
	{
		// Token: 0x170081D5 RID: 33237
		// (get) Token: 0x06019F9C RID: 106396 RVA: 0x0093FFA1 File Offset: 0x0093E1A1
		// (set) Token: 0x06019F9D RID: 106397 RVA: 0x0093FFA9 File Offset: 0x0093E1A9
		public SqlserverRpcRequestType RequestType { get; set; }

		// Token: 0x170081D6 RID: 33238
		// (get) Token: 0x06019F9E RID: 106398 RVA: 0x0093FFB2 File Offset: 0x0093E1B2
		// (set) Token: 0x06019F9F RID: 106399 RVA: 0x0093FFBA File Offset: 0x0093E1BA
		public uint DbId { get; set; }

		// Token: 0x170081D7 RID: 33239
		// (get) Token: 0x06019FA0 RID: 106400 RVA: 0x0093FFC3 File Offset: 0x0093E1C3
		// (set) Token: 0x06019FA1 RID: 106401 RVA: 0x0093FFCB File Offset: 0x0093E1CB
		public uint TableId { get; set; }

		// Token: 0x170081D8 RID: 33240
		// (get) Token: 0x06019FA2 RID: 106402 RVA: 0x0093FFD4 File Offset: 0x0093E1D4
		// (set) Token: 0x06019FA3 RID: 106403 RVA: 0x0093FFDC File Offset: 0x0093E1DC
		public uint IndexId { get; set; }

		// Token: 0x170081D9 RID: 33241
		// (get) Token: 0x06019FA4 RID: 106404 RVA: 0x0093FFE5 File Offset: 0x0093E1E5
		// (set) Token: 0x06019FA5 RID: 106405 RVA: 0x0093FFED File Offset: 0x0093E1ED
		public uint HashValue { get; set; }

		// Token: 0x170081DA RID: 33242
		// (get) Token: 0x06019FA6 RID: 106406 RVA: 0x0093FFF6 File Offset: 0x0093E1F6
		// (set) Token: 0x06019FA7 RID: 106407 RVA: 0x0093FFFE File Offset: 0x0093E1FE
		public string CacheUniqueId { get; set; }

		// Token: 0x170081DB RID: 33243
		// (get) Token: 0x06019FA8 RID: 106408 RVA: 0x00940007 File Offset: 0x0093E207
		public override string EventName
		{
			get
			{
				return "sqlserver.query_rpc_server_runtime_cache_miss";
			}
		}

		// Token: 0x06019FA9 RID: 106409 RVA: 0x00940010 File Offset: 0x0093E210
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.RequestType = (SqlserverRpcRequestType)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.DbId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.TableId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 3:
				this.IndexId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 4:
				this.HashValue = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 5:
				this.CacheUniqueId = value;
				return;
			default:
				return;
			}
		}
	}
}
