using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002A33 RID: 10803
	internal sealed class RedoSingleRecord : SqlDenaliExtendedEvent
	{
		// Token: 0x17008234 RID: 33332
		// (get) Token: 0x0601A06E RID: 106606 RVA: 0x00940D75 File Offset: 0x0093EF75
		// (set) Token: 0x0601A06F RID: 106607 RVA: 0x00940D7D File Offset: 0x0093EF7D
		public uint DatabaseId { get; set; }

		// Token: 0x17008235 RID: 33333
		// (get) Token: 0x0601A070 RID: 106608 RVA: 0x00940D86 File Offset: 0x0093EF86
		// (set) Token: 0x0601A071 RID: 106609 RVA: 0x00940D8E File Offset: 0x0093EF8E
		public ulong LogBlockId { get; set; }

		// Token: 0x17008236 RID: 33334
		// (get) Token: 0x0601A072 RID: 106610 RVA: 0x00940D97 File Offset: 0x0093EF97
		// (set) Token: 0x0601A073 RID: 106611 RVA: 0x00940D9F File Offset: 0x0093EF9F
		public uint SlotId { get; set; }

		// Token: 0x17008237 RID: 33335
		// (get) Token: 0x0601A074 RID: 106612 RVA: 0x00940DA8 File Offset: 0x0093EFA8
		// (set) Token: 0x0601A075 RID: 106613 RVA: 0x00940DB0 File Offset: 0x0093EFB0
		public uint LogOpId { get; set; }

		// Token: 0x17008238 RID: 33336
		// (get) Token: 0x0601A076 RID: 106614 RVA: 0x00940DB9 File Offset: 0x0093EFB9
		// (set) Token: 0x0601A077 RID: 106615 RVA: 0x00940DC1 File Offset: 0x0093EFC1
		public string LogOpName { get; set; }

		// Token: 0x17008239 RID: 33337
		// (get) Token: 0x0601A078 RID: 106616 RVA: 0x00940DCA File Offset: 0x0093EFCA
		public override string EventName
		{
			get
			{
				return "sqlserver.redo_single_record";
			}
		}

		// Token: 0x0601A079 RID: 106617 RVA: 0x00940DD4 File Offset: 0x0093EFD4
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.DatabaseId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.LogBlockId = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.SlotId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 3:
				this.LogOpId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 4:
				this.LogOpName = value;
				return;
			default:
				return;
			}
		}
	}
}
