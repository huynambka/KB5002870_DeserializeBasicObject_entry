using System;
using System.Collections;
using System.Collections.Generic;
using System.Security;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000A15 RID: 2581
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPResourceTrackingRuleCollection : IEnumerable<SPResourceTrackingRule>, IEnumerable
	{
		// Token: 0x06006C21 RID: 27681 RVA: 0x0032E281 File Offset: 0x0032C481
		internal SPResourceTrackingRuleCollection(IDictionary<SPResourceTrackingRuleKey, SPResourceTrackingRuleValue> rules, SPResourceTrackingSettings parent, bool readWrite)
		{
			this.m_rules = rules;
			this.m_parent = parent;
			this.m_readWrite = readWrite;
		}

		// Token: 0x17001EAA RID: 7850
		// (get) Token: 0x06006C22 RID: 27682 RVA: 0x0032E29E File Offset: 0x0032C49E
		public int Count
		{
			get
			{
				return this.m_rules.Count;
			}
		}

		// Token: 0x06006C23 RID: 27683 RVA: 0x0032E408 File Offset: 0x0032C608
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public IEnumerator<SPResourceTrackingRule> GetEnumerator()
		{
			foreach (KeyValuePair<SPResourceTrackingRuleKey, SPResourceTrackingRuleValue> ruleSettings in this.m_rules)
			{
				KeyValuePair<SPResourceTrackingRuleKey, SPResourceTrackingRuleValue> keyValuePair = ruleSettings;
				SPResourceTrackingRuleKey key = keyValuePair.Key;
				KeyValuePair<SPResourceTrackingRuleKey, SPResourceTrackingRuleValue> keyValuePair2 = ruleSettings;
				yield return new SPResourceTrackingRule(key, keyValuePair2.Value, this.m_parent);
			}
			yield break;
		}

		// Token: 0x06006C24 RID: 27684 RVA: 0x0032E424 File Offset: 0x0032C624
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		// Token: 0x06006C25 RID: 27685 RVA: 0x0032E42C File Offset: 0x0032C62C
		public void Add(SPResourceKind kind, int throttlingLimit, int loggingLimit)
		{
			this.Add(kind, null, throttlingLimit, loggingLimit, null);
		}

		// Token: 0x06006C26 RID: 27686 RVA: 0x0032E439 File Offset: 0x0032C639
		public void Add(SPResourceKind kind, int throttlingLimit, int loggingLimit, Dictionary<string, SPResourceThrottlingThresholds> customThrottlingLimits)
		{
			this.AddInternal(kind, null, throttlingLimit, loggingLimit, customThrottlingLimits);
		}

		// Token: 0x06006C27 RID: 27687 RVA: 0x0032E447 File Offset: 0x0032C647
		public void Add(SPResourceKind kind, string appliesTo, int throttlingLimit, int loggingLimit, Dictionary<string, SPResourceThrottlingThresholds> customThrottlingLimits = null)
		{
			this.AddInternal(kind, appliesTo, throttlingLimit, loggingLimit, customThrottlingLimits);
		}

		// Token: 0x06006C28 RID: 27688 RVA: 0x0032E458 File Offset: 0x0032C658
		private void AddInternal(SPResourceKind kind, string appliesTo, int throttlingLimit, int loggingLimit, Dictionary<string, SPResourceThrottlingThresholds> customThrottlingLimits = null)
		{
			this.AssertReadWrite();
			SPResourceTrackingRuleKey spresourceTrackingRuleKey = new SPResourceTrackingRuleKey(kind, appliesTo);
			SPResourceTrackingRuleValue spresourceTrackingRuleValue = new SPResourceTrackingRuleValue(throttlingLimit, loggingLimit, customThrottlingLimits);
			this.m_rules.Add(spresourceTrackingRuleKey, spresourceTrackingRuleValue);
			this.m_parent.InvalidateCache();
		}

		// Token: 0x06006C29 RID: 27689 RVA: 0x0032E498 File Offset: 0x0032C698
		public SPResourceTrackingRule Get(SPResourceKind kind, string appliesTo)
		{
			SPResourceTrackingRuleKey spresourceTrackingRuleKey = new SPResourceTrackingRuleKey(kind, appliesTo);
			SPResourceTrackingRuleValue spresourceTrackingRuleValue = this.m_rules[spresourceTrackingRuleKey];
			return new SPResourceTrackingRule(spresourceTrackingRuleKey, spresourceTrackingRuleValue, this.m_parent);
		}

		// Token: 0x06006C2A RID: 27690 RVA: 0x0032E4C7 File Offset: 0x0032C6C7
		public SPResourceTrackingRule Get(SPResourceKind kind)
		{
			return this.Get(kind, null);
		}

		// Token: 0x06006C2B RID: 27691 RVA: 0x0032E4D4 File Offset: 0x0032C6D4
		internal bool TryGetValue(SPResourceKind kind, string appliesTo, out SPResourceTrackingRule rule)
		{
			SPResourceTrackingRuleKey spresourceTrackingRuleKey = new SPResourceTrackingRuleKey(kind, appliesTo);
			SPResourceTrackingRuleValue spresourceTrackingRuleValue = null;
			if (this.m_rules.TryGetValue(spresourceTrackingRuleKey, out spresourceTrackingRuleValue))
			{
				rule = new SPResourceTrackingRule(spresourceTrackingRuleKey, spresourceTrackingRuleValue, this.m_parent);
				return true;
			}
			rule = null;
			return false;
		}

		// Token: 0x06006C2C RID: 27692 RVA: 0x0032E510 File Offset: 0x0032C710
		internal void Remove(SPResourceTrackingRuleKey key)
		{
			this.AssertReadWrite();
			this.m_rules.Remove(key);
			this.m_parent.InvalidateCache();
		}

		// Token: 0x06006C2D RID: 27693 RVA: 0x0032E530 File Offset: 0x0032C730
		private void AssertReadWrite()
		{
			if (!this.m_readWrite)
			{
				throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
			}
		}

		// Token: 0x04003F94 RID: 16276
		private SPResourceTrackingSettings m_parent;

		// Token: 0x04003F95 RID: 16277
		private IDictionary<SPResourceTrackingRuleKey, SPResourceTrackingRuleValue> m_rules;

		// Token: 0x04003F96 RID: 16278
		private bool m_readWrite;
	}
}
