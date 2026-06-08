using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x020029F7 RID: 10743
	internal sealed class QueryRpcFetchRowByKeyValue : SqlDenaliExtendedEvent
	{
		// Token: 0x1700812C RID: 33068
		// (get) Token: 0x06019E22 RID: 106018 RVA: 0x0093E76D File Offset: 0x0093C96D
		// (set) Token: 0x06019E23 RID: 106019 RVA: 0x0093E775 File Offset: 0x0093C975
		public ulong KeyAccessor { get; set; }

		// Token: 0x1700812D RID: 33069
		// (get) Token: 0x06019E24 RID: 106020 RVA: 0x0093E77E File Offset: 0x0093C97E
		// (set) Token: 0x06019E25 RID: 106021 RVA: 0x0093E786 File Offset: 0x0093C986
		public ulong KeyAccessorBindings { get; set; }

		// Token: 0x1700812E RID: 33070
		// (get) Token: 0x06019E26 RID: 106022 RVA: 0x0093E78F File Offset: 0x0093C98F
		// (set) Token: 0x06019E27 RID: 106023 RVA: 0x0093E797 File Offset: 0x0093C997
		public uint KeyAccessorBufferSize { get; set; }

		// Token: 0x1700812F RID: 33071
		// (get) Token: 0x06019E28 RID: 106024 RVA: 0x0093E7A0 File Offset: 0x0093C9A0
		// (set) Token: 0x06019E29 RID: 106025 RVA: 0x0093E7A8 File Offset: 0x0093C9A8
		public ulong DataAccessor { get; set; }

		// Token: 0x17008130 RID: 33072
		// (get) Token: 0x06019E2A RID: 106026 RVA: 0x0093E7B1 File Offset: 0x0093C9B1
		// (set) Token: 0x06019E2B RID: 106027 RVA: 0x0093E7B9 File Offset: 0x0093C9B9
		public ulong DataAccessorBindings { get; set; }

		// Token: 0x17008131 RID: 33073
		// (get) Token: 0x06019E2C RID: 106028 RVA: 0x0093E7C2 File Offset: 0x0093C9C2
		// (set) Token: 0x06019E2D RID: 106029 RVA: 0x0093E7CA File Offset: 0x0093C9CA
		public uint DataAccessorBufferSize { get; set; }

		// Token: 0x17008132 RID: 33074
		// (get) Token: 0x06019E2E RID: 106030 RVA: 0x0093E7D3 File Offset: 0x0093C9D3
		// (set) Token: 0x06019E2F RID: 106031 RVA: 0x0093E7DB File Offset: 0x0093C9DB
		public bool CacheKeys { get; set; }

		// Token: 0x17008133 RID: 33075
		// (get) Token: 0x06019E30 RID: 106032 RVA: 0x0093E7E4 File Offset: 0x0093C9E4
		// (set) Token: 0x06019E31 RID: 106033 RVA: 0x0093E7EC File Offset: 0x0093C9EC
		public bool UseLocalRowset { get; set; }

		// Token: 0x17008134 RID: 33076
		// (get) Token: 0x06019E32 RID: 106034 RVA: 0x0093E7F5 File Offset: 0x0093C9F5
		public override string EventName
		{
			get
			{
				return "sqlserver.query_rpc_fetch_row_by_key_value";
			}
		}

		// Token: 0x06019E33 RID: 106035 RVA: 0x0093E7FC File Offset: 0x0093C9FC
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.KeyAccessor = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.KeyAccessorBindings = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.KeyAccessorBufferSize = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 3:
				this.DataAccessor = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 4:
				this.DataAccessorBindings = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 5:
				this.DataAccessorBufferSize = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 6:
				this.CacheKeys = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
				return;
			case 7:
				this.UseLocalRowset = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
				return;
			default:
				return;
			}
		}
	}
}
