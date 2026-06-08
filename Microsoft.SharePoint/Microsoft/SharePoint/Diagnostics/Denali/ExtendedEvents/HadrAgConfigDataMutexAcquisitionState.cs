using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002925 RID: 10533
	internal sealed class HadrAgConfigDataMutexAcquisitionState : SqlDenaliExtendedEvent
	{
		// Token: 0x17007B54 RID: 31572
		// (get) Token: 0x060191A0 RID: 102816 RVA: 0x00930F5D File Offset: 0x0092F15D
		// (set) Token: 0x060191A1 RID: 102817 RVA: 0x00930F65 File Offset: 0x0092F165
		public SqlserverHadrMutexAcquisitionState AcquisitionState { get; set; }

		// Token: 0x17007B55 RID: 31573
		// (get) Token: 0x060191A2 RID: 102818 RVA: 0x00930F6E File Offset: 0x0092F16E
		// (set) Token: 0x060191A3 RID: 102819 RVA: 0x00930F76 File Offset: 0x0092F176
		public string IdOrName { get; set; }

		// Token: 0x17007B56 RID: 31574
		// (get) Token: 0x060191A4 RID: 102820 RVA: 0x00930F7F File Offset: 0x0092F17F
		public override string EventName
		{
			get
			{
				return "sqlserver.hadr_ag_config_data_mutex_acquisition_state";
			}
		}

		// Token: 0x060191A5 RID: 102821 RVA: 0x00930F88 File Offset: 0x0092F188
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.AcquisitionState = (SqlserverHadrMutexAcquisitionState)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.IdOrName = value;
				return;
			default:
				return;
			}
		}
	}
}
