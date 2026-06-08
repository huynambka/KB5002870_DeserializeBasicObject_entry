using System;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000720 RID: 1824
	internal class SPAdministrationServiceInstanceCollection : SPPersistedChildCollection<SPAdministrationServiceInstance>
	{
		// Token: 0x06004706 RID: 18182 RVA: 0x0022FD9E File Offset: 0x0022DF9E
		public SPAdministrationServiceInstanceCollection(SPServer server)
			: base(server)
		{
		}
	}
}
