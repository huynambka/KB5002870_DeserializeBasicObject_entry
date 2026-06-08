using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x02002156 RID: 8534
	[ClientCallableType(ServerTypeId = "9e154aab-8847-4cf9-8bfa-eb8c1ec47926", Name = "WikiPageCreationInformation", ValueObject = true)]
	internal class SPWikiPageCreationInformation
	{
		// Token: 0x1700641F RID: 25631
		// (get) Token: 0x06014DE8 RID: 85480 RVA: 0x0080A2A9 File Offset: 0x008084A9
		// (set) Token: 0x06014DE9 RID: 85481 RVA: 0x0080A2B1 File Offset: 0x008084B1
		[ClientCallableConstraint(Type = ClientCallableConstraintType.NotEmpty)]
		[ClientCallableConstraint(Type = ClientCallableConstraintType.ServerRelativeUrl)]
		[ClientCallableProperty]
		public string ServerRelativeUrl { get; set; }

		// Token: 0x17006420 RID: 25632
		// (get) Token: 0x06014DEA RID: 85482 RVA: 0x0080A2BA File Offset: 0x008084BA
		// (set) Token: 0x06014DEB RID: 85483 RVA: 0x0080A2C2 File Offset: 0x008084C2
		[ClientCallableProperty]
		public string WikiHtmlContent { get; set; }
	}
}
