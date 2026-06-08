using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000C13 RID: 3091
	[Guid("C00EB2EA-9C38-44f3-AC77-64A376EB64C4")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPUsageDefinitionCollection : SPPersistedChildCollection<SPUsageDefinition>
	{
		// Token: 0x06008553 RID: 34131 RVA: 0x003B6676 File Offset: 0x003B4876
		public SPUsageDefinitionCollection(SPFarm farm)
			: base(farm)
		{
		}

		// Token: 0x06008554 RID: 34132 RVA: 0x003B667F File Offset: 0x003B487F
		public SPUsageDefinitionCollection(SPFarm farm, Comparison<SPUsageDefinition> comparison)
			: base(farm, comparison)
		{
		}
	}
}
