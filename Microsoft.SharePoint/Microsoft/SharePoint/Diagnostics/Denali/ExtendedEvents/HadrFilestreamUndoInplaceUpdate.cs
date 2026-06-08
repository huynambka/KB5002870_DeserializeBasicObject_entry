using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x0200295F RID: 10591
	internal sealed class HadrFilestreamUndoInplaceUpdate : SqlDenaliExtendedEvent
	{
		// Token: 0x17007CCE RID: 31950
		// (get) Token: 0x060194CE RID: 103630 RVA: 0x009344B3 File Offset: 0x009326B3
		// (set) Token: 0x060194CF RID: 103631 RVA: 0x009344BB File Offset: 0x009326BB
		public uint DatabaseId { get; set; }

		// Token: 0x17007CCF RID: 31951
		// (get) Token: 0x060194D0 RID: 103632 RVA: 0x009344C4 File Offset: 0x009326C4
		// (set) Token: 0x060194D1 RID: 103633 RVA: 0x009344CC File Offset: 0x009326CC
		public int RootId { get; set; }

		// Token: 0x17007CD0 RID: 31952
		// (get) Token: 0x060194D2 RID: 103634 RVA: 0x009344D5 File Offset: 0x009326D5
		// (set) Token: 0x060194D3 RID: 103635 RVA: 0x009344DD File Offset: 0x009326DD
		public string TransactionId { get; set; }

		// Token: 0x17007CD1 RID: 31953
		// (get) Token: 0x060194D4 RID: 103636 RVA: 0x009344E6 File Offset: 0x009326E6
		// (set) Token: 0x060194D5 RID: 103637 RVA: 0x009344EE File Offset: 0x009326EE
		public string FilePath { get; set; }

		// Token: 0x17007CD2 RID: 31954
		// (get) Token: 0x060194D6 RID: 103638 RVA: 0x009344F7 File Offset: 0x009326F7
		public override string EventName
		{
			get
			{
				return "sqlserver.hadr_filestream_undo_inplace_update";
			}
		}

		// Token: 0x060194D7 RID: 103639 RVA: 0x00934500 File Offset: 0x00932700
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.DatabaseId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.RootId = Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.TransactionId = value;
				return;
			case 3:
				this.FilePath = value;
				return;
			default:
				return;
			}
		}
	}
}
