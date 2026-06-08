using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002A1A RID: 10778
	internal sealed class QueryRpcServerCollectionCacheMiss : SqlDenaliExtendedEvent
	{
		// Token: 0x170081AE RID: 33198
		// (get) Token: 0x06019F49 RID: 106313 RVA: 0x0093F9E9 File Offset: 0x0093DBE9
		// (set) Token: 0x06019F4A RID: 106314 RVA: 0x0093F9F1 File Offset: 0x0093DBF1
		public SqlserverRpcRequestType RequestType { get; set; }

		// Token: 0x170081AF RID: 33199
		// (get) Token: 0x06019F4B RID: 106315 RVA: 0x0093F9FA File Offset: 0x0093DBFA
		// (set) Token: 0x06019F4C RID: 106316 RVA: 0x0093FA02 File Offset: 0x0093DC02
		public uint DbId { get; set; }

		// Token: 0x170081B0 RID: 33200
		// (get) Token: 0x06019F4D RID: 106317 RVA: 0x0093FA0B File Offset: 0x0093DC0B
		// (set) Token: 0x06019F4E RID: 106318 RVA: 0x0093FA13 File Offset: 0x0093DC13
		public uint TableId { get; set; }

		// Token: 0x170081B1 RID: 33201
		// (get) Token: 0x06019F4F RID: 106319 RVA: 0x0093FA1C File Offset: 0x0093DC1C
		// (set) Token: 0x06019F50 RID: 106320 RVA: 0x0093FA24 File Offset: 0x0093DC24
		public uint IndexId { get; set; }

		// Token: 0x170081B2 RID: 33202
		// (get) Token: 0x06019F51 RID: 106321 RVA: 0x0093FA2D File Offset: 0x0093DC2D
		// (set) Token: 0x06019F52 RID: 106322 RVA: 0x0093FA35 File Offset: 0x0093DC35
		public uint HashValue { get; set; }

		// Token: 0x170081B3 RID: 33203
		// (get) Token: 0x06019F53 RID: 106323 RVA: 0x0093FA3E File Offset: 0x0093DC3E
		// (set) Token: 0x06019F54 RID: 106324 RVA: 0x0093FA46 File Offset: 0x0093DC46
		public ulong CacheDescriptor { get; set; }

		// Token: 0x170081B4 RID: 33204
		// (get) Token: 0x06019F55 RID: 106325 RVA: 0x0093FA4F File Offset: 0x0093DC4F
		// (set) Token: 0x06019F56 RID: 106326 RVA: 0x0093FA57 File Offset: 0x0093DC57
		public string CacheUniqueId { get; set; }

		// Token: 0x170081B5 RID: 33205
		// (get) Token: 0x06019F57 RID: 106327 RVA: 0x0093FA60 File Offset: 0x0093DC60
		public override string EventName
		{
			get
			{
				return "sqlserver.query_rpc_server_collection_cache_miss";
			}
		}

		// Token: 0x06019F58 RID: 106328 RVA: 0x0093FA68 File Offset: 0x0093DC68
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
