using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000B4B RID: 2891
	[Guid("442E668B-17D5-4DD7-8898-D1D1BE709EC2")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal sealed class SPIisWebServiceSettingsCollection : SPPersistedChildCollection<SPIisWebServiceSettings>
	{
		// Token: 0x06007BB2 RID: 31666 RVA: 0x0038D490 File Offset: 0x0038B690
		internal SPIisWebServiceSettingsCollection(SPFarm parent)
			: base(parent)
		{
		}
	}
}
