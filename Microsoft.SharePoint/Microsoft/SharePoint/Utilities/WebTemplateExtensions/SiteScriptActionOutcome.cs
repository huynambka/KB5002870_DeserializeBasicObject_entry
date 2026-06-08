using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Utilities.WebTemplateExtensions
{
	// Token: 0x020021F4 RID: 8692
	[ClientCallableType(Name = "SiteScriptActionOutcome", ServerTypeId = "bec8b5df-f59a-495c-bb30-0725e9cea105", ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
	internal enum SiteScriptActionOutcome : ulong
	{
		// Token: 0x0400DD8B RID: 56715
		Success,
		// Token: 0x0400DD8C RID: 56716
		Failure,
		// Token: 0x0400DD8D RID: 56717
		NoOp,
		// Token: 0x0400DD8E RID: 56718
		SucceededWithException
	}
}
