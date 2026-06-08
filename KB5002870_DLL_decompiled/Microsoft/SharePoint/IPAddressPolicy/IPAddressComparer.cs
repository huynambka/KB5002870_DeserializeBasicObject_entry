using System.Collections.Generic;
using System.Net;

namespace Microsoft.SharePoint.IPAddressPolicy;

internal sealed class IPAddressComparer : IComparer<string>
{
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
		if (y == null)
		{
			return 1;
		}
		if (x.Contains("/"))
		{
			x = x.Split('/')[0];
		}
		if (y.Contains("/"))
		{
			y = y.Split('/')[0];
		}
		byte[] addressBytes = IPAddress.Parse(x).GetAddressBytes();
		byte[] addressBytes2 = IPAddress.Parse(y).GetAddressBytes();
		return CompareInternal(addressBytes, addressBytes2);
	}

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
