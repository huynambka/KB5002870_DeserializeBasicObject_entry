using System;
using System.Collections;
using System.Collections.Generic;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint
{
	// Token: 0x02001E47 RID: 7751
	[ClientCallableType(Name = "SharingUserCollection", ServerTypeId = "EADF1A24-3786-44DD-8C4F-1B16E787F4AD", CollectionChildItemType = typeof(SPUser), IsBeta = true)]
	internal class SPSharingUserCollection : IEnumerable<SPUser>, IEnumerable
	{
		// Token: 0x060131FF RID: 78335 RVA: 0x0075DA8C File Offset: 0x0075BC8C
		internal SPSharingUserCollection(IEnumerable<SPUser> sharingInfoUserColl)
		{
			this.m_usersCollection = sharingInfoUserColl;
		}

		// Token: 0x06013200 RID: 78336 RVA: 0x0075DA9B File Offset: 0x0075BC9B
		IEnumerator<SPUser> IEnumerable<SPUser>.GetEnumerator()
		{
			return this.m_usersCollection.GetEnumerator();
		}

		// Token: 0x06013201 RID: 78337 RVA: 0x0075DAA8 File Offset: 0x0075BCA8
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.m_usersCollection.GetEnumerator();
		}

		// Token: 0x0400C838 RID: 51256
		private IEnumerable<SPUser> m_usersCollection;
	}
}
