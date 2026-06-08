using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x0200292D RID: 10541
	internal sealed class HadrArManagerMutexAcquisitionState : SqlDenaliExtendedEvent
	{
		// Token: 0x17007B73 RID: 31603
		// (get) Token: 0x060191E6 RID: 102886 RVA: 0x0093139F File Offset: 0x0092F59F
		// (set) Token: 0x060191E7 RID: 102887 RVA: 0x009313A7 File Offset: 0x0092F5A7
		public SqlserverHadrMutexAcquisitionState AcquisitionState { get; set; }

		// Token: 0x17007B74 RID: 31604
		// (get) Token: 0x060191E8 RID: 102888 RVA: 0x009313B0 File Offset: 0x0092F5B0
		public override string EventName
		{
			get
			{
				return "sqlserver.hadr_ar_manager_mutex_acquisition_state";
			}
		}

		// Token: 0x060191E9 RID: 102889 RVA: 0x009313B8 File Offset: 0x0092F5B8
		public override void SetData(int id, string value)
		{
			if (id != 0)
			{
				return;
			}
			this.AcquisitionState = (SqlserverHadrMutexAcquisitionState)Convert.ToInt32(value, CultureInfo.InvariantCulture);
		}
	}
}
