using System;
using System.Collections.Generic;
using Microsoft.BusinessData.SystemSpecific;

namespace Microsoft.SharePoint.BusinessData.SystemSpecific
{
	// Token: 0x0200375B RID: 14171
	internal class ThrottleScopeRule
	{
		// Token: 0x06020D20 RID: 134432 RVA: 0x00B5DC5C File Offset: 0x00B5BE5C
		public ThrottleConfigValues GetConfigValues(Guid proxyId, ThrottleType throttleType)
		{
			if (!this.proxyThrottlingConfigValues.ContainsKey(throttleType))
			{
				throw new ArgumentException("throttleType");
			}
			IDictionary<Guid, ThrottleConfigValues> dictionary = this.proxyThrottlingConfigValues[throttleType];
			ThrottleConfigValues throttleConfigValues;
			if (dictionary.ContainsKey(proxyId))
			{
				throttleConfigValues = dictionary[proxyId];
			}
			else
			{
				throttleConfigValues = dictionary[Guid.Empty];
			}
			return throttleConfigValues;
		}

		// Token: 0x1700A714 RID: 42772
		// (get) Token: 0x06020D21 RID: 134433 RVA: 0x00B5DCAF File Offset: 0x00B5BEAF
		public ICollection<ThrottleType> ThrottleTypes
		{
			get
			{
				return this.proxyThrottlingConfigValues.Keys;
			}
		}

		// Token: 0x06020D22 RID: 134434 RVA: 0x00B5DCBC File Offset: 0x00B5BEBC
		internal void AddRule(Guid proxyId, ThrottleType throttleType, ThrottleConfigValues configValues)
		{
			lock (this.syncRoot)
			{
				IDictionary<Guid, ThrottleConfigValues> dictionary;
				if (this.proxyThrottlingConfigValues.ContainsKey(throttleType))
				{
					dictionary = this.proxyThrottlingConfigValues[throttleType];
				}
				else
				{
					dictionary = new Dictionary<Guid, ThrottleConfigValues>(2);
					dictionary[Guid.Empty] = configValues;
					this.proxyThrottlingConfigValues[throttleType] = dictionary;
				}
				dictionary[proxyId] = configValues;
			}
		}

		// Token: 0x06020D23 RID: 134435 RVA: 0x00B5DD40 File Offset: 0x00B5BF40
		internal void RemoveRule(Guid proxyId, ThrottleType throttleType)
		{
			lock (this.syncRoot)
			{
				if (this.proxyThrottlingConfigValues.ContainsKey(throttleType))
				{
					IDictionary<Guid, ThrottleConfigValues> dictionary = this.proxyThrottlingConfigValues[throttleType];
					if (dictionary.ContainsKey(proxyId))
					{
						dictionary.Remove(proxyId);
					}
					if (dictionary.Count == 0)
					{
						this.proxyThrottlingConfigValues.Remove(throttleType);
					}
				}
			}
		}

		// Token: 0x06020D24 RID: 134436 RVA: 0x00B5DDBC File Offset: 0x00B5BFBC
		internal void SetDefaultLimit(Guid proxyId, ThrottleType throttleType, int limit)
		{
			if (!this.proxyThrottlingConfigValues.ContainsKey(throttleType))
			{
				throw new ArgumentException("throttleType");
			}
			IDictionary<Guid, ThrottleConfigValues> dictionary = this.proxyThrottlingConfigValues[throttleType];
			lock (this.syncRoot)
			{
				ThrottleConfigValues throttleConfigValues = dictionary[Guid.Empty];
				if (dictionary.ContainsKey(proxyId))
				{
					throttleConfigValues = dictionary[proxyId];
				}
				ThrottleConfigValues throttleConfigValues2 = new ThrottleConfigValues(throttleConfigValues.Max, limit, throttleConfigValues.Enabled, throttleConfigValues.ProxyId);
				dictionary[proxyId] = throttleConfigValues2;
			}
		}

		// Token: 0x06020D25 RID: 134437 RVA: 0x00B5DE60 File Offset: 0x00B5C060
		internal bool IsEnabled(Guid proxyId, ThrottleType throttleType)
		{
			if (!this.proxyThrottlingConfigValues.ContainsKey(throttleType))
			{
				return false;
			}
			IDictionary<Guid, ThrottleConfigValues> dictionary = this.proxyThrottlingConfigValues[throttleType];
			bool flag = dictionary[Guid.Empty].Enabled;
			lock (this.syncRoot)
			{
				if (dictionary.ContainsKey(proxyId))
				{
					flag = dictionary[proxyId].Enabled;
				}
			}
			return flag;
		}

		// Token: 0x0401AAE1 RID: 109281
		private object syncRoot = new object();

		// Token: 0x0401AAE2 RID: 109282
		private IDictionary<ThrottleType, IDictionary<Guid, ThrottleConfigValues>> proxyThrottlingConfigValues = new Dictionary<ThrottleType, IDictionary<Guid, ThrottleConfigValues>>(1);
	}
}
