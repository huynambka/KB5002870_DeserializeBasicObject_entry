using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002871 RID: 10353
	internal sealed class AlwaysonDdlExecuted : SqlDenaliExtendedEvent
	{
		// Token: 0x1700775E RID: 30558
		// (get) Token: 0x06018900 RID: 100608 RVA: 0x00927DF5 File Offset: 0x00925FF5
		// (set) Token: 0x06018901 RID: 100609 RVA: 0x00927DFD File Offset: 0x00925FFD
		public SqlserverAlwaysonDdlAction DdlAction { get; set; }

		// Token: 0x1700775F RID: 30559
		// (get) Token: 0x06018902 RID: 100610 RVA: 0x00927E06 File Offset: 0x00926006
		// (set) Token: 0x06018903 RID: 100611 RVA: 0x00927E0E File Offset: 0x0092600E
		public SqlserverDdlOpcode DdlPhase { get; set; }

		// Token: 0x17007760 RID: 30560
		// (get) Token: 0x06018904 RID: 100612 RVA: 0x00927E17 File Offset: 0x00926017
		// (set) Token: 0x06018905 RID: 100613 RVA: 0x00927E1F File Offset: 0x0092601F
		public string Statement { get; set; }

		// Token: 0x17007761 RID: 30561
		// (get) Token: 0x06018906 RID: 100614 RVA: 0x00927E28 File Offset: 0x00926028
		// (set) Token: 0x06018907 RID: 100615 RVA: 0x00927E30 File Offset: 0x00926030
		public Guid AvailabilityGroupId { get; set; }

		// Token: 0x17007762 RID: 30562
		// (get) Token: 0x06018908 RID: 100616 RVA: 0x00927E39 File Offset: 0x00926039
		// (set) Token: 0x06018909 RID: 100617 RVA: 0x00927E41 File Offset: 0x00926041
		public string AvailabilityGroupName { get; set; }

		// Token: 0x17007763 RID: 30563
		// (get) Token: 0x0601890A RID: 100618 RVA: 0x00927E4A File Offset: 0x0092604A
		public override string EventName
		{
			get
			{
				return "sqlserver.alwayson_ddl_executed";
			}
		}

		// Token: 0x0601890B RID: 100619 RVA: 0x00927E54 File Offset: 0x00926054
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.DdlAction = (SqlserverAlwaysonDdlAction)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.DdlPhase = (SqlserverDdlOpcode)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.Statement = value;
				return;
			case 3:
				this.AvailabilityGroupId = Guid.Parse(value);
				return;
			case 4:
				this.AvailabilityGroupName = value;
				return;
			default:
				return;
			}
		}
	}
}
