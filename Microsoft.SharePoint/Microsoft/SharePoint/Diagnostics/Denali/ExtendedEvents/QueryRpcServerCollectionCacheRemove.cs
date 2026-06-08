using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002A1B RID: 10779
	internal sealed class QueryRpcServerCollectionCacheRemove : SqlDenaliExtendedEvent
	{
		// Token: 0x170081B6 RID: 33206
		// (get) Token: 0x06019F5A RID: 106330 RVA: 0x0093FB15 File Offset: 0x0093DD15
		// (set) Token: 0x06019F5B RID: 106331 RVA: 0x0093FB1D File Offset: 0x0093DD1D
		public SqlserverRpcRequestType RequestType { get; set; }

		// Token: 0x170081B7 RID: 33207
		// (get) Token: 0x06019F5C RID: 106332 RVA: 0x0093FB26 File Offset: 0x0093DD26
		// (set) Token: 0x06019F5D RID: 106333 RVA: 0x0093FB2E File Offset: 0x0093DD2E
		public uint DbId { get; set; }

		// Token: 0x170081B8 RID: 33208
		// (get) Token: 0x06019F5E RID: 106334 RVA: 0x0093FB37 File Offset: 0x0093DD37
		// (set) Token: 0x06019F5F RID: 106335 RVA: 0x0093FB3F File Offset: 0x0093DD3F
		public uint TableId { get; set; }

		// Token: 0x170081B9 RID: 33209
		// (get) Token: 0x06019F60 RID: 106336 RVA: 0x0093FB48 File Offset: 0x0093DD48
		// (set) Token: 0x06019F61 RID: 106337 RVA: 0x0093FB50 File Offset: 0x0093DD50
		public uint IndexId { get; set; }

		// Token: 0x170081BA RID: 33210
		// (get) Token: 0x06019F62 RID: 106338 RVA: 0x0093FB59 File Offset: 0x0093DD59
		// (set) Token: 0x06019F63 RID: 106339 RVA: 0x0093FB61 File Offset: 0x0093DD61
		public uint HashValue { get; set; }

		// Token: 0x170081BB RID: 33211
		// (get) Token: 0x06019F64 RID: 106340 RVA: 0x0093FB6A File Offset: 0x0093DD6A
		// (set) Token: 0x06019F65 RID: 106341 RVA: 0x0093FB72 File Offset: 0x0093DD72
		public ulong CacheDescriptor { get; set; }

		// Token: 0x170081BC RID: 33212
		// (get) Token: 0x06019F66 RID: 106342 RVA: 0x0093FB7B File Offset: 0x0093DD7B
		// (set) Token: 0x06019F67 RID: 106343 RVA: 0x0093FB83 File Offset: 0x0093DD83
		public string CacheUniqueId { get; set; }

		// Token: 0x170081BD RID: 33213
		// (get) Token: 0x06019F68 RID: 106344 RVA: 0x0093FB8C File Offset: 0x0093DD8C
		public override string EventName
		{
			get
			{
				return "sqlserver.query_rpc_server_collection_cache_remove";
			}
		}

		// Token: 0x06019F69 RID: 106345 RVA: 0x0093FB94 File Offset: 0x0093DD94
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
