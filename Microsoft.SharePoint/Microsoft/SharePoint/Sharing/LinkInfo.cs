using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Sharing
{
	// Token: 0x02001E3C RID: 7740
	[ClientCallableType(IsBeta = true, ValueObject = true, ServerTypeId = "9631A3F1-DDC4-4C20-9D47-39549CE37FF7", ClientLibraryTargets = ClientLibraryTargets.RESTful)]
	internal sealed class LinkInfo
	{
		// Token: 0x17005C19 RID: 23577
		// (get) Token: 0x06013177 RID: 78199 RVA: 0x0075C414 File Offset: 0x0075A614
		// (set) Token: 0x06013178 RID: 78200 RVA: 0x0075C41C File Offset: 0x0075A61C
		internal Guid SharedObjectId { get; set; }

		// Token: 0x17005C1A RID: 23578
		// (get) Token: 0x06013179 RID: 78201 RVA: 0x0075C425 File Offset: 0x0075A625
		// (set) Token: 0x0601317A RID: 78202 RVA: 0x0075C42D File Offset: 0x0075A62D
		[ClientCallableProperty(Name = "linkDetails")]
		public SharingLinkInfo LinkDetails { get; set; }

		// Token: 0x17005C1B RID: 23579
		// (get) Token: 0x0601317B RID: 78203 RVA: 0x0075C436 File Offset: 0x0075A636
		// (set) Token: 0x0601317C RID: 78204 RVA: 0x0075C43E File Offset: 0x0075A63E
		[ClientCallableProperty(Name = "isInherited")]
		public bool IsInherited { get; set; }

		// Token: 0x17005C1C RID: 23580
		// (get) Token: 0x0601317D RID: 78205 RVA: 0x0075C447 File Offset: 0x0075A647
		// (set) Token: 0x0601317E RID: 78206 RVA: 0x0075C44F File Offset: 0x0075A64F
		[ClientCallableProperty(Name = "linkMembers")]
		public List<Principal> LinkMembers { get; set; }
	}
}
