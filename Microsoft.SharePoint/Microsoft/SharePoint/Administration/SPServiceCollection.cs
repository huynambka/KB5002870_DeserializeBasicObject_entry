using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x020009BE RID: 2494
	[Guid("6CEF670D-FE58-4b38-AF3B-43E7C9365E99")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPServiceCollection : SPPersistedChildCollection<SPService>
	{
		// Token: 0x0600674F RID: 26447 RVA: 0x0030A714 File Offset: 0x00308914
		internal SPServiceCollection(SPFarm farm)
			: base(farm)
		{
		}
	}
}
