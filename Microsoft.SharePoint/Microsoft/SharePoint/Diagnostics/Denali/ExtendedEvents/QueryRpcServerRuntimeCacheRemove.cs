using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002A20 RID: 10784
	internal sealed class QueryRpcServerRuntimeCacheRemove : SqlDenaliExtendedEvent
	{
		// Token: 0x170081DC RID: 33244
		// (get) Token: 0x06019FAB RID: 106411 RVA: 0x009400A7 File Offset: 0x0093E2A7
		// (set) Token: 0x06019FAC RID: 106412 RVA: 0x009400AF File Offset: 0x0093E2AF
		public SqlserverRpcRequestType RequestType { get; set; }

		// Token: 0x170081DD RID: 33245
		// (get) Token: 0x06019FAD RID: 106413 RVA: 0x009400B8 File Offset: 0x0093E2B8
		// (set) Token: 0x06019FAE RID: 106414 RVA: 0x009400C0 File Offset: 0x0093E2C0
		public uint DbId { get; set; }

		// Token: 0x170081DE RID: 33246
		// (get) Token: 0x06019FAF RID: 106415 RVA: 0x009400C9 File Offset: 0x0093E2C9
		// (set) Token: 0x06019FB0 RID: 106416 RVA: 0x009400D1 File Offset: 0x0093E2D1
		public uint TableId { get; set; }

		// Token: 0x170081DF RID: 33247
		// (get) Token: 0x06019FB1 RID: 106417 RVA: 0x009400DA File Offset: 0x0093E2DA
		// (set) Token: 0x06019FB2 RID: 106418 RVA: 0x009400E2 File Offset: 0x0093E2E2
		public uint IndexId { get; set; }

		// Token: 0x170081E0 RID: 33248
		// (get) Token: 0x06019FB3 RID: 106419 RVA: 0x009400EB File Offset: 0x0093E2EB
		// (set) Token: 0x06019FB4 RID: 106420 RVA: 0x009400F3 File Offset: 0x0093E2F3
		public uint HashValue { get; set; }

		// Token: 0x170081E1 RID: 33249
		// (get) Token: 0x06019FB5 RID: 106421 RVA: 0x009400FC File Offset: 0x0093E2FC
		// (set) Token: 0x06019FB6 RID: 106422 RVA: 0x00940104 File Offset: 0x0093E304
		public string CacheUniqueId { get; set; }

		// Token: 0x170081E2 RID: 33250
		// (get) Token: 0x06019FB7 RID: 106423 RVA: 0x0094010D File Offset: 0x0093E30D
		public override string EventName
		{
			get
			{
				return "sqlserver.query_rpc_server_runtime_cache_remove";
			}
		}

		// Token: 0x06019FB8 RID: 106424 RVA: 0x00940114 File Offset: 0x0093E314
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
