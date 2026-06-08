using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x02002119 RID: 8473
	internal class SPPrincipalInfoEqualityComparer : IEqualityComparer<SPPrincipalInfo>
	{
		// Token: 0x06014C91 RID: 85137 RVA: 0x008031FA File Offset: 0x008013FA
		public bool Equals(SPPrincipalInfo x, SPPrincipalInfo y)
		{
			return x != null && y != null && x.PrincipalType == y.PrincipalType && 0 == string.Compare(x.LoginName, y.LoginName, StringComparison.InvariantCultureIgnoreCase);
		}

		// Token: 0x06014C92 RID: 85138 RVA: 0x00803229 File Offset: 0x00801429
		public int GetHashCode(SPPrincipalInfo obj)
		{
			return obj.LoginName.ToLowerInvariant().GetHashCode();
		}

		// Token: 0x170063C7 RID: 25543
		// (get) Token: 0x06014C93 RID: 85139 RVA: 0x0080323B File Offset: 0x0080143B
		internal static IEqualityComparer<SPPrincipalInfo> EqualityComparer
		{
			get
			{
				return SPPrincipalInfoEqualityComparer.s_EqualityComparer;
			}
		}

		// Token: 0x0400D85E RID: 55390
		private static SPPrincipalInfoEqualityComparer s_EqualityComparer = new SPPrincipalInfoEqualityComparer();
	}
}
