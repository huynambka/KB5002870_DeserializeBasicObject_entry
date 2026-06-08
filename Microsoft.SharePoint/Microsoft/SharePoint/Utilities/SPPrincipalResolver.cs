using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x0200211A RID: 8474
	internal abstract class SPPrincipalResolver
	{
		// Token: 0x170063C8 RID: 25544
		// (get) Token: 0x06014C96 RID: 85142
		public abstract string Information { get; }

		// Token: 0x06014C97 RID: 85143
		public abstract bool SupportsPrincipal(SPPrincipalType scopes, SPPrincipalSource sources);

		// Token: 0x06014C98 RID: 85144
		public abstract SPPrincipalInfo ResolvePrincipal(string input, bool inputIsEmailOnly, SPPrincipalType scopes, SPPrincipalSource sources, SPUserCollection usersContainer);

		// Token: 0x06014C99 RID: 85145
		public abstract List<SPPrincipalInfo> SearchPrincipals(string input, SPPrincipalType scopes, SPPrincipalSource sources, SPUserCollection usersContainer, int maxCount, out bool reachMaxCount);
	}
}
