using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000779 RID: 1913
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public abstract class SPAuthenticationProvider : SPAutoSerializingObject
	{
		// Token: 0x06004AC1 RID: 19137 RVA: 0x00247304 File Offset: 0x00245504
		[EditorBrowsable(EditorBrowsableState.Never)]
		internal SPAuthenticationProvider()
		{
		}

		// Token: 0x1700147F RID: 5247
		// (get) Token: 0x06004AC2 RID: 19138
		internal abstract string Name { get; }

		// Token: 0x17001480 RID: 5248
		// (get) Token: 0x06004AC3 RID: 19139
		internal abstract object MarshalForAdminService { get; }

		// Token: 0x17001481 RID: 5249
		// (get) Token: 0x06004AC4 RID: 19140
		internal abstract IEqualityComparer<SPAuthenticationProvider> EqualityComparer { get; }

		// Token: 0x17001482 RID: 5250
		// (get) Token: 0x06004AC5 RID: 19141
		public abstract string DisplayName { get; }

		// Token: 0x17001483 RID: 5251
		// (get) Token: 0x06004AC6 RID: 19142
		// (set) Token: 0x06004AC7 RID: 19143
		public abstract string ClaimProviderName { get; set; }

		// Token: 0x17001484 RID: 5252
		// (get) Token: 0x06004AC8 RID: 19144
		public abstract Uri AuthenticationRedirectionUrl { get; }

		// Token: 0x0200077A RID: 1914
		internal abstract class SPAuthenticationProviderCheck : IEqualityComparer<SPAuthenticationProvider>
		{
			// Token: 0x06004AC9 RID: 19145 RVA: 0x0024730C File Offset: 0x0024550C
			public virtual bool Equals(SPAuthenticationProvider x, SPAuthenticationProvider y)
			{
				if (x == null || y == null)
				{
					return y == x;
				}
				return y == x;
			}

			// Token: 0x06004ACA RID: 19146 RVA: 0x00247323 File Offset: 0x00245523
			public int GetHashCode(SPAuthenticationProvider provider)
			{
				return provider.GetHashCode();
			}
		}
	}
}
