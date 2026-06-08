using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002831 RID: 10289
	internal sealed class AssertFired : SqlDenaliExtendedEvent
	{
		// Token: 0x17007599 RID: 30105
		// (get) Token: 0x06018536 RID: 99638 RVA: 0x00923C8D File Offset: 0x00921E8D
		// (set) Token: 0x06018537 RID: 99639 RVA: 0x00923C95 File Offset: 0x00921E95
		public SqlosAssertType AssertType { get; set; }

		// Token: 0x1700759A RID: 30106
		// (get) Token: 0x06018538 RID: 99640 RVA: 0x00923C9E File Offset: 0x00921E9E
		// (set) Token: 0x06018539 RID: 99641 RVA: 0x00923CA6 File Offset: 0x00921EA6
		public uint LineNumber { get; set; }

		// Token: 0x1700759B RID: 30107
		// (get) Token: 0x0601853A RID: 99642 RVA: 0x00923CAF File Offset: 0x00921EAF
		// (set) Token: 0x0601853B RID: 99643 RVA: 0x00923CB7 File Offset: 0x00921EB7
		public string Expression { get; set; }

		// Token: 0x1700759C RID: 30108
		// (get) Token: 0x0601853C RID: 99644 RVA: 0x00923CC0 File Offset: 0x00921EC0
		// (set) Token: 0x0601853D RID: 99645 RVA: 0x00923CC8 File Offset: 0x00921EC8
		public string FilePath { get; set; }

		// Token: 0x1700759D RID: 30109
		// (get) Token: 0x0601853E RID: 99646 RVA: 0x00923CD1 File Offset: 0x00921ED1
		// (set) Token: 0x0601853F RID: 99647 RVA: 0x00923CD9 File Offset: 0x00921ED9
		public string Description { get; set; }

		// Token: 0x1700759E RID: 30110
		// (get) Token: 0x06018540 RID: 99648 RVA: 0x00923CE2 File Offset: 0x00921EE2
		public override string EventName
		{
			get
			{
				return "sqlos.assert_fired";
			}
		}

		// Token: 0x06018541 RID: 99649 RVA: 0x00923CEC File Offset: 0x00921EEC
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.AssertType = (SqlosAssertType)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.LineNumber = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.Expression = value;
				return;
			case 3:
				this.FilePath = value;
				return;
			case 4:
				this.Description = value;
				return;
			default:
				return;
			}
		}
	}
}
