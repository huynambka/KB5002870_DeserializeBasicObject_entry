using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x0200288B RID: 10379
	internal sealed class BrokerDialogTransmissionBodyDequeue : SqlDenaliExtendedEvent
	{
		// Token: 0x170077F4 RID: 30708
		// (get) Token: 0x06018A46 RID: 100934 RVA: 0x0092933B File Offset: 0x0092753B
		// (set) Token: 0x06018A47 RID: 100935 RVA: 0x00929343 File Offset: 0x00927543
		public ulong MessageReference { get; set; }

		// Token: 0x170077F5 RID: 30709
		// (get) Token: 0x06018A48 RID: 100936 RVA: 0x0092934C File Offset: 0x0092754C
		public override string EventName
		{
			get
			{
				return "sqlserver.broker_dialog_transmission_body_dequeue";
			}
		}

		// Token: 0x06018A49 RID: 100937 RVA: 0x00929354 File Offset: 0x00927554
		public override void SetData(int id, string value)
		{
			if (id != 0)
			{
				return;
			}
			this.MessageReference = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
		}
	}
}
