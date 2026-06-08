using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x0200288C RID: 10380
	internal sealed class BrokerDialogTransmissionBodyEnqueue : SqlDenaliExtendedEvent
	{
		// Token: 0x170077F6 RID: 30710
		// (get) Token: 0x06018A4B RID: 100939 RVA: 0x00929381 File Offset: 0x00927581
		// (set) Token: 0x06018A4C RID: 100940 RVA: 0x00929389 File Offset: 0x00927589
		public ulong MessageReference { get; set; }

		// Token: 0x170077F7 RID: 30711
		// (get) Token: 0x06018A4D RID: 100941 RVA: 0x00929392 File Offset: 0x00927592
		// (set) Token: 0x06018A4E RID: 100942 RVA: 0x0092939A File Offset: 0x0092759A
		public uint MessageReferenceCount { get; set; }

		// Token: 0x170077F8 RID: 30712
		// (get) Token: 0x06018A4F RID: 100943 RVA: 0x009293A3 File Offset: 0x009275A3
		public override string EventName
		{
			get
			{
				return "sqlserver.broker_dialog_transmission_body_enqueue";
			}
		}

		// Token: 0x06018A50 RID: 100944 RVA: 0x009293AC File Offset: 0x009275AC
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.MessageReference = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.MessageReferenceCount = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			default:
				return;
			}
		}
	}
}
