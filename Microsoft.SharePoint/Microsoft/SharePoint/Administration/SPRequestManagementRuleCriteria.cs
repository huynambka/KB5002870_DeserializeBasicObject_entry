using System;
using System.Security.Permissions;
using System.Text.RegularExpressions;
using System.Web;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000AF8 RID: 2808
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[Serializable]
	public sealed class SPRequestManagementRuleCriteria
	{
		// Token: 0x17002331 RID: 9009
		// (get) Token: 0x060078D3 RID: 30931 RVA: 0x0037EC1E File Offset: 0x0037CE1E
		// (set) Token: 0x060078D4 RID: 30932 RVA: 0x0037EC26 File Offset: 0x0037CE26
		public SPRequestManagementRulePropertyType PropertyType
		{
			get
			{
				return this.m_PropertyType;
			}
			set
			{
				this.m_PropertyType = value;
			}
		}

		// Token: 0x17002332 RID: 9010
		// (get) Token: 0x060078D5 RID: 30933 RVA: 0x0037EC2F File Offset: 0x0037CE2F
		// (set) Token: 0x060078D6 RID: 30934 RVA: 0x0037EC37 File Offset: 0x0037CE37
		public string Value
		{
			get
			{
				return this.m_Value;
			}
			set
			{
				this.m_Value = value;
			}
		}

		// Token: 0x17002333 RID: 9011
		// (get) Token: 0x060078D7 RID: 30935 RVA: 0x0037EC40 File Offset: 0x0037CE40
		// (set) Token: 0x060078D8 RID: 30936 RVA: 0x0037EC48 File Offset: 0x0037CE48
		public SPRequestManagementRuleMatchType MatchType
		{
			get
			{
				return this.m_MatchType;
			}
			set
			{
				this.m_MatchType = value;
			}
		}

		// Token: 0x17002334 RID: 9012
		// (get) Token: 0x060078D9 RID: 30937 RVA: 0x0037EC51 File Offset: 0x0037CE51
		// (set) Token: 0x060078DA RID: 30938 RVA: 0x0037EC59 File Offset: 0x0037CE59
		public bool CaseSensitive
		{
			get
			{
				return this.m_CaseSensitive;
			}
			set
			{
				this.m_CaseSensitive = value;
			}
		}

		// Token: 0x17002335 RID: 9013
		// (get) Token: 0x060078DB RID: 30939 RVA: 0x0037EC62 File Offset: 0x0037CE62
		// (set) Token: 0x060078DC RID: 30940 RVA: 0x0037EC6A File Offset: 0x0037CE6A
		public string CustomHeaderName
		{
			get
			{
				return this.m_CustomHeaderName;
			}
			set
			{
				if (this.m_PropertyType != SPRequestManagementRulePropertyType.CustomHeader)
				{
					throw new ArgumentException("CustomHeaderName");
				}
				this.m_CustomHeaderName = value;
			}
		}

		// Token: 0x17002336 RID: 9014
		// (get) Token: 0x060078DD RID: 30941 RVA: 0x0037EC88 File Offset: 0x0037CE88
		internal Regex RegexValue
		{
			get
			{
				if (this.m_RegEx == null)
				{
					try
					{
						RegexOptions regexOptions = RegexOptions.Compiled;
						if (!this.CaseSensitive)
						{
							regexOptions |= RegexOptions.IgnoreCase;
						}
						this.m_RegEx = new Regex(this.Value, regexOptions);
					}
					catch (ArgumentException)
					{
						this.m_RegEx = null;
						ULS.SendTraceTag(104643U, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.Unexpected, "Criteria Regex value is not properly formatted '{0}'", new object[] { this.Value });
					}
				}
				return this.m_RegEx;
			}
		}

		// Token: 0x060078DF RID: 30943 RVA: 0x0037ED10 File Offset: 0x0037CF10
		internal static string GetCriteriaValueFromRequest(HttpRequest r, SPRequestManagementRulePropertyType propertyType, string customHeaderName)
		{
			string text;
			switch (propertyType)
			{
			case SPRequestManagementRulePropertyType.Url:
				text = ((r.Url == null) ? string.Empty : r.Url.ToString());
				break;
			case SPRequestManagementRulePropertyType.UrlReferrer:
				text = ((r.UrlReferrer == null) ? string.Empty : r.UrlReferrer.ToString());
				break;
			case SPRequestManagementRulePropertyType.UserAgent:
				text = r.UserAgent;
				break;
			case SPRequestManagementRulePropertyType.Host:
				text = r.Headers["Host"];
				break;
			case SPRequestManagementRulePropertyType.IP:
				text = r.UserHostAddress;
				break;
			case SPRequestManagementRulePropertyType.HttpMethod:
				text = r.HttpMethod;
				break;
			case SPRequestManagementRulePropertyType.SoapAction:
				text = r.Headers["SoapAction"];
				break;
			case SPRequestManagementRulePropertyType.CustomHeader:
				text = r.Headers[customHeaderName];
				break;
			case SPRequestManagementRulePropertyType.AppId:
				text = SPAppRequestContext.CurrentAppId;
				break;
			case SPRequestManagementRulePropertyType.AppTitle:
				text = SPAppRequestContext.CurrentAppTitle;
				break;
			default:
				throw new InvalidOperationException("Property Type not allowed");
			}
			if (text == null)
			{
				text = "";
			}
			return text;
		}

		// Token: 0x060078E0 RID: 30944 RVA: 0x0037EE18 File Offset: 0x0037D018
		internal bool EvaluateAgainstRequest(HttpRequest r)
		{
			string criteriaValueFromRequest = SPRequestManagementRuleCriteria.GetCriteriaValueFromRequest(r, this.PropertyType, this.CustomHeaderName);
			StringComparison stringComparison = StringComparison.Ordinal;
			if (!this.CaseSensitive)
			{
				stringComparison = StringComparison.OrdinalIgnoreCase;
			}
			bool flag = false;
			switch (this.MatchType)
			{
			case SPRequestManagementRuleMatchType.Equals:
				flag = string.Equals(criteriaValueFromRequest, this.Value, stringComparison);
				break;
			case SPRequestManagementRuleMatchType.Regex:
				if (this.RegexValue != null)
				{
					flag = this.RegexValue.IsMatch(criteriaValueFromRequest);
				}
				break;
			case SPRequestManagementRuleMatchType.StartsWith:
				flag = criteriaValueFromRequest.StartsWith(this.Value, stringComparison);
				break;
			case SPRequestManagementRuleMatchType.EndsWith:
				flag = criteriaValueFromRequest.EndsWith(this.Value, stringComparison);
				break;
			case SPRequestManagementRuleMatchType.Contains:
				flag = criteriaValueFromRequest.IndexOf(this.Value, stringComparison) >= 0;
				break;
			case SPRequestManagementRuleMatchType.NotContains:
				flag = criteriaValueFromRequest.IndexOf(this.Value, stringComparison) < 0;
				break;
			default:
				ULS.SendTraceTag(34436614U, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.Unexpected, "Match Type not allowed", new object[] { this.MatchType });
				return false;
			}
			return flag;
		}

		// Token: 0x040044AF RID: 17583
		private SPRequestManagementRulePropertyType m_PropertyType;

		// Token: 0x040044B0 RID: 17584
		private string m_Value;

		// Token: 0x040044B1 RID: 17585
		private SPRequestManagementRuleMatchType m_MatchType;

		// Token: 0x040044B2 RID: 17586
		private string m_CustomHeaderName;

		// Token: 0x040044B3 RID: 17587
		private bool m_CaseSensitive;

		// Token: 0x040044B4 RID: 17588
		[NonSerialized]
		private Regex m_RegEx;
	}
}
