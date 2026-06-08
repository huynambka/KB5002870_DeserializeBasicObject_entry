using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x020030A8 RID: 12456
	internal sealed class SPUpgradableComparer<T> : IComparer<T> where T : SPPersistedObject
	{
		// Token: 0x0601E278 RID: 123512 RVA: 0x00A6D227 File Offset: 0x00A6B427
		public SPUpgradableComparer()
		{
		}

		// Token: 0x0601E279 RID: 123513 RVA: 0x00A6D230 File Offset: 0x00A6B430
		public SPUpgradableComparer(Type[] sortedTypes)
		{
			this.m_dict = new Dictionary<Type, int>(sortedTypes.Length);
			for (int i = 0; i < sortedTypes.Length; i++)
			{
				this.m_dict[sortedTypes[i]] = i;
			}
		}

		// Token: 0x0601E27A RID: 123514 RVA: 0x00A6D270 File Offset: 0x00A6B470
		public int Compare(T x, T y)
		{
			if (null == x && null == y)
			{
				return 0;
			}
			if (null == x)
			{
				return -1;
			}
			if (null == y)
			{
				return 1;
			}
			Type type = x.GetType();
			Type type2 = y.GetType();
			if (type.Equals(type2))
			{
				return x.Name.Length.CompareTo(y.Name.Length);
			}
			if (this.m_dict == null)
			{
				throw new InvalidOperationException();
			}
			int num;
			bool flag = this.m_dict.TryGetValue(type, out num);
			int num2;
			bool flag2 = this.m_dict.TryGetValue(type2, out num2);
			if (flag && flag2)
			{
				return num.CompareTo(num2);
			}
			if (flag)
			{
				return -1;
			}
			return 1;
		}

		// Token: 0x0401925E RID: 103006
		private Dictionary<Type, int> m_dict;
	}
}
