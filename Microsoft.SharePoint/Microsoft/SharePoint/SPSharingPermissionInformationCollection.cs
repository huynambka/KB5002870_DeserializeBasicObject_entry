using System;
using System.Collections;
using System.Collections.Generic;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint
{
	// Token: 0x02001E4C RID: 7756
	[ClientCallableType(Name = "SharingPermissionInformationCollection", ServerTypeId = "7EE2A862-17C8-46B8-8F66-0373EE06AFBF", CollectionChildItemType = typeof(SharingPermissionInformation), IsBeta = true)]
	internal class SPSharingPermissionInformationCollection : IEnumerable<SharingPermissionInformation>, IEnumerable
	{
		// Token: 0x06013234 RID: 78388 RVA: 0x0075DCB0 File Offset: 0x0075BEB0
		internal SPSharingPermissionInformationCollection(IEnumerable<SharingPermissionInformation> sharingPermInfoColl)
		{
			this.m_permInfoCollection = sharingPermInfoColl;
		}

		// Token: 0x06013235 RID: 78389 RVA: 0x0075DCBF File Offset: 0x0075BEBF
		IEnumerator<SharingPermissionInformation> IEnumerable<SharingPermissionInformation>.GetEnumerator()
		{
			return this.m_permInfoCollection.GetEnumerator();
		}

		// Token: 0x06013236 RID: 78390 RVA: 0x0075DCCC File Offset: 0x0075BECC
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.m_permInfoCollection.GetEnumerator();
		}

		// Token: 0x0400C858 RID: 51288
		private IEnumerable<SharingPermissionInformation> m_permInfoCollection;
	}
}
