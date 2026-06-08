using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002845 RID: 10309
	internal sealed class MallocSpyMemoryFreed : SqlDenaliExtendedEvent
	{
		// Token: 0x17007612 RID: 30226
		// (get) Token: 0x0601863C RID: 99900 RVA: 0x00924DA9 File Offset: 0x00922FA9
		// (set) Token: 0x0601863D RID: 99901 RVA: 0x00924DB1 File Offset: 0x00922FB1
		public string Address { get; set; }

		// Token: 0x17007613 RID: 30227
		// (get) Token: 0x0601863E RID: 99902 RVA: 0x00924DBA File Offset: 0x00922FBA
		// (set) Token: 0x0601863F RID: 99903 RVA: 0x00924DC2 File Offset: 0x00922FC2
		public ulong Size { get; set; }

		// Token: 0x17007614 RID: 30228
		// (get) Token: 0x06018640 RID: 99904 RVA: 0x00924DCB File Offset: 0x00922FCB
		// (set) Token: 0x06018641 RID: 99905 RVA: 0x00924DD3 File Offset: 0x00922FD3
		public byte Tag { get; set; }

		// Token: 0x17007615 RID: 30229
		// (get) Token: 0x06018642 RID: 99906 RVA: 0x00924DDC File Offset: 0x00922FDC
		// (set) Token: 0x06018643 RID: 99907 RVA: 0x00924DE4 File Offset: 0x00922FE4
		public uint AllocationStamp { get; set; }

		// Token: 0x17007616 RID: 30230
		// (get) Token: 0x06018644 RID: 99908 RVA: 0x00924DED File Offset: 0x00922FED
		// (set) Token: 0x06018645 RID: 99909 RVA: 0x00924DF5 File Offset: 0x00922FF5
		public string PmoAddress { get; set; }

		// Token: 0x17007617 RID: 30231
		// (get) Token: 0x06018646 RID: 99910 RVA: 0x00924DFE File Offset: 0x00922FFE
		// (set) Token: 0x06018647 RID: 99911 RVA: 0x00924E06 File Offset: 0x00923006
		public SqlosMemoryObjectType PmoType { get; set; }

		// Token: 0x17007618 RID: 30232
		// (get) Token: 0x06018648 RID: 99912 RVA: 0x00924E0F File Offset: 0x0092300F
		public override string EventName
		{
			get
			{
				return "sqlos.malloc_spy_memory_freed";
			}
		}

		// Token: 0x06018649 RID: 99913 RVA: 0x00924E18 File Offset: 0x00923018
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.Address = value;
				return;
			case 1:
				this.Size = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.Tag = Convert.ToByte(value, CultureInfo.InvariantCulture);
				return;
			case 3:
				this.AllocationStamp = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 4:
				this.PmoAddress = value;
				return;
			case 5:
				this.PmoType = (SqlosMemoryObjectType)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			default:
				return;
			}
		}
	}
}
