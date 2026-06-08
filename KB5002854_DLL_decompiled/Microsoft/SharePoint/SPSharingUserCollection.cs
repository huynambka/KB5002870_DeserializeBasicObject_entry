using System.Collections;
using System.Collections.Generic;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint;

[ClientCallableType(Name = "SharingUserCollection", ServerTypeId = "EADF1A24-3786-44DD-8C4F-1B16E787F4AD", CollectionChildItemType = typeof(SPUser), IsBeta = true)]
internal class SPSharingUserCollection : IEnumerable<SPUser>, IEnumerable
{
	private IEnumerable<SPUser> m_usersCollection;

	internal SPSharingUserCollection(IEnumerable<SPUser> sharingInfoUserColl)
	{
		m_usersCollection = sharingInfoUserColl;
	}

	IEnumerator<SPUser> IEnumerable<SPUser>.GetEnumerator()
	{
		return m_usersCollection.GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return m_usersCollection.GetEnumerator();
	}
}
