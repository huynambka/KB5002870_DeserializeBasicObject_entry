using System;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x020030B3 RID: 12467
	internal struct SPMap<T, K>
	{
		// Token: 0x0601E38C RID: 123788 RVA: 0x00A76B00 File Offset: 0x00A74D00
		public SPMap(T from, K to)
		{
			this.From = from;
			this.To = to;
		}

		// Token: 0x040192C9 RID: 103113
		public T From;

		// Token: 0x040192CA RID: 103114
		public K To;
	}
}
