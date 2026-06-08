using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x020029CF RID: 10703
	internal sealed class OledbQueryInterface : SqlDenaliExtendedEvent
	{
		// Token: 0x17008019 RID: 32793
		// (get) Token: 0x06019BD4 RID: 105428 RVA: 0x0093BF59 File Offset: 0x0093A159
		// (set) Token: 0x06019BD5 RID: 105429 RVA: 0x0093BF61 File Offset: 0x0093A161
		public SqlserverEventOpcode Opcode { get; set; }

		// Token: 0x1700801A RID: 32794
		// (get) Token: 0x06019BD6 RID: 105430 RVA: 0x0093BF6A File Offset: 0x0093A16A
		// (set) Token: 0x06019BD7 RID: 105431 RVA: 0x0093BF72 File Offset: 0x0093A172
		public int Hresult { get; set; }

		// Token: 0x1700801B RID: 32795
		// (get) Token: 0x06019BD8 RID: 105432 RVA: 0x0093BF7B File Offset: 0x0093A17B
		// (set) Token: 0x06019BD9 RID: 105433 RVA: 0x0093BF83 File Offset: 0x0093A183
		public ulong Duration { get; set; }

		// Token: 0x1700801C RID: 32796
		// (get) Token: 0x06019BDA RID: 105434 RVA: 0x0093BF8C File Offset: 0x0093A18C
		// (set) Token: 0x06019BDB RID: 105435 RVA: 0x0093BF94 File Offset: 0x0093A194
		public string LinkedServerName { get; set; }

		// Token: 0x1700801D RID: 32797
		// (get) Token: 0x06019BDC RID: 105436 RVA: 0x0093BF9D File Offset: 0x0093A19D
		// (set) Token: 0x06019BDD RID: 105437 RVA: 0x0093BFA5 File Offset: 0x0093A1A5
		public string ProviderName { get; set; }

		// Token: 0x1700801E RID: 32798
		// (get) Token: 0x06019BDE RID: 105438 RVA: 0x0093BFAE File Offset: 0x0093A1AE
		// (set) Token: 0x06019BDF RID: 105439 RVA: 0x0093BFB6 File Offset: 0x0093A1B6
		public string MethodName { get; set; }

		// Token: 0x1700801F RID: 32799
		// (get) Token: 0x06019BE0 RID: 105440 RVA: 0x0093BFBF File Offset: 0x0093A1BF
		// (set) Token: 0x06019BE1 RID: 105441 RVA: 0x0093BFC7 File Offset: 0x0093A1C7
		public string Parameters { get; set; }

		// Token: 0x17008020 RID: 32800
		// (get) Token: 0x06019BE2 RID: 105442 RVA: 0x0093BFD0 File Offset: 0x0093A1D0
		public override string EventName
		{
			get
			{
				return "sqlserver.oledb_query_interface";
			}
		}

		// Token: 0x06019BE3 RID: 105443 RVA: 0x0093BFD8 File Offset: 0x0093A1D8
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.Opcode = (SqlserverEventOpcode)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.Hresult = Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.Duration = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 3:
				this.LinkedServerName = value;
				return;
			case 4:
				this.ProviderName = value;
				return;
			case 5:
				this.MethodName = value;
				return;
			case 6:
				this.Parameters = value;
				return;
			default:
				return;
			}
		}
	}
}
