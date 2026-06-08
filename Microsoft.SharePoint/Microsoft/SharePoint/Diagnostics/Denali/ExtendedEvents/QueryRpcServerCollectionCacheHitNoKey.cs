using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002A18 RID: 10776
	internal sealed class QueryRpcServerCollectionCacheHitNoKey : SqlDenaliExtendedEvent
	{
		// Token: 0x1700819E RID: 33182
		// (get) Token: 0x06019F27 RID: 106279 RVA: 0x0093F791 File Offset: 0x0093D991
		// (set) Token: 0x06019F28 RID: 106280 RVA: 0x0093F799 File Offset: 0x0093D999
		public SqlserverRpcRequestType RequestType { get; set; }

		// Token: 0x1700819F RID: 33183
		// (get) Token: 0x06019F29 RID: 106281 RVA: 0x0093F7A2 File Offset: 0x0093D9A2
		// (set) Token: 0x06019F2A RID: 106282 RVA: 0x0093F7AA File Offset: 0x0093D9AA
		public uint DbId { get; set; }

		// Token: 0x170081A0 RID: 33184
		// (get) Token: 0x06019F2B RID: 106283 RVA: 0x0093F7B3 File Offset: 0x0093D9B3
		// (set) Token: 0x06019F2C RID: 106284 RVA: 0x0093F7BB File Offset: 0x0093D9BB
		public uint TableId { get; set; }

		// Token: 0x170081A1 RID: 33185
		// (get) Token: 0x06019F2D RID: 106285 RVA: 0x0093F7C4 File Offset: 0x0093D9C4
		// (set) Token: 0x06019F2E RID: 106286 RVA: 0x0093F7CC File Offset: 0x0093D9CC
		public uint IndexId { get; set; }

		// Token: 0x170081A2 RID: 33186
		// (get) Token: 0x06019F2F RID: 106287 RVA: 0x0093F7D5 File Offset: 0x0093D9D5
		// (set) Token: 0x06019F30 RID: 106288 RVA: 0x0093F7DD File Offset: 0x0093D9DD
		public uint HashValue { get; set; }

		// Token: 0x170081A3 RID: 33187
		// (get) Token: 0x06019F31 RID: 106289 RVA: 0x0093F7E6 File Offset: 0x0093D9E6
		// (set) Token: 0x06019F32 RID: 106290 RVA: 0x0093F7EE File Offset: 0x0093D9EE
		public ulong CacheDescriptor { get; set; }

		// Token: 0x170081A4 RID: 33188
		// (get) Token: 0x06019F33 RID: 106291 RVA: 0x0093F7F7 File Offset: 0x0093D9F7
		// (set) Token: 0x06019F34 RID: 106292 RVA: 0x0093F7FF File Offset: 0x0093D9FF
		public string CacheUniqueId { get; set; }

		// Token: 0x170081A5 RID: 33189
		// (get) Token: 0x06019F35 RID: 106293 RVA: 0x0093F808 File Offset: 0x0093DA08
		public override string EventName
		{
			get
			{
				return "sqlserver.query_rpc_server_collection_cache_hit_no_key";
			}
		}

		// Token: 0x06019F36 RID: 106294 RVA: 0x0093F810 File Offset: 0x0093DA10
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
