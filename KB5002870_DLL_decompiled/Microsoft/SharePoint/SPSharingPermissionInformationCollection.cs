using System.Collections;
using System.Collections.Generic;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint;

[ClientCallableType(Name = "SharingPermissionInformationCollection", ServerTypeId = "7EE2A862-17C8-46B8-8F66-0373EE06AFBF", CollectionChildItemType = typeof(SharingPermissionInformation), IsBeta = true)]
internal class SPSharingPermissionInformationCollection : IEnumerable<SharingPermissionInformation>, IEnumerable
{
	private IEnumerable<SharingPermissionInformation> m_permInfoCollection;

	internal SPSharingPermissionInformationCollection(IEnumerable<SharingPermissionInformation> sharingPermInfoColl)
	{
		m_permInfoCollection = sharingPermInfoColl;
	}

	IEnumerator<SharingPermissionInformation> IEnumerable<SharingPermissionInformation>.GetEnumerator()
	{
		return m_permInfoCollection.GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return m_permInfoCollection.GetEnumerator();
	}
}
