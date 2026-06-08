using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002A17 RID: 10775
	internal sealed class QueryRpcServerCollectionCacheHit : SqlDenaliExtendedEvent
	{
		// Token: 0x17008196 RID: 33174
		// (get) Token: 0x06019F16 RID: 106262 RVA: 0x0093F664 File Offset: 0x0093D864
		// (set) Token: 0x06019F17 RID: 106263 RVA: 0x0093F66C File Offset: 0x0093D86C
		public SqlserverRpcRequestType RequestType { get; set; }

		// Token: 0x17008197 RID: 33175
		// (get) Token: 0x06019F18 RID: 106264 RVA: 0x0093F675 File Offset: 0x0093D875
		// (set) Token: 0x06019F19 RID: 106265 RVA: 0x0093F67D File Offset: 0x0093D87D
		public uint DbId { get; set; }

		// Token: 0x17008198 RID: 33176
		// (get) Token: 0x06019F1A RID: 106266 RVA: 0x0093F686 File Offset: 0x0093D886
		// (set) Token: 0x06019F1B RID: 106267 RVA: 0x0093F68E File Offset: 0x0093D88E
		public uint TableId { get; set; }

		// Token: 0x17008199 RID: 33177
		// (get) Token: 0x06019F1C RID: 106268 RVA: 0x0093F697 File Offset: 0x0093D897
		// (set) Token: 0x06019F1D RID: 106269 RVA: 0x0093F69F File Offset: 0x0093D89F
		public uint IndexId { get; set; }

		// Token: 0x1700819A RID: 33178
		// (get) Token: 0x06019F1E RID: 106270 RVA: 0x0093F6A8 File Offset: 0x0093D8A8
		// (set) Token: 0x06019F1F RID: 106271 RVA: 0x0093F6B0 File Offset: 0x0093D8B0
		public uint HashValue { get; set; }

		// Token: 0x1700819B RID: 33179
		// (get) Token: 0x06019F20 RID: 106272 RVA: 0x0093F6B9 File Offset: 0x0093D8B9
		// (set) Token: 0x06019F21 RID: 106273 RVA: 0x0093F6C1 File Offset: 0x0093D8C1
		public ulong CacheDescriptor { get; set; }

		// Token: 0x1700819C RID: 33180
		// (get) Token: 0x06019F22 RID: 106274 RVA: 0x0093F6CA File Offset: 0x0093D8CA
		// (set) Token: 0x06019F23 RID: 106275 RVA: 0x0093F6D2 File Offset: 0x0093D8D2
		public string CacheUniqueId { get; set; }

		// Token: 0x1700819D RID: 33181
		// (get) Token: 0x06019F24 RID: 106276 RVA: 0x0093F6DB File Offset: 0x0093D8DB
		public override string EventName
		{
			get
			{
				return "sqlserver.query_rpc_server_collection_cache_hit";
			}
		}

		// Token: 0x06019F25 RID: 106277 RVA: 0x0093F6E4 File Offset: 0x0093D8E4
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
