using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002A19 RID: 10777
	internal sealed class QueryRpcServerCollectionCacheInsert : SqlDenaliExtendedEvent
	{
		// Token: 0x170081A6 RID: 33190
		// (get) Token: 0x06019F38 RID: 106296 RVA: 0x0093F8BD File Offset: 0x0093DABD
		// (set) Token: 0x06019F39 RID: 106297 RVA: 0x0093F8C5 File Offset: 0x0093DAC5
		public SqlserverRpcRequestType RequestType { get; set; }

		// Token: 0x170081A7 RID: 33191
		// (get) Token: 0x06019F3A RID: 106298 RVA: 0x0093F8CE File Offset: 0x0093DACE
		// (set) Token: 0x06019F3B RID: 106299 RVA: 0x0093F8D6 File Offset: 0x0093DAD6
		public uint DbId { get; set; }

		// Token: 0x170081A8 RID: 33192
		// (get) Token: 0x06019F3C RID: 106300 RVA: 0x0093F8DF File Offset: 0x0093DADF
		// (set) Token: 0x06019F3D RID: 106301 RVA: 0x0093F8E7 File Offset: 0x0093DAE7
		public uint TableId { get; set; }

		// Token: 0x170081A9 RID: 33193
		// (get) Token: 0x06019F3E RID: 106302 RVA: 0x0093F8F0 File Offset: 0x0093DAF0
		// (set) Token: 0x06019F3F RID: 106303 RVA: 0x0093F8F8 File Offset: 0x0093DAF8
		public uint IndexId { get; set; }

		// Token: 0x170081AA RID: 33194
		// (get) Token: 0x06019F40 RID: 106304 RVA: 0x0093F901 File Offset: 0x0093DB01
		// (set) Token: 0x06019F41 RID: 106305 RVA: 0x0093F909 File Offset: 0x0093DB09
		public uint HashValue { get; set; }

		// Token: 0x170081AB RID: 33195
		// (get) Token: 0x06019F42 RID: 106306 RVA: 0x0093F912 File Offset: 0x0093DB12
		// (set) Token: 0x06019F43 RID: 106307 RVA: 0x0093F91A File Offset: 0x0093DB1A
		public ulong CacheDescriptor { get; set; }

		// Token: 0x170081AC RID: 33196
		// (get) Token: 0x06019F44 RID: 106308 RVA: 0x0093F923 File Offset: 0x0093DB23
		// (set) Token: 0x06019F45 RID: 106309 RVA: 0x0093F92B File Offset: 0x0093DB2B
		public string CacheUniqueId { get; set; }

		// Token: 0x170081AD RID: 33197
		// (get) Token: 0x06019F46 RID: 106310 RVA: 0x0093F934 File Offset: 0x0093DB34
		public override string EventName
		{
			get
			{
				return "sqlserver.query_rpc_server_collection_cache_insert";
			}
		}

		// Token: 0x06019F47 RID: 106311 RVA: 0x0093F93C File Offset: 0x0093DB3C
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
				this.CacheDescriptor = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 6:
				this.CacheUniqueId = value;
				return;
			default:
				return;
			}
		}
	}
}
