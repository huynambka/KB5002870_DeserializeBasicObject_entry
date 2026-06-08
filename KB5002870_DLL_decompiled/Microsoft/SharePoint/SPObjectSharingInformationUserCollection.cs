using System.Collections;
using System.Collections.Generic;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint;

[ClientCallableType(ServerTypeId = "1ECA4555-5715-4122-9C3D-0AB651518BC1", Name = "ObjectSharingInformationUserCollection", CollectionChildItemType = typeof(SPObjectSharingInformationUser))]
internal class SPObjectSharingInformationUserCollection : IEnumerable<SPObjectSharingInformationUser>, IEnumerable
{
	private IEnumerable<SPObjectSharingInformationUser> m_sharingInfoUserColl;

	internal SPObjectSharingInformationUserCollection(IEnumerable<SPObjectSharingInformationUser> sharingInfoUserColl)
	{
		m_sharingInfoUserColl = sharingInfoUserColl;
	}

	IEnumerator<SPObjectSharingInformationUser> IEnumerable<SPObjectSharingInformationUser>.GetEnumerator()
	{
		return m_sharingInfoUserColl.GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return m_sharingInfoUserColl.GetEnumerator();
	}
}
