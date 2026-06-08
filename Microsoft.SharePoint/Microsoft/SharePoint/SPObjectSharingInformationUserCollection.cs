using System;
using System.Collections;
using System.Collections.Generic;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint
{
	// Token: 0x02001E89 RID: 7817
	[ClientCallableType(ServerTypeId = "1ECA4555-5715-4122-9C3D-0AB651518BC1", Name = "ObjectSharingInformationUserCollection", CollectionChildItemType = typeof(SPObjectSharingInformationUser))]
	internal class SPObjectSharingInformationUserCollection : IEnumerable<SPObjectSharingInformationUser>, IEnumerable
	{
		// Token: 0x0601350D RID: 79117 RVA: 0x00767BEF File Offset: 0x00765DEF
		internal SPObjectSharingInformationUserCollection(IEnumerable<SPObjectSharingInformationUser> sharingInfoUserColl)
		{
			this.m_sharingInfoUserColl = sharingInfoUserColl;
		}

		// Token: 0x0601350E RID: 79118 RVA: 0x00767BFE File Offset: 0x00765DFE
		IEnumerator<SPObjectSharingInformationUser> IEnumerable<SPObjectSharingInformationUser>.GetEnumerator()
		{
			return this.m_sharingInfoUserColl.GetEnumerator();
		}

		// Token: 0x0601350F RID: 79119 RVA: 0x00767C0B File Offset: 0x00765E0B
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.m_sharingInfoUserColl.GetEnumerator();
		}

		// Token: 0x0400C9C7 RID: 51655
		private IEnumerable<SPObjectSharingInformationUser> m_sharingInfoUserColl;
	}
}
