using System;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x02001A3D RID: 6717
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public interface ISupportNameValuePairsSerialization
	{
		// Token: 0x17005322 RID: 21282
		// (get) Token: 0x06010D42 RID: 68930
		string Namespace { get; }

		// Token: 0x17005323 RID: 21283
		// (get) Token: 0x06010D43 RID: 68931
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedExternalType)]
		IList<KeyValuePair<string, object>> NameValuePairs { get; }
	}
}
