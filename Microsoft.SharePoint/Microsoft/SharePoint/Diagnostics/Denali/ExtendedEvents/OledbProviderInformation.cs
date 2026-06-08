using System;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x020029CE RID: 10702
	internal sealed class OledbProviderInformation : SqlDenaliExtendedEvent
	{
		// Token: 0x17008015 RID: 32789
		// (get) Token: 0x06019BCB RID: 105419 RVA: 0x0093BEDB File Offset: 0x0093A0DB
		// (set) Token: 0x06019BCC RID: 105420 RVA: 0x0093BEE3 File Offset: 0x0093A0E3
		public string LinkedServerName { get; set; }

		// Token: 0x17008016 RID: 32790
		// (get) Token: 0x06019BCD RID: 105421 RVA: 0x0093BEEC File Offset: 0x0093A0EC
		// (set) Token: 0x06019BCE RID: 105422 RVA: 0x0093BEF4 File Offset: 0x0093A0F4
		public string ProviderName { get; set; }

		// Token: 0x17008017 RID: 32791
		// (get) Token: 0x06019BCF RID: 105423 RVA: 0x0093BEFD File Offset: 0x0093A0FD
		// (set) Token: 0x06019BD0 RID: 105424 RVA: 0x0093BF05 File Offset: 0x0093A105
		public string Properties { get; set; }

		// Token: 0x17008018 RID: 32792
		// (get) Token: 0x06019BD1 RID: 105425 RVA: 0x0093BF0E File Offset: 0x0093A10E
		public override string EventName
		{
			get
			{
				return "sqlserver.oledb_provider_information";
			}
		}

		// Token: 0x06019BD2 RID: 105426 RVA: 0x0093BF18 File Offset: 0x0093A118
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.LinkedServerName = value;
				return;
			case 1:
				this.ProviderName = value;
				return;
			case 2:
				this.Properties = value;
				return;
			default:
				return;
			}
		}
	}
}
