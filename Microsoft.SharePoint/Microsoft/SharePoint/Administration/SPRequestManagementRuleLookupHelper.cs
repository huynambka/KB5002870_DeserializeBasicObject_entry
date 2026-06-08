using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000AFA RID: 2810
	internal abstract class SPRequestManagementRuleLookupHelper<T> where T : SPRequestManagementRule
	{
		// Token: 0x060078EC RID: 30956 RVA: 0x0037F3AD File Offset: 0x0037D5AD
		public SPRequestManagementRuleLookupHelper(SPRequestManagementSettings settings)
		{
			this.m_RequestManagementSettings = settings;
		}

		// Token: 0x060078ED RID: 30957 RVA: 0x0037F3D4 File Offset: 0x0037D5D4
		internal void Add(T rule)
		{
			if (rule == null)
			{
				throw new ArgumentNullException("rule");
			}
			int num = rule.Criteria.Count<SPRequestManagementRuleCriteria>();
			if (num != 1)
			{
				ULS.SendTraceTag(104644U, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.VerboseEx, "Lookup helper adding standard rule '{0}' with criteria count '{1}'", new object[] { rule.Name, num });
				this.m_StandardRules.Add(rule);
				return;
			}
			SPRequestManagementRuleCriteria sprequestManagementRuleCriteria = rule.Criteria.First<SPRequestManagementRuleCriteria>();
			SPRequestManagementRuleLookupHelper<T>.SPRequestManagementPropertyValueKey sprequestManagementPropertyValueKey = new SPRequestManagementRuleLookupHelper<T>.SPRequestManagementPropertyValueKey(sprequestManagementRuleCriteria.PropertyType, sprequestManagementRuleCriteria.MatchType, sprequestManagementRuleCriteria.CaseSensitive, sprequestManagementRuleCriteria.CustomHeaderName);
			if (sprequestManagementRuleCriteria.MatchType == SPRequestManagementRuleMatchType.Regex || sprequestManagementRuleCriteria.MatchType == SPRequestManagementRuleMatchType.Contains || sprequestManagementRuleCriteria.MatchType == SPRequestManagementRuleMatchType.NotContains)
			{
				ULS.SendTraceTag(104645U, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.VerboseEx, "Lookup helper adding {0} rule '{1}'", new object[] { sprequestManagementRuleCriteria.MatchType, rule.Name });
				this.m_StandardRules.Add(rule);
				return;
			}
			if (sprequestManagementRuleCriteria.MatchType == SPRequestManagementRuleMatchType.StartsWith || sprequestManagementRuleCriteria.MatchType == SPRequestManagementRuleMatchType.EndsWith)
			{
				sprequestManagementPropertyValueKey.SubstringLength = sprequestManagementRuleCriteria.Value.Length;
			}
			string text = sprequestManagementRuleCriteria.Value;
			if (!sprequestManagementPropertyValueKey.CaseSensitive)
			{
				text = text.ToUpperInvariant();
			}
			if (!this.m_CriteriaLookup.ContainsKey(sprequestManagementPropertyValueKey))
			{
				this.m_CriteriaLookup.Add(sprequestManagementPropertyValueKey, new Dictionary<string, List<T>>());
			}
			if (!this.m_CriteriaLookup[sprequestManagementPropertyValueKey].ContainsKey(text))
			{
				this.m_CriteriaLookup[sprequestManagementPropertyValueKey][text] = new List<T>();
			}
			this.m_CriteriaLookup[sprequestManagementPropertyValueKey][text].Add(rule);
		}

		// Token: 0x060078EE RID: 30958 RVA: 0x0037F590 File Offset: 0x0037D790
		internal List<T> GetMatchingRulesForRequest(HttpRequest request)
		{
			List<T> list = new List<T>();
			foreach (T t in this.m_StandardRules)
			{
				if (t.EvaluateRule(request))
				{
					list.Add(t);
				}
			}
			foreach (KeyValuePair<SPRequestManagementRuleLookupHelper<T>.SPRequestManagementPropertyValueKey, Dictionary<string, List<T>>> keyValuePair in this.m_CriteriaLookup)
			{
				string criteriaValueFromRequest = SPRequestManagementRuleCriteria.GetCriteriaValueFromRequest(request, keyValuePair.Key.PropertyType, keyValuePair.Key.CustomHeader);
				string text = criteriaValueFromRequest;
				if (criteriaValueFromRequest.Length > keyValuePair.Key.SubstringLength)
				{
					if (keyValuePair.Key.MatchType == SPRequestManagementRuleMatchType.StartsWith)
					{
						text = criteriaValueFromRequest.Substring(0, keyValuePair.Key.SubstringLength);
					}
					else if (keyValuePair.Key.MatchType == SPRequestManagementRuleMatchType.EndsWith)
					{
						text = criteriaValueFromRequest.Substring(criteriaValueFromRequest.Length - keyValuePair.Key.SubstringLength);
					}
				}
				if (!keyValuePair.Key.CaseSensitive)
				{
					text = text.ToUpperInvariant();
				}
				if (keyValuePair.Value.ContainsKey(text))
				{
					ULS.SendTraceTag(1120155U, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.Verbose, "Found set of rules that match against header '{0}' with match type '{1}' and value '{2}'", new object[]
					{
						string.IsNullOrEmpty(keyValuePair.Key.CustomHeader) ? keyValuePair.Key.PropertyType.ToString() : keyValuePair.Key.CustomHeader,
						keyValuePair.Key.MatchType.ToString(),
						criteriaValueFromRequest
					});
					if (keyValuePair.Value[text] != null)
					{
						foreach (T t2 in keyValuePair.Value[text])
						{
							if (t2 == null || t2.Expiration < DateTime.Now)
							{
								ULS.SendTraceTag(1622677U, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.VerboseEx, "Routing rule is null or expired with name '{0}'", new object[] { (t2 == null) ? "(null)" : t2.Name });
							}
							else if (!SPKillSwitch.IsActivated(SPRequestManagementRule.AppNameThrottling, "11/2/2017", "AppNameThrottling") && t2.RequiresAuthentication && !SPAppRequestContext.IsInitialized)
							{
								ULS.SendTraceTag(25262039U, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.VerboseEx, "Bypassing rule that requires auth '{0}'", new object[] { t2.Name });
							}
							else
							{
								ULS.SendTraceTag(2229782U, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.Verbose, "Rule '{0}' matched request", new object[] { t2.Name });
								list.Add(t2);
							}
						}
					}
				}
			}
			return list;
		}

		// Token: 0x040044BF RID: 17599
		protected Dictionary<SPRequestManagementRuleLookupHelper<T>.SPRequestManagementPropertyValueKey, Dictionary<string, List<T>>> m_CriteriaLookup = new Dictionary<SPRequestManagementRuleLookupHelper<T>.SPRequestManagementPropertyValueKey, Dictionary<string, List<T>>>();

		// Token: 0x040044C0 RID: 17600
		protected List<T> m_StandardRules = new List<T>();

		// Token: 0x040044C1 RID: 17601
		protected SPRequestManagementSettings m_RequestManagementSettings;

		// Token: 0x02000AFB RID: 2811
		internal struct SPRequestManagementPropertyValueKey
		{
			// Token: 0x060078EF RID: 30959 RVA: 0x0037F8F0 File Offset: 0x0037DAF0
			public SPRequestManagementPropertyValueKey(SPRequestManagementRulePropertyType propertyType, SPRequestManagementRuleMatchType matchType, bool caseSensitive, string customHeader)
			{
				this = new SPRequestManagementRuleLookupHelper<T>.SPRequestManagementPropertyValueKey(propertyType, matchType, caseSensitive, customHeader, 0);
			}

			// Token: 0x060078F0 RID: 30960 RVA: 0x0037F8FE File Offset: 0x0037DAFE
			public SPRequestManagementPropertyValueKey(SPRequestManagementRulePropertyType propertyType, SPRequestManagementRuleMatchType matchType, bool caseSensitive, string customHeader, int substringLength)
			{
				this.PropertyType = propertyType;
				this.MatchType = matchType;
				this.CaseSensitive = caseSensitive;
				this.CustomHeader = customHeader ?? string.Empty;
				this.SubstringLength = substringLength;
			}

			// Token: 0x060078F1 RID: 30961 RVA: 0x0037F930 File Offset: 0x0037DB30
			public override bool Equals(object obj)
			{
				bool flag = false;
				if (obj is SPRequestManagementRuleLookupHelper<T>.SPRequestManagementPropertyValueKey)
				{
					SPRequestManagementRuleLookupHelper<T>.SPRequestManagementPropertyValueKey sprequestManagementPropertyValueKey = (SPRequestManagementRuleLookupHelper<T>.SPRequestManagementPropertyValueKey)obj;
					flag = this.PropertyType == sprequestManagementPropertyValueKey.PropertyType && this.MatchType == sprequestManagementPropertyValueKey.MatchType && this.CaseSensitive == sprequestManagementPropertyValueKey.CaseSensitive && string.Equals(this.CustomHeader, sprequestManagementPropertyValueKey.CustomHeader, StringComparison.Ordinal) && this.SubstringLength == sprequestManagementPropertyValueKey.SubstringLength;
				}
				return flag;
			}

			// Token: 0x060078F2 RID: 30962 RVA: 0x0037F9A4 File Offset: 0x0037DBA4
			public override int GetHashCode()
			{
				return this.PropertyType.GetHashCode() ^ this.MatchType.GetHashCode() ^ this.CaseSensitive.GetHashCode() ^ this.CustomHeader.GetHashCode() ^ this.SubstringLength.GetHashCode();
			}

			// Token: 0x040044C2 RID: 17602
			public SPRequestManagementRulePropertyType PropertyType;

			// Token: 0x040044C3 RID: 17603
			public SPRequestManagementRuleMatchType MatchType;

			// Token: 0x040044C4 RID: 17604
			public bool CaseSensitive;

			// Token: 0x040044C5 RID: 17605
			public string CustomHeader;

			// Token: 0x040044C6 RID: 17606
			public int SubstringLength;
		}
	}
}
