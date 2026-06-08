using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x020028BB RID: 10427
	internal sealed class ChangeTrackingCleanup : SqlDenaliExtendedEvent
	{
		// Token: 0x17007947 RID: 31047
		// (get) Token: 0x06018D1C RID: 101660 RVA: 0x0092C3B9 File Offset: 0x0092A5B9
		// (set) Token: 0x06018D1D RID: 101661 RVA: 0x0092C3C1 File Offset: 0x0092A5C1
		public uint DatabaseId { get; set; }

		// Token: 0x17007948 RID: 31048
		// (get) Token: 0x06018D1E RID: 101662 RVA: 0x0092C3CA File Offset: 0x0092A5CA
		// (set) Token: 0x06018D1F RID: 101663 RVA: 0x0092C3D2 File Offset: 0x0092A5D2
		public int ObjectId { get; set; }

		// Token: 0x17007949 RID: 31049
		// (get) Token: 0x06018D20 RID: 101664 RVA: 0x0092C3DB File Offset: 0x0092A5DB
		// (set) Token: 0x06018D21 RID: 101665 RVA: 0x0092C3E3 File Offset: 0x0092A5E3
		public uint Status { get; set; }

		// Token: 0x1700794A RID: 31050
		// (get) Token: 0x06018D22 RID: 101666 RVA: 0x0092C3EC File Offset: 0x0092A5EC
		// (set) Token: 0x06018D23 RID: 101667 RVA: 0x0092C3F4 File Offset: 0x0092A5F4
		public SqlserverChangeTrackingStatusId CleanupId { get; set; }

		// Token: 0x1700794B RID: 31051
		// (get) Token: 0x06018D24 RID: 101668 RVA: 0x0092C3FD File Offset: 0x0092A5FD
		// (set) Token: 0x06018D25 RID: 101669 RVA: 0x0092C405 File Offset: 0x0092A605
		public string Value { get; set; }

		// Token: 0x1700794C RID: 31052
		// (get) Token: 0x06018D26 RID: 101670 RVA: 0x0092C40E File Offset: 0x0092A60E
		public override string EventName
		{
			get
			{
				return "sqlserver.change_tracking_cleanup";
			}
		}

		// Token: 0x06018D27 RID: 101671 RVA: 0x0092C418 File Offset: 0x0092A618
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.DatabaseId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.ObjectId = Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.Status = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 3:
				this.CleanupId = (SqlserverChangeTrackingStatusId)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 4:
				this.Value = value;
				return;
			default:
				return;
			}
		}
	}
}
