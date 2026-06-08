using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x0200214C RID: 8524
	internal class SPCaseInsensitiveEqualityComparer : IEqualityComparer<string>
	{
		// Token: 0x06014DC8 RID: 85448 RVA: 0x00809F30 File Offset: 0x00808130
		public bool Equals(string x, string y)
		{
			return (x == null && y == null) || 0 == string.Compare(x, y, StringComparison.OrdinalIgnoreCase);
		}

		// Token: 0x06014DC9 RID: 85449 RVA: 0x00809F45 File Offset: 0x00808145
		public int GetHashCode(string x)
		{
			return x.ToUpperInvariant().GetHashCode();
		}
	}
}
