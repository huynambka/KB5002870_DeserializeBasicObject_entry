using System;
using System.Security.Permissions;
using System.Text.RegularExpressions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x02002030 RID: 8240
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public class SPClientVersionBlockingRule : SPAutoSerializingObject
	{
		// Token: 0x17006177 RID: 24951
		// (get) Token: 0x06014495 RID: 83093 RVA: 0x007DA6F7 File Offset: 0x007D88F7
		// (set) Token: 0x06014496 RID: 83094 RVA: 0x007DA6FF File Offset: 0x007D88FF
		public int IndexInRuleCollection { get; private set; }

		// Token: 0x17006178 RID: 24952
		// (get) Token: 0x06014497 RID: 83095 RVA: 0x007DA708 File Offset: 0x007D8908
		// (set) Token: 0x06014498 RID: 83096 RVA: 0x007DA710 File Offset: 0x007D8910
		public string UserAgentPattern
		{
			get
			{
				return this.m_userAgentPattern;
			}
			private set
			{
				this.m_userAgentPattern = value;
			}
		}

		// Token: 0x17006179 RID: 24953
		// (get) Token: 0x06014499 RID: 83097 RVA: 0x007DA719 File Offset: 0x007D8919
		// (set) Token: 0x0601449A RID: 83098 RVA: 0x007DA721 File Offset: 0x007D8921
		public Version LowerBoundVersion
		{
			get
			{
				return this.m_lowerBoundVersion;
			}
			private set
			{
				this.m_lowerBoundVersion = value;
			}
		}

		// Token: 0x1700617A RID: 24954
		// (get) Token: 0x0601449B RID: 83099 RVA: 0x007DA72A File Offset: 0x007D892A
		// (set) Token: 0x0601449C RID: 83100 RVA: 0x007DA732 File Offset: 0x007D8932
		public Version UpperBoundVersion
		{
			get
			{
				return this.m_upperBoundVersion;
			}
			private set
			{
				this.m_upperBoundVersion = value;
			}
		}

		// Token: 0x1700617B RID: 24955
		// (get) Token: 0x0601449D RID: 83101 RVA: 0x007DA73C File Offset: 0x007D893C
		// (set) Token: 0x0601449E RID: 83102 RVA: 0x007DA8E3 File Offset: 0x007D8AE3
		public bool IsValid
		{
			get
			{
				if (!this.m_isValid)
				{
					return this.m_isValid;
				}
				if (this.LowerBoundVersion != null && this.UpperBoundVersion == null)
				{
					ULS.SendTraceTag(6350404U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPClientVersionBlockingRule.IsValid: Rule invalid. Has null UpperBoundVersion with non-null LowerBoundVersion.LowerBoundVersion {0} UserAgentPattern {1}.", new object[] { this.LowerBoundVersion, this.m_userAgentPattern });
					this.m_isValid = false;
				}
				else if (this.LowerBoundVersion != null && this.UpperBoundVersion != null && this.UpperBoundVersion < this.LowerBoundVersion)
				{
					ULS.SendTraceTag(6350405U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPClientVersionBlockingRule.IsValid: Rule invalid. UpperBoundVersion {0} is lower than LowerBoundVersion {1}. UserAgentPattern {2}", new object[] { this.UpperBoundVersion, this.LowerBoundVersion, this.m_userAgentPattern });
					this.m_isValid = false;
				}
				else if (this.LowerBoundVersion != null && this.UpperBoundVersion != null && this.UpperBoundVersion == this.LowerBoundVersion)
				{
					ULS.SendTraceTag(6350406U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPClientVersionBlockingRule.IsValid: Rule invalid. UpperBoundVersion {0} is equal to LowerBoundVersion {1}. UserAgentPattern {2}", new object[] { this.UpperBoundVersion, this.LowerBoundVersion, this.m_userAgentPattern });
					this.m_isValid = false;
				}
				else if (this.UserAgentPatternRegex == null)
				{
					ULS.SendTraceTag(6350407U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPClientVersionBlockingRule.IsValid: Rule invalid. Has null user agent pattern. LowerBoundVersion {0} UpperBoundVersion {1}", new object[] { this.LowerBoundVersion, this.UpperBoundVersion });
					this.m_isValid = false;
				}
				else
				{
					this.m_isValid = true;
				}
				return this.m_isValid;
			}
			private set
			{
				this.m_isValid = value;
			}
		}

		// Token: 0x1700617C RID: 24956
		// (get) Token: 0x0601449F RID: 83103 RVA: 0x007DA8EC File Offset: 0x007D8AEC
		internal Regex UserAgentPatternRegex
		{
			get
			{
				if (this.m_userAgentPatternRegex == null)
				{
					try
					{
						this.m_userAgentPatternRegex = new Regex(this.m_userAgentPattern, RegexOptions.Compiled, TimeSpan.FromMilliseconds(50.0));
					}
					catch (ArgumentException)
					{
						ULS.SendTraceTag(6350408U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPClientVersionBlockingRule.UserAgentPatternRegex: User agent pattern corrupted: {0}", new object[] { this.m_userAgentPattern });
					}
				}
				return this.m_userAgentPatternRegex;
			}
		}

		// Token: 0x060144A0 RID: 83104 RVA: 0x007DA964 File Offset: 0x007D8B64
		public SPClientVersionBlockingRule()
		{
		}

		// Token: 0x060144A1 RID: 83105 RVA: 0x007DA96C File Offset: 0x007D8B6C
		internal SPClientVersionBlockingRule(Regex userAgentPattern, Version lowerBoundVersion, Version upperBoundVersion, int indexInRuleCollection = -1, bool isValid = true)
		{
			if (isValid)
			{
				if (upperBoundVersion == null && lowerBoundVersion != null)
				{
					throw new ArgumentException("Upper bound version cannot be null when lower bound version is set. This would block all future client versions and there is no way for a user to downgrade their client.");
				}
				if (upperBoundVersion != null && lowerBoundVersion != null && upperBoundVersion == lowerBoundVersion)
				{
					throw new ArgumentException("Upper bound version and lower bound version cannot be equal. If you want to block a single version, add a rule with null versions and a specific User-Agent for the single version.");
				}
				if (upperBoundVersion != null && lowerBoundVersion != null && upperBoundVersion < lowerBoundVersion)
				{
					throw new ArgumentException("Upper bound version cannot be lower than lower bound version.");
				}
				if (userAgentPattern == null)
				{
					throw new ArgumentException("User agent pattern cannot be null.");
				}
			}
			this.IsValid = isValid;
			this.IndexInRuleCollection = indexInRuleCollection;
			this.LowerBoundVersion = lowerBoundVersion;
			this.UpperBoundVersion = upperBoundVersion;
			this.UserAgentPattern = ((userAgentPattern == null) ? null : userAgentPattern.ToString());
			this.m_userAgentPatternRegex = userAgentPattern;
		}

		// Token: 0x060144A2 RID: 83106 RVA: 0x007DAA34 File Offset: 0x007D8C34
		internal bool DoesRuleBlockClient(string userAgent)
		{
			if (this.IsValid)
			{
				try
				{
					Match match = this.UserAgentPatternRegex.Match(userAgent);
					if (match.Success)
					{
						if (this.LowerBoundVersion == null && this.UpperBoundVersion == null)
						{
							ULS.SendTraceTag(6350409U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPClientVersionBlockingRule.DoesRuleBlockClient: Client blocked by null version rule. User-Agent: {0}; UserAgentPattern: {1}", new object[] { userAgent, this.m_userAgentPattern });
							return true;
						}
						string value = match.Groups["version"].Value;
						Version version;
						if (string.IsNullOrEmpty(value) || !Version.TryParse(value, out version))
						{
							ULS.SendTraceTag(6350410U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPClientVersionBlockingRule.DoesRuleBlockClient: Rule set incorrectly. UserAgentPattern: {0}; LowerBoundVersion: {1}; UpperBoundVersion: {2}; UserAgent: {3}", new object[] { this.m_userAgentPattern, this.LowerBoundVersion, this.UpperBoundVersion, userAgent });
							this.IsValid = false;
							return false;
						}
						if ((this.LowerBoundVersion == null && version < this.UpperBoundVersion) || (this.LowerBoundVersion != null && this.UpperBoundVersion != null && version >= this.LowerBoundVersion && version < this.UpperBoundVersion))
						{
							ULS.SendTraceTag(6350411U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPClientVersionBlockingRule.DoesRuleBlockClient: Client is blocked. User-Agent: {0}; ClientVersion: {1}; LowerBoundVersion: {2}; UpperBoundVersion: {3}", new object[] { userAgent, version, this.LowerBoundVersion, this.UpperBoundVersion });
							return true;
						}
					}
				}
				catch (RegexMatchTimeoutException)
				{
					ULS.SendTraceTag(6350412U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "SPClientVersionBlockingRule.DoesRuleBlockClient: Rule regex evaluation timeout. Pattern: {0}; LowerBoundVersion: {1}; UpperBoundVersion: {2}; UserAgent: {3}", new object[] { this.m_userAgentPattern, this.LowerBoundVersion, this.UpperBoundVersion, userAgent });
				}
				return false;
			}
			return false;
		}

		// Token: 0x0400D46B RID: 54379
		public const int RegexEvaluationTimeout = 50;

		// Token: 0x0400D46C RID: 54380
		[Persisted]
		private string m_userAgentPattern;

		// Token: 0x0400D46D RID: 54381
		private Regex m_userAgentPatternRegex;

		// Token: 0x0400D46E RID: 54382
		[Persisted]
		private Version m_lowerBoundVersion;

		// Token: 0x0400D46F RID: 54383
		[Persisted]
		private Version m_upperBoundVersion;

		// Token: 0x0400D470 RID: 54384
		[Persisted]
		private bool m_isValid;
	}
}
