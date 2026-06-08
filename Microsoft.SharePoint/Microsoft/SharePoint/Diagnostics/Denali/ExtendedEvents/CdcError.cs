using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x020028B9 RID: 10425
	internal sealed class CdcError : SqlDenaliExtendedEvent
	{
		// Token: 0x17007927 RID: 31015
		// (get) Token: 0x06018CDA RID: 101594 RVA: 0x0092BF41 File Offset: 0x0092A141
		// (set) Token: 0x06018CDB RID: 101595 RVA: 0x0092BF49 File Offset: 0x0092A149
		public uint SessionId { get; set; }

		// Token: 0x17007928 RID: 31016
		// (get) Token: 0x06018CDC RID: 101596 RVA: 0x0092BF52 File Offset: 0x0092A152
		// (set) Token: 0x06018CDD RID: 101597 RVA: 0x0092BF5A File Offset: 0x0092A15A
		public int PhaseNumber { get; set; }

		// Token: 0x17007929 RID: 31017
		// (get) Token: 0x06018CDE RID: 101598 RVA: 0x0092BF63 File Offset: 0x0092A163
		// (set) Token: 0x06018CDF RID: 101599 RVA: 0x0092BF6B File Offset: 0x0092A16B
		public int ErrorNumber { get; set; }

		// Token: 0x1700792A RID: 31018
		// (get) Token: 0x06018CE0 RID: 101600 RVA: 0x0092BF74 File Offset: 0x0092A174
		// (set) Token: 0x06018CE1 RID: 101601 RVA: 0x0092BF7C File Offset: 0x0092A17C
		public int ErrorSeverity { get; set; }

		// Token: 0x1700792B RID: 31019
		// (get) Token: 0x06018CE2 RID: 101602 RVA: 0x0092BF85 File Offset: 0x0092A185
		// (set) Token: 0x06018CE3 RID: 101603 RVA: 0x0092BF8D File Offset: 0x0092A18D
		public int ErrorState { get; set; }

		// Token: 0x1700792C RID: 31020
		// (get) Token: 0x06018CE4 RID: 101604 RVA: 0x0092BF96 File Offset: 0x0092A196
		// (set) Token: 0x06018CE5 RID: 101605 RVA: 0x0092BF9E File Offset: 0x0092A19E
		public DateTime EntryTime { get; set; }

		// Token: 0x1700792D RID: 31021
		// (get) Token: 0x06018CE6 RID: 101606 RVA: 0x0092BFA7 File Offset: 0x0092A1A7
		// (set) Token: 0x06018CE7 RID: 101607 RVA: 0x0092BFAF File Offset: 0x0092A1AF
		public string ErrorMessage { get; set; }

		// Token: 0x1700792E RID: 31022
		// (get) Token: 0x06018CE8 RID: 101608 RVA: 0x0092BFB8 File Offset: 0x0092A1B8
		// (set) Token: 0x06018CE9 RID: 101609 RVA: 0x0092BFC0 File Offset: 0x0092A1C0
		public string StartLsn { get; set; }

		// Token: 0x1700792F RID: 31023
		// (get) Token: 0x06018CEA RID: 101610 RVA: 0x0092BFC9 File Offset: 0x0092A1C9
		// (set) Token: 0x06018CEB RID: 101611 RVA: 0x0092BFD1 File Offset: 0x0092A1D1
		public string BeginLsn { get; set; }

		// Token: 0x17007930 RID: 31024
		// (get) Token: 0x06018CEC RID: 101612 RVA: 0x0092BFDA File Offset: 0x0092A1DA
		// (set) Token: 0x06018CED RID: 101613 RVA: 0x0092BFE2 File Offset: 0x0092A1E2
		public string SequenceValue { get; set; }

		// Token: 0x17007931 RID: 31025
		// (get) Token: 0x06018CEE RID: 101614 RVA: 0x0092BFEB File Offset: 0x0092A1EB
		public override string EventName
		{
			get
			{
				return "sqlserver.cdc_error";
			}
		}

		// Token: 0x06018CEF RID: 101615 RVA: 0x0092BFF4 File Offset: 0x0092A1F4
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.SessionId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.PhaseNumber = Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.ErrorNumber = Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 3:
				this.ErrorSeverity = Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 4:
				this.ErrorState = Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 5:
				this.EntryTime = Convert.ToDateTime(value, CultureInfo.InvariantCulture);
				return;
			case 6:
				this.ErrorMessage = value;
				return;
			case 7:
				this.StartLsn = value;
				return;
			case 8:
				this.BeginLsn = value;
				return;
			case 9:
				this.SequenceValue = value;
				return;
			default:
				return;
			}
		}
	}
}
