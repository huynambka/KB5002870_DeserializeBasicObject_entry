using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x0200295C RID: 10588
	internal sealed class HadrFilestreamMessageFileRequest : SqlDenaliExtendedEvent
	{
		// Token: 0x17007CBA RID: 31930
		// (get) Token: 0x060194A3 RID: 103587 RVA: 0x009341D5 File Offset: 0x009323D5
		// (set) Token: 0x060194A4 RID: 103588 RVA: 0x009341DD File Offset: 0x009323DD
		public ulong SequenceNumber { get; set; }

		// Token: 0x17007CBB RID: 31931
		// (get) Token: 0x060194A5 RID: 103589 RVA: 0x009341E6 File Offset: 0x009323E6
		// (set) Token: 0x060194A6 RID: 103590 RVA: 0x009341EE File Offset: 0x009323EE
		public ulong ScanGeneration { get; set; }

		// Token: 0x17007CBC RID: 31932
		// (get) Token: 0x060194A7 RID: 103591 RVA: 0x009341F7 File Offset: 0x009323F7
		// (set) Token: 0x060194A8 RID: 103592 RVA: 0x009341FF File Offset: 0x009323FF
		public uint MessageSize { get; set; }

		// Token: 0x17007CBD RID: 31933
		// (get) Token: 0x060194A9 RID: 103593 RVA: 0x00934208 File Offset: 0x00932408
		// (set) Token: 0x060194AA RID: 103594 RVA: 0x00934210 File Offset: 0x00932410
		public int RootId { get; set; }

		// Token: 0x17007CBE RID: 31934
		// (get) Token: 0x060194AB RID: 103595 RVA: 0x00934219 File Offset: 0x00932419
		// (set) Token: 0x060194AC RID: 103596 RVA: 0x00934221 File Offset: 0x00932421
		public bool EolRequested { get; set; }

		// Token: 0x17007CBF RID: 31935
		// (get) Token: 0x060194AD RID: 103597 RVA: 0x0093422A File Offset: 0x0093242A
		// (set) Token: 0x060194AE RID: 103598 RVA: 0x00934232 File Offset: 0x00932432
		public string FilePath { get; set; }

		// Token: 0x17007CC0 RID: 31936
		// (get) Token: 0x060194AF RID: 103599 RVA: 0x0093423B File Offset: 0x0093243B
		public override string EventName
		{
			get
			{
				return "sqlserver.hadr_filestream_message_file_request";
			}
		}

		// Token: 0x060194B0 RID: 103600 RVA: 0x00934244 File Offset: 0x00932444
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.SequenceNumber = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.ScanGeneration = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.MessageSize = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 3:
				this.RootId = Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 4:
				this.EolRequested = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
				return;
			case 5:
				this.FilePath = value;
				return;
			default:
				return;
			}
		}
	}
}
