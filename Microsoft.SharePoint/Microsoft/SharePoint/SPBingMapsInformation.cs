using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint
{
	// Token: 0x02001713 RID: 5907
	[ClientCallableType(ServerTypeId = "9C6E38AD-BBFE-472E-A5CB-7F9DD9F60EE3", ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
	internal class SPBingMapsInformation
	{
		// Token: 0x17004B49 RID: 19273
		// (get) Token: 0x0600F461 RID: 62561 RVA: 0x005FABEC File Offset: 0x005F8DEC
		// (set) Token: 0x0600F462 RID: 62562 RVA: 0x005FABF4 File Offset: 0x005F8DF4
		[ClientCallableProperty]
		public bool IsBlockedInCurrentRegion { get; set; }

		// Token: 0x17004B4A RID: 19274
		// (get) Token: 0x0600F463 RID: 62563 RVA: 0x005FABFD File Offset: 0x005F8DFD
		// (set) Token: 0x0600F464 RID: 62564 RVA: 0x005FAC05 File Offset: 0x005F8E05
		[ClientCallableProperty]
		public string Key { get; set; }
	}
}
