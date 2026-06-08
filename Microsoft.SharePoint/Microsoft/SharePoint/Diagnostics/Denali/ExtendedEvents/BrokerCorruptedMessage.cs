using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x0200288A RID: 10378
	internal sealed class BrokerCorruptedMessage : SqlDenaliExtendedEvent
	{
		// Token: 0x170077EF RID: 30703
		// (get) Token: 0x06018A3B RID: 100923 RVA: 0x00929284 File Offset: 0x00927484
		// (set) Token: 0x06018A3C RID: 100924 RVA: 0x0092928C File Offset: 0x0092748C
		public int ErrorNumber { get; set; }

		// Token: 0x170077F0 RID: 30704
		// (get) Token: 0x06018A3D RID: 100925 RVA: 0x00929295 File Offset: 0x00927495
		// (set) Token: 0x06018A3E RID: 100926 RVA: 0x0092929D File Offset: 0x0092749D
		public int ErrorSeverity { get; set; }

		// Token: 0x170077F1 RID: 30705
		// (get) Token: 0x06018A3F RID: 100927 RVA: 0x009292A6 File Offset: 0x009274A6
		// (set) Token: 0x06018A40 RID: 100928 RVA: 0x009292AE File Offset: 0x009274AE
		public int ErrorState { get; set; }

		// Token: 0x170077F2 RID: 30706
		// (get) Token: 0x06018A41 RID: 100929 RVA: 0x009292B7 File Offset: 0x009274B7
		// (set) Token: 0x06018A42 RID: 100930 RVA: 0x009292BF File Offset: 0x009274BF
		public string CorruptionDescription { get; set; }

		// Token: 0x170077F3 RID: 30707
		// (get) Token: 0x06018A43 RID: 100931 RVA: 0x009292C8 File Offset: 0x009274C8
		public override string EventName
		{
			get
			{
				return "sqlserver.broker_corrupted_message";
			}
		}

		// Token: 0x06018A44 RID: 100932 RVA: 0x009292D0 File Offset: 0x009274D0
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.ErrorNumber = Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.ErrorSeverity = Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.ErrorState = Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 3:
				this.CorruptionDescription = value;
				return;
			default:
				return;
			}
		}
	}
}
