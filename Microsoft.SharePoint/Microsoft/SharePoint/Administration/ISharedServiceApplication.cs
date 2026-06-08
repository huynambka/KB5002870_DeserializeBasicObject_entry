using System;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000B25 RID: 2853
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public interface ISharedServiceApplication
	{
		// Token: 0x17002394 RID: 9108
		// (get) Token: 0x06007A43 RID: 31299
		Uri Uri { get; }

		// Token: 0x17002395 RID: 9109
		// (get) Token: 0x06007A44 RID: 31300
		IEnumerable<IServiceEndpoint> Endpoints { get; }

		// Token: 0x17002396 RID: 9110
		// (get) Token: 0x06007A45 RID: 31301
		// (set) Token: 0x06007A46 RID: 31302
		IServiceEndpoint DefaultEndpoint { get; set; }

		// Token: 0x17002397 RID: 9111
		// (get) Token: 0x06007A47 RID: 31303
		// (set) Token: 0x06007A48 RID: 31304
		bool Shared { get; set; }

		// Token: 0x17002398 RID: 9112
		// (get) Token: 0x06007A49 RID: 31305
		string DisplayName { get; }

		// Token: 0x17002399 RID: 9113
		// (get) Token: 0x06007A4A RID: 31306
		// (set) Token: 0x06007A4B RID: 31307
		string Comments { get; set; }

		// Token: 0x1700239A RID: 9114
		// (get) Token: 0x06007A4C RID: 31308
		// (set) Token: 0x06007A4D RID: 31309
		Uri TermsOfServiceUri { get; set; }

		// Token: 0x1700239B RID: 9115
		// (get) Token: 0x06007A4E RID: 31310
		Guid ApplicationClassId { get; }

		// Token: 0x1700239C RID: 9116
		// (get) Token: 0x06007A4F RID: 31311
		Version ApplicationVersion { get; }
	}
}
