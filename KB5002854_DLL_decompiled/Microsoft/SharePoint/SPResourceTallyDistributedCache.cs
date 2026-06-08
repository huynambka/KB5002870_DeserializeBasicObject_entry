using System;
using System.Globalization;
using System.Text;

namespace Microsoft.SharePoint;

internal class SPResourceTallyDistributedCache
{
	private readonly string m_regionName;

	private readonly SPResourceTallyDistributedCacheWrapper m_distributedCacheWrapper;

	internal SPResourceTallyDistributedCache(SPResourceTallyDistributedCacheWrapper distributedCacheWrapper, SPResourceTallyType tallyType, SPResourceKind kind, string identity)
	{
		if (distributedCacheWrapper == null)
		{
			throw new ArgumentNullException("distributedCacheWrapper");
		}
		m_distributedCacheWrapper = distributedCacheWrapper;
		object[] array = new object[5];
		int num = (int)tallyType;
		array[0] = num.ToString(CultureInfo.InvariantCulture);
		array[1] = '-';
		int num2 = (int)kind;
		array[2] = num2.ToString(CultureInfo.InvariantCulture);
		array[3] = '-';
		array[4] = identity;
		StringBuilder stringBuilder = new StringBuilder(string.Concat(array));
		for (int i = 0; i < stringBuilder.Length; i++)
		{
			if (!char.IsLetterOrDigit(stringBuilder[i]) && stringBuilder[i] != '-')
			{
				stringBuilder[i] = '-';
			}
		}
		m_regionName = stringBuilder.ToString();
	}

	internal void PostLocalTally(int value)
	{
		m_distributedCacheWrapper.PostLocalTally(m_regionName, value);
	}

	internal int FetchNonLocalTally()
	{
		return m_distributedCacheWrapper.FetchNonLocalTally(m_regionName);
	}
}
