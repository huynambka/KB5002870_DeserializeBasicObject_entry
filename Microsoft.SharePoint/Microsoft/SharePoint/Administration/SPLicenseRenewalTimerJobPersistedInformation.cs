using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x0200092C RID: 2348
	[Guid("AF6026AC-890E-4CA4-8453-48EB6283D2C9")]
	[Serializable]
	internal class SPLicenseRenewalTimerJobPersistedInformation : SPPersistedObject
	{
		// Token: 0x060061A2 RID: 24994 RVA: 0x002E1995 File Offset: 0x002DFB95
		public SPLicenseRenewalTimerJobPersistedInformation()
		{
		}

		// Token: 0x060061A3 RID: 24995 RVA: 0x002E199D File Offset: 0x002DFB9D
		public SPLicenseRenewalTimerJobPersistedInformation(SPService parent)
			: base("SPLicenseRenewalTimerJobPersistedInformation" + parent.Id, parent)
		{
			this.mappingsTickets = new Dictionary<Guid, Guid>();
			this.numberOfSubsequentJobFailures = 0;
		}

		// Token: 0x17001B86 RID: 7046
		// (get) Token: 0x060061A4 RID: 24996 RVA: 0x002E19CD File Offset: 0x002DFBCD
		internal Dictionary<Guid, Guid> MappingsTickets
		{
			get
			{
				return this.mappingsTickets;
			}
		}

		// Token: 0x17001B87 RID: 7047
		// (get) Token: 0x060061A5 RID: 24997 RVA: 0x002E19D5 File Offset: 0x002DFBD5
		// (set) Token: 0x060061A6 RID: 24998 RVA: 0x002E19DD File Offset: 0x002DFBDD
		internal int NumberOfSubsequentJobFailures
		{
			get
			{
				return this.numberOfSubsequentJobFailures;
			}
			set
			{
				this.numberOfSubsequentJobFailures = value;
			}
		}

		// Token: 0x04003A4E RID: 14926
		[Persisted]
		private Dictionary<Guid, Guid> mappingsTickets;

		// Token: 0x04003A4F RID: 14927
		[Persisted]
		private int numberOfSubsequentJobFailures;
	}
}
