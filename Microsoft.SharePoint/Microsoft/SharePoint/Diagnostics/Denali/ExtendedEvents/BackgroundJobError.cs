using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x0200287A RID: 10362
	internal sealed class BackgroundJobError : SqlDenaliExtendedEvent
	{
		// Token: 0x1700779A RID: 30618
		// (get) Token: 0x06018981 RID: 100737 RVA: 0x00928663 File Offset: 0x00926863
		// (set) Token: 0x06018982 RID: 100738 RVA: 0x0092866B File Offset: 0x0092686B
		public uint DatabaseId { get; set; }

		// Token: 0x1700779B RID: 30619
		// (get) Token: 0x06018983 RID: 100739 RVA: 0x00928674 File Offset: 0x00926874
		// (set) Token: 0x06018984 RID: 100740 RVA: 0x0092867C File Offset: 0x0092687C
		public int ObjectId { get; set; }

		// Token: 0x1700779C RID: 30620
		// (get) Token: 0x06018985 RID: 100741 RVA: 0x00928685 File Offset: 0x00926885
		// (set) Token: 0x06018986 RID: 100742 RVA: 0x0092868D File Offset: 0x0092688D
		public uint IndexId { get; set; }

		// Token: 0x1700779D RID: 30621
		// (get) Token: 0x06018987 RID: 100743 RVA: 0x00928696 File Offset: 0x00926896
		// (set) Token: 0x06018988 RID: 100744 RVA: 0x0092869E File Offset: 0x0092689E
		public SqlserverQpJobFailureType JobFailureType { get; set; }

		// Token: 0x1700779E RID: 30622
		// (get) Token: 0x06018989 RID: 100745 RVA: 0x009286A7 File Offset: 0x009268A7
		// (set) Token: 0x0601898A RID: 100746 RVA: 0x009286AF File Offset: 0x009268AF
		public int ErrorNumber { get; set; }

		// Token: 0x1700779F RID: 30623
		// (get) Token: 0x0601898B RID: 100747 RVA: 0x009286B8 File Offset: 0x009268B8
		// (set) Token: 0x0601898C RID: 100748 RVA: 0x009286C0 File Offset: 0x009268C0
		public int ErrorSeverity { get; set; }

		// Token: 0x170077A0 RID: 30624
		// (get) Token: 0x0601898D RID: 100749 RVA: 0x009286C9 File Offset: 0x009268C9
		// (set) Token: 0x0601898E RID: 100750 RVA: 0x009286D1 File Offset: 0x009268D1
		public int ErrorState { get; set; }

		// Token: 0x170077A1 RID: 30625
		// (get) Token: 0x0601898F RID: 100751 RVA: 0x009286DA File Offset: 0x009268DA
		// (set) Token: 0x06018990 RID: 100752 RVA: 0x009286E2 File Offset: 0x009268E2
		public int JobId { get; set; }

		// Token: 0x170077A2 RID: 30626
		// (get) Token: 0x06018991 RID: 100753 RVA: 0x009286EB File Offset: 0x009268EB
		// (set) Token: 0x06018992 RID: 100754 RVA: 0x009286F3 File Offset: 0x009268F3
		public SqlserverQpJobType JobType { get; set; }

		// Token: 0x170077A3 RID: 30627
		// (get) Token: 0x06018993 RID: 100755 RVA: 0x009286FC File Offset: 0x009268FC
		// (set) Token: 0x06018994 RID: 100756 RVA: 0x00928704 File Offset: 0x00926904
		public ulong Duration { get; set; }

		// Token: 0x170077A4 RID: 30628
		// (get) Token: 0x06018995 RID: 100757 RVA: 0x0092870D File Offset: 0x0092690D
		// (set) Token: 0x06018996 RID: 100758 RVA: 0x00928715 File Offset: 0x00926915
		public ushort Retries { get; set; }

		// Token: 0x170077A5 RID: 30629
		// (get) Token: 0x06018997 RID: 100759 RVA: 0x0092871E File Offset: 0x0092691E
		// (set) Token: 0x06018998 RID: 100760 RVA: 0x00928726 File Offset: 0x00926926
		public string DatabaseName { get; set; }

		// Token: 0x170077A6 RID: 30630
		// (get) Token: 0x06018999 RID: 100761 RVA: 0x0092872F File Offset: 0x0092692F
		public override string EventName
		{
			get
			{
				return "sqlserver.background_job_error";
			}
		}

		// Token: 0x0601899A RID: 100762 RVA: 0x00928738 File Offset: 0x00926938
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
				this.IndexId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 3:
				this.JobFailureType = (SqlserverQpJobFailureType)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 4:
				this.ErrorNumber = Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 5:
				this.ErrorSeverity = Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 6:
				this.ErrorState = Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 7:
				this.JobId = Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 8:
				this.JobType = (SqlserverQpJobType)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 9:
				this.Duration = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 10:
				this.Retries = Convert.ToUInt16(value, CultureInfo.InvariantCulture);
				return;
			case 11:
				this.DatabaseName = value;
				return;
			default:
				return;
			}
		}
	}
}
