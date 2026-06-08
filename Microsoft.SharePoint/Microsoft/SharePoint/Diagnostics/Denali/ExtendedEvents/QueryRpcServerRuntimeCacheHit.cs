using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002A1D RID: 10781
	internal sealed class QueryRpcServerRuntimeCacheHit : SqlDenaliExtendedEvent
	{
		// Token: 0x170081C6 RID: 33222
		// (get) Token: 0x06019F7C RID: 106364 RVA: 0x0093FD6D File Offset: 0x0093DF6D
		// (set) Token: 0x06019F7D RID: 106365 RVA: 0x0093FD75 File Offset: 0x0093DF75
		public SqlserverRpcRequestType RequestType { get; set; }

		// Token: 0x170081C7 RID: 33223
		// (get) Token: 0x06019F7E RID: 106366 RVA: 0x0093FD7E File Offset: 0x0093DF7E
		// (set) Token: 0x06019F7F RID: 106367 RVA: 0x0093FD86 File Offset: 0x0093DF86
		public uint DbId { get; set; }

		// Token: 0x170081C8 RID: 33224
		// (get) Token: 0x06019F80 RID: 106368 RVA: 0x0093FD8F File Offset: 0x0093DF8F
		// (set) Token: 0x06019F81 RID: 106369 RVA: 0x0093FD97 File Offset: 0x0093DF97
		public uint TableId { get; set; }

		// Token: 0x170081C9 RID: 33225
		// (get) Token: 0x06019F82 RID: 106370 RVA: 0x0093FDA0 File Offset: 0x0093DFA0
		// (set) Token: 0x06019F83 RID: 106371 RVA: 0x0093FDA8 File Offset: 0x0093DFA8
		public uint IndexId { get; set; }

		// Token: 0x170081CA RID: 33226
		// (get) Token: 0x06019F84 RID: 106372 RVA: 0x0093FDB1 File Offset: 0x0093DFB1
		// (set) Token: 0x06019F85 RID: 106373 RVA: 0x0093FDB9 File Offset: 0x0093DFB9
		public uint HashValue { get; set; }

		// Token: 0x170081CB RID: 33227
		// (get) Token: 0x06019F86 RID: 106374 RVA: 0x0093FDC2 File Offset: 0x0093DFC2
		// (set) Token: 0x06019F87 RID: 106375 RVA: 0x0093FDCA File Offset: 0x0093DFCA
		public string CacheUniqueId { get; set; }

		// Token: 0x170081CC RID: 33228
		// (get) Token: 0x06019F88 RID: 106376 RVA: 0x0093FDD3 File Offset: 0x0093DFD3
		public override string EventName
		{
			get
			{
				return "sqlserver.query_rpc_server_runtime_cache_hit";
			}
		}

		// Token: 0x06019F89 RID: 106377 RVA: 0x0093FDDC File Offset: 0x0093DFDC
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
