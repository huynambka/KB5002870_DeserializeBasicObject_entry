using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x0200296F RID: 10607
	internal sealed class HadrWsfcChangeNotifierStartAgSpecificNotifications : SqlDenaliExtendedEvent
	{
		// Token: 0x17007D1F RID: 32031
		// (get) Token: 0x06019580 RID: 103808 RVA: 0x0093503D File Offset: 0x0093323D
		// (set) Token: 0x06019581 RID: 103809 RVA: 0x00935045 File Offset: 0x00933245
		public ulong NotificationKey { get; set; }

		// Token: 0x17007D20 RID: 32032
		// (get) Token: 0x06019582 RID: 103810 RVA: 0x0093504E File Offset: 0x0093324E
		// (set) Token: 0x06019583 RID: 103811 RVA: 0x00935056 File Offset: 0x00933256
		public string AvailabilityGroupId { get; set; }

		// Token: 0x17007D21 RID: 32033
		// (get) Token: 0x06019584 RID: 103812 RVA: 0x0093505F File Offset: 0x0093325F
		public override string EventName
		{
			get
			{
				return "sqlserver.hadr_wsfc_change_notifier_start_ag_specific_notifications";
			}
		}

		// Token: 0x06019585 RID: 103813 RVA: 0x00935068 File Offset: 0x00933268
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.NotificationKey = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.AvailabilityGroupId = value;
				return;
			default:
				return;
			}
		}
	}
}
