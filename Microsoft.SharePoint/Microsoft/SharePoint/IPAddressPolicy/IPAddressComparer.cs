using System;
using System.Collections.Generic;
using System.Net;

namespace Microsoft.SharePoint.IPAddressPolicy
{
	// Token: 0x02002065 RID: 8293
	internal sealed class IPAddressComparer : IComparer<string>
	{
		// Token: 0x06014645 RID: 83525 RVA: 0x007E38C4 File Offset: 0x007E1AC4
		public int Compare(string x, string y)
		{
			if (x == null)
			{
				if (y == null)
				{
					return 0;
				}
				return -1;
			}
			else
			{
				if (y == null)
				{
					return 1;
				}
				if (x.Contains("/"))
				{
					x = x.Split(new char[] { '/' })[0];
				}
				if (y.Contains("/"))
				{
					y = y.Split(new char[] { '/' })[0];
				}
				byte[] addressBytes = IPAddress.Parse(x).GetAddressBytes();
				byte[] addressBytes2 = IPAddress.Parse(y).GetAddressBytes();
				return this.CompareInternal(addressBytes, addressBytes2);
			}
		}

		// Token: 0x06014646 RID: 83526 RVA: 0x007E3948 File Offset: 0x007E1B48
		private int CompareInternal(byte[] address1, byte[] address2)
		{
			for (int i = 0; i < address1.Length; i++)
			{
				if (address1[i] > address2[i])
				{
					return 1;
				}
				if (address1[i] < address2[i])
				{
					return -1;
				}
			}
			return 0;
		}
	}
}
