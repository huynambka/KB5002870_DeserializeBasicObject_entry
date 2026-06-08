using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002873 RID: 10355
	internal sealed class AssemblyLoad : SqlDenaliExtendedEvent
	{
		// Token: 0x17007772 RID: 30578
		// (get) Token: 0x0601892A RID: 100650 RVA: 0x009280B0 File Offset: 0x009262B0
		// (set) Token: 0x0601892B RID: 100651 RVA: 0x009280B8 File Offset: 0x009262B8
		public uint AssemblyId { get; set; }

		// Token: 0x17007773 RID: 30579
		// (get) Token: 0x0601892C RID: 100652 RVA: 0x009280C1 File Offset: 0x009262C1
		// (set) Token: 0x0601892D RID: 100653 RVA: 0x009280C9 File Offset: 0x009262C9
		public bool Success { get; set; }

		// Token: 0x17007774 RID: 30580
		// (get) Token: 0x0601892E RID: 100654 RVA: 0x009280D2 File Offset: 0x009262D2
		// (set) Token: 0x0601892F RID: 100655 RVA: 0x009280DA File Offset: 0x009262DA
		public int Hresult { get; set; }

		// Token: 0x17007775 RID: 30581
		// (get) Token: 0x06018930 RID: 100656 RVA: 0x009280E3 File Offset: 0x009262E3
		// (set) Token: 0x06018931 RID: 100657 RVA: 0x009280EB File Offset: 0x009262EB
		public string AssemblyName { get; set; }

		// Token: 0x17007776 RID: 30582
		// (get) Token: 0x06018932 RID: 100658 RVA: 0x009280F4 File Offset: 0x009262F4
		public override string EventName
		{
			get
			{
				return "sqlserver.assembly_load";
			}
		}

		// Token: 0x06018933 RID: 100659 RVA: 0x009280FC File Offset: 0x009262FC
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.AssemblyId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.Success = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.Hresult = Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 3:
				this.AssemblyName = value;
				return;
			default:
				return;
			}
		}
	}
}
