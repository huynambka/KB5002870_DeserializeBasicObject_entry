using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x020029AA RID: 10666
	internal sealed class Login : SqlDenaliExtendedEvent
	{
		// Token: 0x17007F35 RID: 32565
		// (get) Token: 0x060199E7 RID: 104935 RVA: 0x00939EF5 File Offset: 0x009380F5
		// (set) Token: 0x060199E8 RID: 104936 RVA: 0x00939EFD File Offset: 0x009380FD
		public bool IsCached { get; set; }

		// Token: 0x17007F36 RID: 32566
		// (get) Token: 0x060199E9 RID: 104937 RVA: 0x00939F06 File Offset: 0x00938106
		// (set) Token: 0x060199EA RID: 104938 RVA: 0x00939F0E File Offset: 0x0093810E
		public bool IsDac { get; set; }

		// Token: 0x17007F37 RID: 32567
		// (get) Token: 0x060199EB RID: 104939 RVA: 0x00939F17 File Offset: 0x00938117
		// (set) Token: 0x060199EC RID: 104940 RVA: 0x00939F1F File Offset: 0x0093811F
		public uint DatabaseId { get; set; }

		// Token: 0x17007F38 RID: 32568
		// (get) Token: 0x060199ED RID: 104941 RVA: 0x00939F28 File Offset: 0x00938128
		// (set) Token: 0x060199EE RID: 104942 RVA: 0x00939F30 File Offset: 0x00938130
		public uint PacketSize { get; set; }

		// Token: 0x17007F39 RID: 32569
		// (get) Token: 0x060199EF RID: 104943 RVA: 0x00939F39 File Offset: 0x00938139
		// (set) Token: 0x060199F0 RID: 104944 RVA: 0x00939F41 File Offset: 0x00938141
		public byte[] Options { get; set; }

		// Token: 0x17007F3A RID: 32570
		// (get) Token: 0x060199F1 RID: 104945 RVA: 0x00939F4A File Offset: 0x0093814A
		// (set) Token: 0x060199F2 RID: 104946 RVA: 0x00939F52 File Offset: 0x00938152
		public string OptionsText { get; set; }

		// Token: 0x17007F3B RID: 32571
		// (get) Token: 0x060199F3 RID: 104947 RVA: 0x00939F5B File Offset: 0x0093815B
		// (set) Token: 0x060199F4 RID: 104948 RVA: 0x00939F63 File Offset: 0x00938163
		public string DatabaseName { get; set; }

		// Token: 0x17007F3C RID: 32572
		// (get) Token: 0x060199F5 RID: 104949 RVA: 0x00939F6C File Offset: 0x0093816C
		public override string EventName
		{
			get
			{
				return "sqlserver.login";
			}
		}

		// Token: 0x060199F6 RID: 104950 RVA: 0x00939F74 File Offset: 0x00938174
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.IsCached = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.IsDac = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.DatabaseId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 3:
				this.PacketSize = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 4:
				this.Options = SqlExtendedEvent.ConvertStringToByteArray(value);
				return;
			case 5:
				this.OptionsText = value;
				return;
			case 6:
				this.DatabaseName = value;
				return;
			default:
				return;
			}
		}
	}
}
