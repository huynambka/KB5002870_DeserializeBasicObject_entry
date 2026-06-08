using System;
using System.Globalization;
using System.Text;

namespace Microsoft.SharePoint
{
	// Token: 0x02001DF7 RID: 7671
	internal class SPResourceTallyDistributedCache
	{
		// Token: 0x06012F06 RID: 77574 RVA: 0x00749100 File Offset: 0x00747300
		internal SPResourceTallyDistributedCache(SPResourceTallyDistributedCacheWrapper distributedCacheWrapper, SPResourceTallyType tallyType, SPResourceKind kind, string identity)
		{
			if (distributedCacheWrapper == null)
			{
				throw new ArgumentNullException("distributedCacheWrapper");
			}
			this.m_distributedCacheWrapper = distributedCacheWrapper;
			object[] array = new object[5];
			object[] array2 = array;
			int num = 0;
			int num2 = (int)tallyType;
			array2[num] = num2.ToString(CultureInfo.InvariantCulture);
			array[1] = '-';
			object[] array3 = array;
			int num3 = 2;
			int num4 = (int)kind;
			array3[num3] = num4.ToString(CultureInfo.InvariantCulture);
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
			this.m_regionName = stringBuilder.ToString();
		}

		// Token: 0x06012F07 RID: 77575 RVA: 0x007491B6 File Offset: 0x007473B6
		internal void PostLocalTally(int value)
		{
			this.m_distributedCacheWrapper.PostLocalTally(this.m_regionName, value);
		}

		// Token: 0x06012F08 RID: 77576 RVA: 0x007491CA File Offset: 0x007473CA
		internal int FetchNonLocalTally()
		{
			return this.m_distributedCacheWrapper.FetchNonLocalTally(this.m_regionName);
		}

		// Token: 0x0400C66E RID: 50798
		private readonly string m_regionName;

		// Token: 0x0400C66F RID: 50799
		private readonly SPResourceTallyDistributedCacheWrapper m_distributedCacheWrapper;
	}
}
