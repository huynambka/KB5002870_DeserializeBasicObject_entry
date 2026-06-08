using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002A1E RID: 10782
	internal sealed class QueryRpcServerRuntimeCacheInsert : SqlDenaliExtendedEvent
	{
		// Token: 0x170081CD RID: 33229
		// (get) Token: 0x06019F8B RID: 106379 RVA: 0x0093FE73 File Offset: 0x0093E073
		// (set) Token: 0x06019F8C RID: 106380 RVA: 0x0093FE7B File Offset: 0x0093E07B
		public SqlserverRpcRequestType RequestType { get; set; }

		// Token: 0x170081CE RID: 33230
		// (get) Token: 0x06019F8D RID: 106381 RVA: 0x0093FE84 File Offset: 0x0093E084
		// (set) Token: 0x06019F8E RID: 106382 RVA: 0x0093FE8C File Offset: 0x0093E08C
		public uint DbId { get; set; }

		// Token: 0x170081CF RID: 33231
		// (get) Token: 0x06019F8F RID: 106383 RVA: 0x0093FE95 File Offset: 0x0093E095
		// (set) Token: 0x06019F90 RID: 106384 RVA: 0x0093FE9D File Offset: 0x0093E09D
		public uint TableId { get; set; }

		// Token: 0x170081D0 RID: 33232
		// (get) Token: 0x06019F91 RID: 106385 RVA: 0x0093FEA6 File Offset: 0x0093E0A6
		// (set) Token: 0x06019F92 RID: 106386 RVA: 0x0093FEAE File Offset: 0x0093E0AE
		public uint IndexId { get; set; }

		// Token: 0x170081D1 RID: 33233
		// (get) Token: 0x06019F93 RID: 106387 RVA: 0x0093FEB7 File Offset: 0x0093E0B7
		// (set) Token: 0x06019F94 RID: 106388 RVA: 0x0093FEBF File Offset: 0x0093E0BF
		public uint HashValue { get; set; }

		// Token: 0x170081D2 RID: 33234
		// (get) Token: 0x06019F95 RID: 106389 RVA: 0x0093FEC8 File Offset: 0x0093E0C8
		// (set) Token: 0x06019F96 RID: 106390 RVA: 0x0093FED0 File Offset: 0x0093E0D0
		public bool Inserted { get; set; }

		// Token: 0x170081D3 RID: 33235
		// (get) Token: 0x06019F97 RID: 106391 RVA: 0x0093FED9 File Offset: 0x0093E0D9
		// (set) Token: 0x06019F98 RID: 106392 RVA: 0x0093FEE1 File Offset: 0x0093E0E1
		public string CacheUniqueId { get; set; }

		// Token: 0x170081D4 RID: 33236
		// (get) Token: 0x06019F99 RID: 106393 RVA: 0x0093FEEA File Offset: 0x0093E0EA
		public override string EventName
		{
			get
			{
				return "sqlserver.query_rpc_server_runtime_cache_insert";
			}
		}

		// Token: 0x06019F9A RID: 106394 RVA: 0x0093FEF4 File Offset: 0x0093E0F4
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
				this.Inserted = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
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
