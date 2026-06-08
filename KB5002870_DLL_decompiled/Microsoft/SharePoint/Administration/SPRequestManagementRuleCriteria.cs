using System;
using System.Security.Permissions;
using System.Text.RegularExpressions;
using System.Web;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration;

[Serializable]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPRequestManagementRuleCriteria
{
	private SPRequestManagementRulePropertyType m_PropertyType;

	private string m_Value;

	private SPRequestManagementRuleMatchType m_MatchType;

	private string m_CustomHeaderName;

	private bool m_CaseSensitive;

	[NonSerialized]
	private Regex m_RegEx;

	public SPRequestManagementRulePropertyType PropertyType
	{
		get
		{
			return m_PropertyType;
		}
		set
		{
			m_PropertyType = value;
		}
	}

	public string Value
	{
		get
		{
			return m_Value;
		}
		set
		{
			m_Value = value;
		}
	}

	public SPRequestManagementRuleMatchType MatchType
	{
		get
		{
			return m_MatchType;
		}
		set
		{
			m_MatchType = value;
		}
	}

	public bool CaseSensitive
	{
		get
		{
			return m_CaseSensitive;
		}
		set
		{
			m_CaseSensitive = value;
		}
	}

	public string CustomHeaderName
	{
		get
		{
			return m_CustomHeaderName;
		}
		set
		{
			if (m_PropertyType != SPRequestManagementRulePropertyType.CustomHeader)
			{
				throw new ArgumentException("CustomHeaderName");
			}
			m_CustomHeaderName = value;
		}
	}

	internal Regex RegexValue
	{
		get
		{
			if (m_RegEx == null)
			{
				try
				{
					RegexOptions regexOptions = RegexOptions.Compiled;
					if (!CaseSensitive)
					{
						regexOptions |= RegexOptions.IgnoreCase;
					}
					m_RegEx = new Regex(Value, regexOptions);
				}
				catch (ArgumentException)
				{
					m_RegEx = null;
					ULS.SendTraceTag(104643u, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.Unexpected, "Criteria Regex value is not properly formatted '{0}'", Value);
				}
			}
			return m_RegEx;
		}
	}

	internal static string GetCriteriaValueFromRequest(HttpRequest r, SPRequestManagementRulePropertyType propertyType, string customHeaderName)
	{
		string text = propertyType switch
		{
			SPRequestManagementRulePropertyType.CustomHeader => r.Headers[customHeaderName], 
			SPRequestManagementRulePropertyType.Host => r.Headers["Host"], 
			SPRequestManagementRulePropertyType.HttpMethod => r.HttpMethod, 
			SPRequestManagementRulePropertyType.IP => r.UserHostAddress, 
			SPRequestManagementRulePropertyType.SoapAction => r.Headers["SoapAction"], 
			SPRequestManagementRulePropertyType.Url => (r.Url == null) ? string.Empty : r.Url.ToString(), 
			SPRequestManagementRulePropertyType.UrlReferrer => (r.UrlReferrer == null) ? string.Empty : r.UrlReferrer.ToString(), 
			SPRequestManagementRulePropertyType.UserAgent => r.UserAgent, 
			SPRequestManagementRulePropertyType.AppId => SPAppRequestContext.CurrentAppId, 
			SPRequestManagementRulePropertyType.AppTitle => SPAppRequestContext.CurrentAppTitle, 
			_ => throw new InvalidOperationException("Property Type not allowed"), 
		};
		if (text == null)
		{
			text = "";
		}
		return text;
	}

	internal bool EvaluateAgainstRequest(HttpRequest r)
	{
		string criteriaValueFromRequest = GetCriteriaValueFromRequest(r, PropertyType, CustomHeaderName);
		StringComparison comparisonType = StringComparison.Ordinal;
		if (!CaseSensitive)
		{
			comparisonType = StringComparison.OrdinalIgnoreCase;
		}
		bool result = false;
		switch (MatchType)
		{
		case SPRequestManagementRuleMatchType.Regex:
			if (RegexValue != null)
			{
				result = RegexValue.IsMatch(criteriaValueFromRequest);
			}
			break;
		case SPRequestManagementRuleMatchType.Equals:
			result = string.Equals(criteriaValueFromRequest, Value, comparisonType);
			break;
		case SPRequestManagementRuleMatchType.StartsWith:
			result = criteriaValueFromRequest.StartsWith(Value, comparisonType);
			break;
		case SPRequestManagementRuleMatchType.EndsWith:
			result = criteriaValueFromRequest.EndsWith(Value, comparisonType);
			break;
		case SPRequestManagementRuleMatchType.Contains:
			result = criteriaValueFromRequest.IndexOf(Value, comparisonType) >= 0;
			break;
		case SPRequestManagementRuleMatchType.NotContains:
			result = criteriaValueFromRequest.IndexOf(Value, comparisonType) < 0;
			break;
		default:
			ULS.SendTraceTag(34436614u, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.Unexpected, "Match Type not allowed", MatchType);
			return false;
		}
		return result;
	}
}
