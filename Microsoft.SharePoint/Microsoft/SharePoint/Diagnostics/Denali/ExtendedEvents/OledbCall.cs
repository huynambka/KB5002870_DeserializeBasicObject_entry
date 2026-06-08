using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x020029CB RID: 10699
	internal sealed class OledbCall : SqlDenaliExtendedEvent
	{
		// Token: 0x17007FFE RID: 32766
		// (get) Token: 0x06019B9A RID: 105370 RVA: 0x0093BBDF File Offset: 0x00939DDF
		// (set) Token: 0x06019B9B RID: 105371 RVA: 0x0093BBE7 File Offset: 0x00939DE7
		public SqlserverEventOpcode Opcode { get; set; }

		// Token: 0x17007FFF RID: 32767
		// (get) Token: 0x06019B9C RID: 105372 RVA: 0x0093BBF0 File Offset: 0x00939DF0
		// (set) Token: 0x06019B9D RID: 105373 RVA: 0x0093BBF8 File Offset: 0x00939DF8
		public int Hresult { get; set; }

		// Token: 0x17008000 RID: 32768
		// (get) Token: 0x06019B9E RID: 105374 RVA: 0x0093BC01 File Offset: 0x00939E01
		// (set) Token: 0x06019B9F RID: 105375 RVA: 0x0093BC09 File Offset: 0x00939E09
		public ulong Duration { get; set; }

		// Token: 0x17008001 RID: 32769
		// (get) Token: 0x06019BA0 RID: 105376 RVA: 0x0093BC12 File Offset: 0x00939E12
		// (set) Token: 0x06019BA1 RID: 105377 RVA: 0x0093BC1A File Offset: 0x00939E1A
		public string LinkedServerName { get; set; }

		// Token: 0x17008002 RID: 32770
		// (get) Token: 0x06019BA2 RID: 105378 RVA: 0x0093BC23 File Offset: 0x00939E23
		// (set) Token: 0x06019BA3 RID: 105379 RVA: 0x0093BC2B File Offset: 0x00939E2B
		public string ProviderName { get; set; }

		// Token: 0x17008003 RID: 32771
		// (get) Token: 0x06019BA4 RID: 105380 RVA: 0x0093BC34 File Offset: 0x00939E34
		// (set) Token: 0x06019BA5 RID: 105381 RVA: 0x0093BC3C File Offset: 0x00939E3C
		public string MethodName { get; set; }

		// Token: 0x17008004 RID: 32772
		// (get) Token: 0x06019BA6 RID: 105382 RVA: 0x0093BC45 File Offset: 0x00939E45
		// (set) Token: 0x06019BA7 RID: 105383 RVA: 0x0093BC4D File Offset: 0x00939E4D
		public string Parameters { get; set; }

		// Token: 0x17008005 RID: 32773
		// (get) Token: 0x06019BA8 RID: 105384 RVA: 0x0093BC56 File Offset: 0x00939E56
		public override string EventName
		{
			get
			{
				return "sqlserver.oledb_call";
			}
		}

		// Token: 0x06019BA9 RID: 105385 RVA: 0x0093BC60 File Offset: 0x00939E60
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
