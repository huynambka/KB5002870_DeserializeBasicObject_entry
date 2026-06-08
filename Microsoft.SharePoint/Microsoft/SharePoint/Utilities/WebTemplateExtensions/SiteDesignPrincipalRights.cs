using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Utilities.WebTemplateExtensions
{
	// Token: 0x020021F1 RID: 8689
	[ClientCallableType(Name = "SiteDesignPrincipalRights", ServerTypeId = "dffa7a24-a685-4c75-8a9f-4c561df3545f", ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
	internal enum SiteDesignPrincipalRights : ulong
	{
		// Token: 0x0400DD82 RID: 56706
		None,
		// Token: 0x0400DD83 RID: 56707
		View
	}
}
