using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002A1C RID: 10780
	internal sealed class QueryRpcServerCollectionCreate : SqlDenaliExtendedEvent
	{
		// Token: 0x170081BE RID: 33214
		// (get) Token: 0x06019F6B RID: 106347 RVA: 0x0093FC41 File Offset: 0x0093DE41
		// (set) Token: 0x06019F6C RID: 106348 RVA: 0x0093FC49 File Offset: 0x0093DE49
		public SqlserverRpcRequestType RequestType { get; set; }

		// Token: 0x170081BF RID: 33215
		// (get) Token: 0x06019F6D RID: 106349 RVA: 0x0093FC52 File Offset: 0x0093DE52
		// (set) Token: 0x06019F6E RID: 106350 RVA: 0x0093FC5A File Offset: 0x0093DE5A
		public uint DbId { get; set; }

		// Token: 0x170081C0 RID: 33216
		// (get) Token: 0x06019F6F RID: 106351 RVA: 0x0093FC63 File Offset: 0x0093DE63
		// (set) Token: 0x06019F70 RID: 106352 RVA: 0x0093FC6B File Offset: 0x0093DE6B
		public uint TableId { get; set; }

		// Token: 0x170081C1 RID: 33217
		// (get) Token: 0x06019F71 RID: 106353 RVA: 0x0093FC74 File Offset: 0x0093DE74
		// (set) Token: 0x06019F72 RID: 106354 RVA: 0x0093FC7C File Offset: 0x0093DE7C
		public uint IndexId { get; set; }

		// Token: 0x170081C2 RID: 33218
		// (get) Token: 0x06019F73 RID: 106355 RVA: 0x0093FC85 File Offset: 0x0093DE85
		// (set) Token: 0x06019F74 RID: 106356 RVA: 0x0093FC8D File Offset: 0x0093DE8D
		public uint HashValue { get; set; }

		// Token: 0x170081C3 RID: 33219
		// (get) Token: 0x06019F75 RID: 106357 RVA: 0x0093FC96 File Offset: 0x0093DE96
		// (set) Token: 0x06019F76 RID: 106358 RVA: 0x0093FC9E File Offset: 0x0093DE9E
		public ulong CacheDescriptor { get; set; }

		// Token: 0x170081C4 RID: 33220
		// (get) Token: 0x06019F77 RID: 106359 RVA: 0x0093FCA7 File Offset: 0x0093DEA7
		// (set) Token: 0x06019F78 RID: 106360 RVA: 0x0093FCAF File Offset: 0x0093DEAF
		public string CacheUniqueId { get; set; }

		// Token: 0x170081C5 RID: 33221
		// (get) Token: 0x06019F79 RID: 106361 RVA: 0x0093FCB8 File Offset: 0x0093DEB8
		public override string EventName
		{
			get
			{
				return "sqlserver.query_rpc_server_collection_create";
			}
		}

		// Token: 0x06019F7A RID: 106362 RVA: 0x0093FCC0 File Offset: 0x0093DEC0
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
