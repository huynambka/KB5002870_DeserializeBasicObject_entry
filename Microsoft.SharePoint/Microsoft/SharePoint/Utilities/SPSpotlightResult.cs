using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x02002093 RID: 8339
	[ClientCallableType(Name = "SpotlightResult", ServerTypeId = "49dc00d0-6338-4c4d-8827-2d82a867cd44", ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
	internal class SPSpotlightResult
	{
		// Token: 0x17006249 RID: 25161
		// (get) Token: 0x060147D7 RID: 83927 RVA: 0x007EE2BD File Offset: 0x007EC4BD
		// (set) Token: 0x060147D8 RID: 83928 RVA: 0x007EE2C5 File Offset: 0x007EC4C5
		[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.RESTful)]
		internal SPSpotlightResultCode ResultCode { get; set; }

		// Token: 0x1700624A RID: 25162
		// (get) Token: 0x060147D9 RID: 83929 RVA: 0x007EE2CE File Offset: 0x007EC4CE
		// (set) Token: 0x060147DA RID: 83930 RVA: 0x007EE2D6 File Offset: 0x007EC4D6
		[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.RESTful)]
		internal IEnumerable<int> Order { get; set; }

		// Token: 0x060147DB RID: 83931 RVA: 0x007EE2DF File Offset: 0x007EC4DF
		internal SPSpotlightResult()
		{
		}

		// Token: 0x060147DC RID: 83932 RVA: 0x007EE2E7 File Offset: 0x007EC4E7
		internal SPSpotlightResult(SPSpotlightResultCode resultCode, IEnumerable<int> order)
		{
			this.ResultCode = resultCode;
			this.Order = order;
		}
	}
}
