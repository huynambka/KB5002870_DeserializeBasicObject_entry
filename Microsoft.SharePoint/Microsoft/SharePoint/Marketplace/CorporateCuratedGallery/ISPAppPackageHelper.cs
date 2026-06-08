using System;
using System.Collections.ObjectModel;
using System.IO;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Marketplace.CorporateCuratedGallery
{
	// Token: 0x02001C8F RID: 7311
	internal interface ISPAppPackageHelper
	{
		// Token: 0x06012117 RID: 74007
		void LoadPackage(Stream packageStream);

		// Token: 0x170057E9 RID: 22505
		// (get) Token: 0x06012118 RID: 74008
		Guid ProductID { get; }

		// Token: 0x170057EA RID: 22506
		// (get) Token: 0x06012119 RID: 74009
		Version Version { get; }

		// Token: 0x170057EB RID: 22507
		// (get) Token: 0x0601211A RID: 74010
		string Title { get; }

		// Token: 0x170057EC RID: 22508
		// (get) Token: 0x0601211B RID: 74011
		string Prerequisites { get; }

		// Token: 0x170057ED RID: 22509
		// (get) Token: 0x0601211C RID: 74012
		string AppPermissionRequests { get; }

		// Token: 0x170057EE RID: 22510
		// (get) Token: 0x0601211D RID: 74013
		SPAppSubtype AppSubtype { get; }

		// Token: 0x170057EF RID: 22511
		// (get) Token: 0x0601211E RID: 74014
		SPAppTitleInfo TitleInfo { get; }

		// Token: 0x170057F0 RID: 22512
		// (get) Token: 0x0601211F RID: 74015
		ReadOnlyCollection<int> SupportedLocaleIds { get; }
	}
}
