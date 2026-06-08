using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x020029E2 RID: 10722
	internal sealed class PreloginTraceid : SqlDenaliExtendedEvent
	{
		// Token: 0x170080BD RID: 32957
		// (get) Token: 0x06019D2F RID: 105775 RVA: 0x0093D797 File Offset: 0x0093B997
		// (set) Token: 0x06019D30 RID: 105776 RVA: 0x0093D79F File Offset: 0x0093B99F
		public uint ClientSequence { get; set; }

		// Token: 0x170080BE RID: 32958
		// (get) Token: 0x06019D31 RID: 105777 RVA: 0x0093D7A8 File Offset: 0x0093B9A8
		// (set) Token: 0x06019D32 RID: 105778 RVA: 0x0093D7B0 File Offset: 0x0093B9B0
		public Guid ClientConnectionId { get; set; }

		// Token: 0x170080BF RID: 32959
		// (get) Token: 0x06019D33 RID: 105779 RVA: 0x0093D7B9 File Offset: 0x0093B9B9
		// (set) Token: 0x06019D34 RID: 105780 RVA: 0x0093D7C1 File Offset: 0x0093B9C1
		public Guid ClientActivityId { get; set; }

		// Token: 0x170080C0 RID: 32960
		// (get) Token: 0x06019D35 RID: 105781 RVA: 0x0093D7CA File Offset: 0x0093B9CA
		public override string EventName
		{
			get
			{
				return "sqlserver.prelogin_traceid";
			}
		}

		// Token: 0x06019D36 RID: 105782 RVA: 0x0093D7D4 File Offset: 0x0093B9D4
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.ClientSequence = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.ClientConnectionId = Guid.Parse(value);
				return;
			case 2:
				this.ClientActivityId = Guid.Parse(value);
				return;
			default:
				return;
			}
		}
	}
}
