using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Security.Permissions;
using System.Text.RegularExpressions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x0200202F RID: 8239
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPClientVersionBlockingSettings : SPAutoSerializingObject
	{
		// Token: 0x17006176 RID: 24950
		// (get) Token: 0x0601448E RID: 83086 RVA: 0x007DA4EC File Offset: 0x007D86EC
		public ReadOnlyCollection<SPClientVersionBlockingRule> ClientVersionBlockingRules
		{
			get
			{
				if (this.m_clientVersionBlockingRules == null)
				{
					return null;
				}
				int index = 0;
				return new ReadOnlyCollection<SPClientVersionBlockingRule>(this.m_clientVersionBlockingRules.Select<SPClientVersionBlockingRule, SPClientVersionBlockingRule>((SPClientVersionBlockingRule entry) => new SPClientVersionBlockingRule(entry.UserAgentPatternRegex, entry.LowerBoundVersion, entry.UpperBoundVersion, index++, entry.IsValid)).ToList<SPClientVersionBlockingRule>());
			}
		}

		// Token: 0x0601448F RID: 83087 RVA: 0x007DA531 File Offset: 0x007D8731
		public SPClientVersionBlockingSettings()
		{
		}

		// Token: 0x06014490 RID: 83088 RVA: 0x007DA544 File Offset: 0x007D8744
		internal SPClientVersionBlockingSettings(List<SPClientVersionBlockingRule> initialRules)
		{
			foreach (SPClientVersionBlockingRule spclientVersionBlockingRule in initialRules)
			{
				this.m_clientVersionBlockingRules.Add(spclientVersionBlockingRule);
			}
		}

		// Token: 0x06014491 RID: 83089 RVA: 0x007DA5A8 File Offset: 0x007D87A8
		internal bool IsCurrentClientBlockedByRules()
		{
			return this.IsClientBlockedByRules(SPUserEngagement.GetUserAgent());
		}

		// Token: 0x06014492 RID: 83090 RVA: 0x007DA5B8 File Offset: 0x007D87B8
		internal bool IsClientBlockedByRules(string userAgent)
		{
			if (this.m_clientVersionBlockingRules == null)
			{
				this.m_clientVersionBlockingRules = new List<SPClientVersionBlockingRule>();
			}
			if (!string.IsNullOrEmpty(userAgent))
			{
				foreach (SPClientVersionBlockingRule spclientVersionBlockingRule in this.m_clientVersionBlockingRules)
				{
					if (spclientVersionBlockingRule.DoesRuleBlockClient(userAgent))
					{
						return true;
					}
				}
				return false;
			}
			return false;
		}

		// Token: 0x06014493 RID: 83091 RVA: 0x007DA630 File Offset: 0x007D8830
		public SPClientVersionBlockingRule InsertClientVersionBlockingRuleAt(int index, string userAgentPattern, string lowerBoundsVersionString, string upperBoundVersionString)
		{
			if (this.m_clientVersionBlockingRules == null)
			{
				this.m_clientVersionBlockingRules = new List<SPClientVersionBlockingRule>();
			}
			Regex regex = new Regex(userAgentPattern, RegexOptions.Compiled, TimeSpan.FromMilliseconds(50.0));
			Version version = (string.IsNullOrEmpty(lowerBoundsVersionString) ? null : Version.Parse(lowerBoundsVersionString));
			Version version2 = (string.IsNullOrEmpty(upperBoundVersionString) ? null : Version.Parse(upperBoundVersionString));
			int num = ((index > this.m_clientVersionBlockingRules.Count) ? this.m_clientVersionBlockingRules.Count : index);
			SPClientVersionBlockingRule spclientVersionBlockingRule = new SPClientVersionBlockingRule(regex, version, version2, num, true);
			this.m_clientVersionBlockingRules.Insert(num, spclientVersionBlockingRule);
			return spclientVersionBlockingRule;
		}

		// Token: 0x06014494 RID: 83092 RVA: 0x007DA6C5 File Offset: 0x007D88C5
		public bool TryRemoveClientVersionBlockingRuleAt(int index)
		{
			if (this.m_clientVersionBlockingRules == null)
			{
				this.m_clientVersionBlockingRules = new List<SPClientVersionBlockingRule>();
			}
			if (index >= this.m_clientVersionBlockingRules.Count)
			{
				return false;
			}
			this.m_clientVersionBlockingRules.RemoveAt(index);
			return true;
		}

		// Token: 0x0400D46A RID: 54378
		[Persisted]
		private List<SPClientVersionBlockingRule> m_clientVersionBlockingRules = new List<SPClientVersionBlockingRule>();
	}
}
