using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002A21 RID: 10785
	internal sealed class QueryRpcServerRuntimeCreate : SqlDenaliExtendedEvent
	{
		// Token: 0x170081E3 RID: 33251
		// (get) Token: 0x06019FBA RID: 106426 RVA: 0x009401AB File Offset: 0x0093E3AB
		// (set) Token: 0x06019FBB RID: 106427 RVA: 0x009401B3 File Offset: 0x0093E3B3
		public SqlserverRpcRequestType RequestType { get; set; }

		// Token: 0x170081E4 RID: 33252
		// (get) Token: 0x06019FBC RID: 106428 RVA: 0x009401BC File Offset: 0x0093E3BC
		// (set) Token: 0x06019FBD RID: 106429 RVA: 0x009401C4 File Offset: 0x0093E3C4
		public uint DbId { get; set; }

		// Token: 0x170081E5 RID: 33253
		// (get) Token: 0x06019FBE RID: 106430 RVA: 0x009401CD File Offset: 0x0093E3CD
		// (set) Token: 0x06019FBF RID: 106431 RVA: 0x009401D5 File Offset: 0x0093E3D5
		public uint TableId { get; set; }

		// Token: 0x170081E6 RID: 33254
		// (get) Token: 0x06019FC0 RID: 106432 RVA: 0x009401DE File Offset: 0x0093E3DE
		// (set) Token: 0x06019FC1 RID: 106433 RVA: 0x009401E6 File Offset: 0x0093E3E6
		public uint IndexId { get; set; }

		// Token: 0x170081E7 RID: 33255
		// (get) Token: 0x06019FC2 RID: 106434 RVA: 0x009401EF File Offset: 0x0093E3EF
		// (set) Token: 0x06019FC3 RID: 106435 RVA: 0x009401F7 File Offset: 0x0093E3F7
		public uint HashValue { get; set; }

		// Token: 0x170081E8 RID: 33256
		// (get) Token: 0x06019FC4 RID: 106436 RVA: 0x00940200 File Offset: 0x0093E400
		// (set) Token: 0x06019FC5 RID: 106437 RVA: 0x00940208 File Offset: 0x0093E408
		public string CacheUniqueId { get; set; }

		// Token: 0x170081E9 RID: 33257
		// (get) Token: 0x06019FC6 RID: 106438 RVA: 0x00940211 File Offset: 0x0093E411
		public override string EventName
		{
			get
			{
				return "sqlserver.query_rpc_server_runtime_create";
			}
		}

		// Token: 0x06019FC7 RID: 106439 RVA: 0x00940218 File Offset: 0x0093E418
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
