using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x020029CC RID: 10700
	internal sealed class OledbDataRead : SqlDenaliExtendedEvent
	{
		// Token: 0x17008006 RID: 32774
		// (get) Token: 0x06019BAB RID: 105387 RVA: 0x0093BCEF File Offset: 0x00939EEF
		// (set) Token: 0x06019BAC RID: 105388 RVA: 0x0093BCF7 File Offset: 0x00939EF7
		public SqlserverEventOpcode Opcode { get; set; }

		// Token: 0x17008007 RID: 32775
		// (get) Token: 0x06019BAD RID: 105389 RVA: 0x0093BD00 File Offset: 0x00939F00
		// (set) Token: 0x06019BAE RID: 105390 RVA: 0x0093BD08 File Offset: 0x00939F08
		public int Hresult { get; set; }

		// Token: 0x17008008 RID: 32776
		// (get) Token: 0x06019BAF RID: 105391 RVA: 0x0093BD11 File Offset: 0x00939F11
		// (set) Token: 0x06019BB0 RID: 105392 RVA: 0x0093BD19 File Offset: 0x00939F19
		public ulong Duration { get; set; }

		// Token: 0x17008009 RID: 32777
		// (get) Token: 0x06019BB1 RID: 105393 RVA: 0x0093BD22 File Offset: 0x00939F22
		// (set) Token: 0x06019BB2 RID: 105394 RVA: 0x0093BD2A File Offset: 0x00939F2A
		public string LinkedServerName { get; set; }

		// Token: 0x1700800A RID: 32778
		// (get) Token: 0x06019BB3 RID: 105395 RVA: 0x0093BD33 File Offset: 0x00939F33
		// (set) Token: 0x06019BB4 RID: 105396 RVA: 0x0093BD3B File Offset: 0x00939F3B
		public string ProviderName { get; set; }

		// Token: 0x1700800B RID: 32779
		// (get) Token: 0x06019BB5 RID: 105397 RVA: 0x0093BD44 File Offset: 0x00939F44
		// (set) Token: 0x06019BB6 RID: 105398 RVA: 0x0093BD4C File Offset: 0x00939F4C
		public string MethodName { get; set; }

		// Token: 0x1700800C RID: 32780
		// (get) Token: 0x06019BB7 RID: 105399 RVA: 0x0093BD55 File Offset: 0x00939F55
		// (set) Token: 0x06019BB8 RID: 105400 RVA: 0x0093BD5D File Offset: 0x00939F5D
		public string Parameters { get; set; }

		// Token: 0x1700800D RID: 32781
		// (get) Token: 0x06019BB9 RID: 105401 RVA: 0x0093BD66 File Offset: 0x00939F66
		public override string EventName
		{
			get
			{
				return "sqlserver.oledb_data_read";
			}
		}

		// Token: 0x06019BBA RID: 105402 RVA: 0x0093BD70 File Offset: 0x00939F70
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
