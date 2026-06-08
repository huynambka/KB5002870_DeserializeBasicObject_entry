using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x0200281D RID: 10269
	internal sealed class FiletableApplicationError : SqlDenaliExtendedEvent
	{
		// Token: 0x17007497 RID: 29847
		// (get) Token: 0x0601831E RID: 99102 RVA: 0x0092170F File Offset: 0x0091F90F
		// (set) Token: 0x0601831F RID: 99103 RVA: 0x00921717 File Offset: 0x0091F917
		public uint CorrelationProcessId { get; set; }

		// Token: 0x17007498 RID: 29848
		// (get) Token: 0x06018320 RID: 99104 RVA: 0x00921720 File Offset: 0x0091F920
		// (set) Token: 0x06018321 RID: 99105 RVA: 0x00921728 File Offset: 0x0091F928
		public uint CorrelationThreadId { get; set; }

		// Token: 0x17007499 RID: 29849
		// (get) Token: 0x06018322 RID: 99106 RVA: 0x00921731 File Offset: 0x0091F931
		// (set) Token: 0x06018323 RID: 99107 RVA: 0x00921739 File Offset: 0x0091F939
		public uint CorrelationHandleId { get; set; }

		// Token: 0x1700749A RID: 29850
		// (get) Token: 0x06018324 RID: 99108 RVA: 0x00921742 File Offset: 0x0091F942
		// (set) Token: 0x06018325 RID: 99109 RVA: 0x0092174A File Offset: 0x0091F94A
		public uint CorrelationIrpId { get; set; }

		// Token: 0x1700749B RID: 29851
		// (get) Token: 0x06018326 RID: 99110 RVA: 0x00921753 File Offset: 0x0091F953
		// (set) Token: 0x06018327 RID: 99111 RVA: 0x0092175B File Offset: 0x0091F95B
		public uint CorrelationRequestId { get; set; }

		// Token: 0x1700749C RID: 29852
		// (get) Token: 0x06018328 RID: 99112 RVA: 0x00921764 File Offset: 0x0091F964
		// (set) Token: 0x06018329 RID: 99113 RVA: 0x0092176C File Offset: 0x0091F96C
		public uint FileContext { get; set; }

		// Token: 0x1700749D RID: 29853
		// (get) Token: 0x0601832A RID: 99114 RVA: 0x00921775 File Offset: 0x0091F975
		// (set) Token: 0x0601832B RID: 99115 RVA: 0x0092177D File Offset: 0x0091F97D
		public ulong Duration { get; set; }

		// Token: 0x1700749E RID: 29854
		// (get) Token: 0x0601832C RID: 99116 RVA: 0x00921786 File Offset: 0x0091F986
		// (set) Token: 0x0601832D RID: 99117 RVA: 0x0092178E File Offset: 0x0091F98E
		public DateTime StartTimestamp { get; set; }

		// Token: 0x1700749F RID: 29855
		// (get) Token: 0x0601832E RID: 99118 RVA: 0x00921797 File Offset: 0x0091F997
		// (set) Token: 0x0601832F RID: 99119 RVA: 0x0092179F File Offset: 0x0091F99F
		public DateTime EndTimestamp { get; set; }

		// Token: 0x170074A0 RID: 29856
		// (get) Token: 0x06018330 RID: 99120 RVA: 0x009217A8 File Offset: 0x0091F9A8
		// (set) Token: 0x06018331 RID: 99121 RVA: 0x009217B0 File Offset: 0x0091F9B0
		public FilestreamFiletableApplicationErrorType ErrorType { get; set; }

		// Token: 0x170074A1 RID: 29857
		// (get) Token: 0x06018332 RID: 99122 RVA: 0x009217B9 File Offset: 0x0091F9B9
		// (set) Token: 0x06018333 RID: 99123 RVA: 0x009217C1 File Offset: 0x0091F9C1
		public uint Hresult { get; set; }

		// Token: 0x170074A2 RID: 29858
		// (get) Token: 0x06018334 RID: 99124 RVA: 0x009217CA File Offset: 0x0091F9CA
		// (set) Token: 0x06018335 RID: 99125 RVA: 0x009217D2 File Offset: 0x0091F9D2
		public string ErrorString { get; set; }

		// Token: 0x170074A3 RID: 29859
		// (get) Token: 0x06018336 RID: 99126 RVA: 0x009217DB File Offset: 0x0091F9DB
		public override string EventName
		{
			get
			{
				return "filestream.filetable_application_error";
			}
		}

		// Token: 0x06018337 RID: 99127 RVA: 0x009217E4 File Offset: 0x0091F9E4
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.CorrelationProcessId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.CorrelationThreadId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.CorrelationHandleId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 3:
				this.CorrelationIrpId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 4:
				this.CorrelationRequestId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 5:
				this.FileContext = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 6:
				this.Duration = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 7:
				this.StartTimestamp = Convert.ToDateTime(value, CultureInfo.InvariantCulture);
				return;
			case 8:
				this.EndTimestamp = Convert.ToDateTime(value, CultureInfo.InvariantCulture);
				return;
			case 9:
				this.ErrorType = (FilestreamFiletableApplicationErrorType)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 10:
				this.Hresult = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 11:
				this.ErrorString = value;
				return;
			default:
				return;
			}
		}
	}
}
