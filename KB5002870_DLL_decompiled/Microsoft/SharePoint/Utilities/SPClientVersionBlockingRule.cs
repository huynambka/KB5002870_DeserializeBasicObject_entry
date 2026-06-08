using System;
using System.Security.Permissions;
using System.Text.RegularExpressions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Utilities;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPClientVersionBlockingRule : SPAutoSerializingObject
{
	public const int RegexEvaluationTimeout = 50;

	[Persisted]
	private string m_userAgentPattern;

	private Regex m_userAgentPatternRegex;

	[Persisted]
	private Version m_lowerBoundVersion;

	[Persisted]
	private Version m_upperBoundVersion;

	[Persisted]
	private bool m_isValid;

	public int IndexInRuleCollection { get; private set; }

	public string UserAgentPattern
	{
		get
		{
			return m_userAgentPattern;
		}
		private set
		{
			m_userAgentPattern = value;
		}
	}

	public Version LowerBoundVersion
	{
		get
		{
			return m_lowerBoundVersion;
		}
		private set
		{
			m_lowerBoundVersion = value;
		}
	}

	public Version UpperBoundVersion
	{
		get
		{
			return m_upperBoundVersion;
		}
		private set
		{
			m_upperBoundVersion = value;
		}
	}

	public bool IsValid
	{
		get
		{
			if (!m_isValid)
			{
				return m_isValid;
			}
			if (LowerBoundVersion != null && UpperBoundVersion == null)
			{
				ULS.SendTraceTag(6350404u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPClientVersionBlockingRule.IsValid: Rule invalid. Has null UpperBoundVersion with non-null LowerBoundVersion.LowerBoundVersion {0} UserAgentPattern {1}.", LowerBoundVersion, m_userAgentPattern);
				m_isValid = false;
			}
			else if (LowerBoundVersion != null && UpperBoundVersion != null && UpperBoundVersion < LowerBoundVersion)
			{
				ULS.SendTraceTag(6350405u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPClientVersionBlockingRule.IsValid: Rule invalid. UpperBoundVersion {0} is lower than LowerBoundVersion {1}. UserAgentPattern {2}", UpperBoundVersion, LowerBoundVersion, m_userAgentPattern);
				m_isValid = false;
			}
			else if (LowerBoundVersion != null && UpperBoundVersion != null && UpperBoundVersion == LowerBoundVersion)
			{
				ULS.SendTraceTag(6350406u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPClientVersionBlockingRule.IsValid: Rule invalid. UpperBoundVersion {0} is equal to LowerBoundVersion {1}. UserAgentPattern {2}", UpperBoundVersion, LowerBoundVersion, m_userAgentPattern);
				m_isValid = false;
			}
			else if (UserAgentPatternRegex == null)
			{
				ULS.SendTraceTag(6350407u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPClientVersionBlockingRule.IsValid: Rule invalid. Has null user agent pattern. LowerBoundVersion {0} UpperBoundVersion {1}", LowerBoundVersion, UpperBoundVersion);
				m_isValid = false;
			}
			else
			{
				m_isValid = true;
			}
			return m_isValid;
		}
		private set
		{
			m_isValid = value;
		}
	}

	internal Regex UserAgentPatternRegex
	{
		get
		{
			if (m_userAgentPatternRegex == null)
			{
				try
				{
					m_userAgentPatternRegex = new Regex(m_userAgentPattern, RegexOptions.Compiled, TimeSpan.FromMilliseconds(50.0));
				}
				catch (ArgumentException)
				{
					ULS.SendTraceTag(6350408u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPClientVersionBlockingRule.UserAgentPatternRegex: User agent pattern corrupted: {0}", m_userAgentPattern);
				}
			}
			return m_userAgentPatternRegex;
		}
	}

	public SPClientVersionBlockingRule()
	{
	}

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
		IsValid = isValid;
		IndexInRuleCollection = indexInRuleCollection;
		LowerBoundVersion = lowerBoundVersion;
		UpperBoundVersion = upperBoundVersion;
		UserAgentPattern = userAgentPattern?.ToString();
		m_userAgentPatternRegex = userAgentPattern;
	}

	internal bool DoesRuleBlockClient(string userAgent)
	{
		if (IsValid)
		{
			try
			{
				Match match = UserAgentPatternRegex.Match(userAgent);
				if (match.Success)
				{
					if (LowerBoundVersion == null && UpperBoundVersion == null)
					{
						ULS.SendTraceTag(6350409u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPClientVersionBlockingRule.DoesRuleBlockClient: Client blocked by null version rule. User-Agent: {0}; UserAgentPattern: {1}", userAgent, m_userAgentPattern);
						return true;
					}
					string value = match.Groups["version"].Value;
					if (string.IsNullOrEmpty(value) || !Version.TryParse(value, out var result))
					{
						ULS.SendTraceTag(6350410u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPClientVersionBlockingRule.DoesRuleBlockClient: Rule set incorrectly. UserAgentPattern: {0}; LowerBoundVersion: {1}; UpperBoundVersion: {2}; UserAgent: {3}", m_userAgentPattern, LowerBoundVersion, UpperBoundVersion, userAgent);
						IsValid = false;
						return false;
					}
					if ((LowerBoundVersion == null && result < UpperBoundVersion) || (LowerBoundVersion != null && UpperBoundVersion != null && result >= LowerBoundVersion && result < UpperBoundVersion))
					{
						ULS.SendTraceTag(6350411u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPClientVersionBlockingRule.DoesRuleBlockClient: Client is blocked. User-Agent: {0}; ClientVersion: {1}; LowerBoundVersion: {2}; UpperBoundVersion: {3}", userAgent, result, LowerBoundVersion, UpperBoundVersion);
						return true;
					}
				}
			}
			catch (RegexMatchTimeoutException)
			{
				ULS.SendTraceTag(6350412u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "SPClientVersionBlockingRule.DoesRuleBlockClient: Rule regex evaluation timeout. Pattern: {0}; LowerBoundVersion: {1}; UpperBoundVersion: {2}; UserAgent: {3}", m_userAgentPattern, LowerBoundVersion, UpperBoundVersion, userAgent);
			}
		}
		return false;
	}
}
