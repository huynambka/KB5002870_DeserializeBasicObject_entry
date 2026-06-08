using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using Microsoft.Office.CompliancePolicy.Classification;
using Microsoft.Office.CompliancePolicy.ComplianceData;
using Microsoft.Office.CompliancePolicy.PolicyEvaluation;
using Microsoft.Office.RecordsManagement.Internal;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Email;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Publishing;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.CompliancePolicy.SharePoint;

public class SPGenerateIncidentReportAction : GenerateIncidentReportAction
{
	internal delegate void ErrorTracerDelegate(string errorInfo);

	private static class SpecialRecipients
	{
		internal const string LastModifier = "LastModifier";

		internal const string Owner = "Owner";

		internal const string SiteAdmin = "SiteAdmin";
	}

	internal const string LineTerminator = "<br />\r\n";

	internal const string ReportSenderAddress = "<>";

	private const int MaxClassificationMatchLineCount = 20;

	private static string[] specialRecipients = new string[3] { "LastModifier", "Owner", "SiteAdmin" };

	internal static readonly string ContentTitlesAppliedActionsTitle = "";

	internal static Dictionary<Type, string> ActionDescriptionResources = new Dictionary<Type, string>
	{
		{
			typeof(SPBlockAccessAction),
			SPLocalizedStrings.LocalizedStrings.ResxBlockAccessActionDescription
		},
		{
			typeof(SPRuntimeAccessControlAction),
			SPLocalizedStrings.LocalizedStrings.ResxBlockGuestAccessActionDescription
		}
	};

	private static ILookup<Guid, ClientClassificationContext> EmptyClassificationContextLookup = Enumerable.Empty<ClientClassificationContext>().ToLookup((ClientClassificationContext k) => Guid.Empty);

	public SPGenerateIncidentReportAction(List<Argument> arguments, string externalName)
		: base(arguments, externalName)
	{
	}

	public SPGenerateIncidentReportAction(ActionData actionData, CreationContext creationContext)
		: base(actionData, creationContext)
	{
	}

	public new static Microsoft.Office.CompliancePolicy.PolicyEvaluation.Action Create(ActionData actionData, CreationContext creationContext)
	{
		if (SPPolicyParserFactory.IsUndoAction("GenerateIncidentReport", actionData.Arguments))
		{
			return new SPUndoNoOpAction("GenerateIncidentReport");
		}
		return new SPGenerateIncidentReportAction(actionData, creationContext);
	}

	public override bool ShouldApplyToItem(ComplianceItem item)
	{
		if (base.ShouldApplyToItem(item))
		{
			return SPComplianceUtility.IsUnifiedDlpSendMailFlightEnabled();
		}
		return false;
	}

	protected override ExecutionControl OnExecute(PolicyEvaluationContext context)
	{
		//IL_043a: Expected O, but got Unknown
		context.TraceAndLogVerbose("SPGenerateInidentReportAction OnExecute");
		Guid result = Guid.Empty;
		if (context != null)
		{
			Guid.TryParse(context.TenantId, out result);
		}
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SPGenerateIncidentReportAction::OnExecute", TaggingUtilities.ReserveTag(18903616u), TaggingUtilities.ReserveTag(18903617u), TaggingUtilities.ReserveTag(18903618u), string.Empty, result, null, null, (SPLogType)1);
		try
		{
			if (!ShouldApplyToItem(context.SourceItem))
			{
				context.TraceAndLogInformation("Mail notification is skipped for Item {0}", context.SourceItem.Id);
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(18903619u), "Mail notification is skipped either because email not enabled or item is not changed.");
				return ExecutionControl.Execute;
			}
			SPListItemComplianceItem sPListItemComplianceItem = SPComplianceUtility.GetSPListItemComplianceItem(context);
			SPWeb web = sPListItemComplianceItem.ListItem.Web;
			string text = GenerateSubject(context);
			string text2 = GenerateContent(context, base.ContentOptions);
			ISet<string> set = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
			foreach (string recipient in base.RecipientList)
			{
				IEnumerable<string> enumerable = GetSpecialRecipients(recipient, web, sPListItemComplianceItem, delegate(string errorInfo)
				{
					context.TraceAndLogError(null, errorInfo);
				});
				foreach (string item in enumerable)
				{
					if (!string.IsNullOrWhiteSpace(item))
					{
						if (!set.Contains(item))
						{
							if (SPMailMessageHelper.TryCreateMailAddress(item, out var result2))
							{
								if (!CommonUtilities.SendEmail(web, result2.Address, text, text2, "text/html"))
								{
									string message = $"SPGenerateIncidentReportAction: Mail send failed. Subject: '{text}'. Recipient: '{item}'";
									sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(18903620u), message);
									throw new PolicyEvaluationTransientException(message, null, isPerObjectException: true);
								}
								set.Add(item);
								ULS.SendTraceTag(36525647u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Monitorable, ActionUtils.GenerateMailContextString(RuleActionType.GenerateIncidentReport, "Send Mail :: Success", context.TenantId, sPListItemComplianceItem.ListItem.Web.Site.ID.ToString(), sPListItemComplianceItem.ComplianceItemProperties.UniqueId, context.CurrentRule.ImmutableId.ToString(), text, item, recipient));
							}
							else
							{
								ULS.SendTraceTag(18903621u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Monitorable, ActionUtils.GenerateMailContextString(RuleActionType.GenerateIncidentReport, "Send Mail :: skipping invalid recipient", context.TenantId, sPListItemComplianceItem.ListItem.Web.Site.ID.ToString(), sPListItemComplianceItem.ComplianceItemProperties.UniqueId, context.CurrentRule.ImmutableId.ToString(), text, item, recipient));
							}
						}
						else
						{
							ULS.SendTraceTag(18903622u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, ActionUtils.GenerateMailContextString(RuleActionType.GenerateIncidentReport, "Send Mail :: skipping duplicate recipient", context.TenantId, sPListItemComplianceItem.ListItem.Web.Site.ID.ToString(), sPListItemComplianceItem.ComplianceItemProperties.UniqueId, context.CurrentRule.ImmutableId.ToString(), text, item, recipient));
						}
					}
					else
					{
						ULS.SendTraceTag(18903623u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, ActionUtils.GenerateMailContextString(RuleActionType.GenerateIncidentReport, "Send Mail :: skipping blank recipient", context.TenantId, sPListItemComplianceItem.ListItem.Web.Site.ID.ToString(), sPListItemComplianceItem.ComplianceItemProperties.UniqueId, context.CurrentRule.ImmutableId.ToString(), text, item, recipient));
					}
				}
			}
			sPReliabilityMonitor.Success();
			return ExecutionControl.Execute;
		}
		catch (SPException ex)
		{
			SPException ex2 = ex;
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(18903624u), (Exception)(object)ex2);
			throw new PolicyEvaluationTransientException("SPGenerateIncidentReportAction OnExecute SPException", (Exception)(object)ex2, isPerObjectException: true);
		}
	}

	internal static string GenerateContent(PolicyEvaluationContext context, GirContentOptions contentOptions)
	{
		SPHtmlEmailWriter sPHtmlEmailWriter = new SPHtmlEmailWriter(new StringBuilder());
		sPHtmlEmailWriter.Write(SPLocalizedStrings.LocalizedStrings.ContentTitlesMessageHeader);
		sPHtmlEmailWriter.WriteEOL();
		if ((contentOptions & GirContentOptions.Workload) != 0)
		{
			sPHtmlEmailWriter.WriteEOL().Write(SPLocalizedStrings.LocalizedStrings.ContentTitlesWorkload).Write(context.SourceItem.WorkloadIdentifier)
				.WriteEOL();
		}
		SPListItemComplianceItem sPListItemComplianceItem = SPComplianceUtility.GetSPListItemComplianceItem(context);
		if ((contentOptions & GirContentOptions.MatchedItem) != 0)
		{
			string itemUrl = GetItemUrl(sPListItemComplianceItem.ListItem, sPListItemComplianceItem.ListItem.Web);
			sPHtmlEmailWriter.Write(SPLocalizedStrings.LocalizedStrings.ContentTitlesMatchedItem).WriteLink(itemUrl, itemUrl).WriteEOL();
		}
		if ((contentOptions & GirContentOptions.Title) != 0)
		{
			string value = (string.IsNullOrWhiteSpace(sPListItemComplianceItem.ListItem.Title) ? sPListItemComplianceItem.ListItem.Name : sPListItemComplianceItem.ListItem.Title);
			sPHtmlEmailWriter.Write(SPLocalizedStrings.LocalizedStrings.ContentTitlesTitle).Write(value).WriteEOL();
		}
		if ((contentOptions & GirContentOptions.DocumentAuthor) != 0)
		{
			sPHtmlEmailWriter.Write(SPLocalizedStrings.LocalizedStrings.ContentTitlesDocumentAuthor).Write(sPListItemComplianceItem.Creator).WriteEOL();
		}
		if ((contentOptions & GirContentOptions.DocumentLastModifier) != 0)
		{
			sPHtmlEmailWriter.Write(SPLocalizedStrings.LocalizedStrings.ContentTitlesDocumentLastModifier).Write(sPListItemComplianceItem.LastModifier).WriteEOL();
		}
		if ((contentOptions & GirContentOptions.Severity) != 0)
		{
			sPHtmlEmailWriter.Write(SPLocalizedStrings.LocalizedStrings.ContentTitlesSeverity).Write(context.CurrentRule.ReportSeverityLevel.ToString()).WriteEOL();
		}
		List<string> list = PolicyUtils.GenerateMatchedLabels(context.SourceItem.Labels.ToList(), context.CurrentRule);
		if ((contentOptions & GirContentOptions.Label) != 0 && list != null && list.Count > 0)
		{
			sPHtmlEmailWriter.Write(SPLocalizedStrings.LocalizedStrings.ContentTitlesLabel);
			sPHtmlEmailWriter.Write(string.Join(",", list));
		}
		sPHtmlEmailWriter.WriteEOL();
		if ((contentOptions & GirContentOptions.Detections) != 0)
		{
			sPHtmlEmailWriter.Write(SPLocalizedStrings.LocalizedStrings.ContentTitlesMatchedCondition);
			IEnumerable<string> values = PolicyUtils.GetMatchingClassifications(context).Values;
			if (values.Any() || (list != null && list.Count > 0))
			{
				sPHtmlEmailWriter.Write(SPLocalizedStrings.LocalizedStrings.ContentTitlesSensitiveInformationCondition);
			}
			sPHtmlEmailWriter.WriteEOL(2);
		}
		if ((contentOptions & GirContentOptions.RulesMatched) != 0)
		{
			AddMatchedRulesAndContext(sPHtmlEmailWriter, context, contentOptions);
		}
		return sPHtmlEmailWriter.Body;
	}

	internal static string GenerateSubject(PolicyEvaluationContext context)
	{
		return SPLocalizedStrings.LocalizedStrings.ContentTitlesSubject + context.CurrentRule.Name;
	}

	internal static IEnumerable<string> GetSpecialRecipients(string recipient, SPWeb web, SPListItemComplianceItem spComplianceItem, ErrorTracerDelegate traceError)
	{
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Expected O, but got Unknown
		if ("LastModifier".Equals(recipient, StringComparison.OrdinalIgnoreCase))
		{
			SPUser editor = spComplianceItem.Editor;
			if (editor != null)
			{
				if (spComplianceItem.ListItem.DoesUserHavePermissions(editor, (SPBasePermissions)4))
				{
					List<string> list = new List<string>();
					list.Add(editor.Email);
					return list;
				}
				traceError("LastModifier doesn't have edit access");
			}
			else
			{
				traceError("LastModifier is not set");
			}
		}
		else if ("Owner".Equals(recipient, StringComparison.OrdinalIgnoreCase))
		{
			SPUser author = spComplianceItem.Author;
			if (author != null)
			{
				if (spComplianceItem.ListItem.DoesUserHavePermissions(author, (SPBasePermissions)4))
				{
					List<string> list2 = new List<string>();
					list2.Add(author.Email);
					return list2;
				}
				traceError("Owner doesn't have edit access");
			}
			else
			{
				traceError("Owner is not set");
			}
		}
		else
		{
			if (!"SiteAdmin".Equals(recipient, StringComparison.OrdinalIgnoreCase))
			{
				List<string> list3 = new List<string>();
				list3.Add(recipient);
				return list3;
			}
			if (web.SiteAdministrators != null && ((SPBaseCollection)web.SiteAdministrators).Count > 0)
			{
				List<string> list4 = new List<string>(((SPBaseCollection)web.SiteAdministrators).Count);
				{
					foreach (SPUser item in (SPBaseCollection)web.SiteAdministrators)
					{
						SPUser val = item;
						list4.Add(val.Email);
					}
					return list4;
				}
			}
		}
		return new List<string>();
	}

	internal static bool IsSpecialRecipient(string recipient)
	{
		return specialRecipients.Any((string specialRecipient) => string.Equals(recipient, specialRecipient, StringComparison.InvariantCultureIgnoreCase));
	}

	internal static string GetItemUrl(SPListItem spItem, SPWeb web)
	{
		return CommonUtilities.ConcatUrls(spItem.Web.Url, spItem.Url);
	}

	internal static string GetPolicyTipUrl(SPListItem spItem, SPWeb web)
	{
		if (spItem.File != null && spItem.File.ParentFolder != null)
		{
			return string.Format(CultureInfo.InvariantCulture, "{0}?policyTipForListItemId={1}&RootFolder={2}", new object[3]
			{
				SPHttpUtility.UrlPathEncode(SPUtility.GetFullUrl(spItem.ParentList.ParentWeb.Site, spItem.ParentList.DefaultViewUrl), false),
				((SPItem)spItem).ID,
				SPHttpUtility.UrlPathEncode(spItem.File.ParentFolder.ServerRelativePath.DecodedUrl, false, true)
			});
		}
		return string.Format(CultureInfo.InvariantCulture, "{0}?policyTipForListItemId={1}", new object[2]
		{
			SPHttpUtility.UrlPathEncode(SPUtility.GetFullUrl(spItem.ParentList.ParentWeb.Site, spItem.ParentList.DefaultViewUrl), false),
			((SPItem)spItem).ID
		});
	}

	internal static string GetItemName(SPListItem spItem, int maxLen = int.MaxValue)
	{
		if (spItem.Name.Length > maxLen)
		{
			return spItem.Name.Substring(0, maxLen);
		}
		return spItem.Name;
	}

	internal static IEnumerable<string> GetMatchedConditionsDescriptions(PolicyEvaluationContext context)
	{
		return GetMatchedConditionsDescriptions(context, CultureInfo.CurrentCulture);
	}

	internal static IEnumerable<string> GetMatchedConditionsDescriptions(PolicyEvaluationContext context, CultureInfo descriptionCulture)
	{
		List<string> list = new List<string>();
		if (!(context.CurrentRule.Condition is AndCondition andCondition))
		{
			throw new PolicyEvaluationTransientException("SPGenerateIncidentReportAction: unexpected rule condition");
		}
		foreach (Condition subCondition in andCondition.SubConditions)
		{
			if (subCondition.GetType() == typeof(ContentContainsSensitiveInformationPredicate))
			{
				string matchedClassifications = GetMatchedClassifications(context, descriptionCulture);
				if (!string.IsNullOrWhiteSpace(matchedClassifications))
				{
					list.Add(matchedClassifications);
				}
				if (context.SourceItem.Labels != null && context.SourceItem.Labels.Count > 0)
				{
					list.Add(GetMatchedLabels(context, descriptionCulture));
				}
			}
			else if (subCondition.GetType() == typeof(EqualPredicate))
			{
				list.Add(GetMatchedAccessScope((EqualPredicate)subCondition, context, descriptionCulture));
			}
			else if (subCondition.GetType() == typeof(ContentMetadataContainsPredicate))
			{
				list.Add(Utility.GetResxResourceString(SPLocalizedStrings.LocalizedStrings.ResxPredicateDetailsContentMetadataContains, descriptionCulture));
			}
			else if (subCondition.GetType() != typeof(TrueCondition))
			{
				context.TraceAndLogError(null, "SPGenerateIncidentReportAction: unknown condition type: '{0}. Rule Id'{1}'", subCondition.GetType(), context.CurrentRule.ImmutableId);
			}
		}
		return list;
	}

	internal static string GetMatchedConditions(PolicyEvaluationContext context)
	{
		StringBuilder stringBuilder = new StringBuilder(512);
		foreach (string matchedConditionsDescription in GetMatchedConditionsDescriptions(context))
		{
			stringBuilder.AppendLine($"<li>{SPHttpUtility.HtmlEncode(matchedConditionsDescription)}</li>");
		}
		return $"<ul>{stringBuilder.ToString()}</ul>";
	}

	internal static string GetMatchedLabels(PolicyEvaluationContext context, CultureInfo culture)
	{
		IEnumerable<string> values = PolicyUtils.GenerateMatchedLabels(context.SourceItem.Labels, context.CurrentRule);
		return Utility.GetResxResourceString(SPLocalizedStrings.LocalizedStrings.ResxPredicateDetailsContentContainsLabelInformation, culture) + string.Join(", ", values);
	}

	internal static string GetMatchedClassifications(PolicyEvaluationContext context, CultureInfo culture)
	{
		IEnumerable<string> enumerable = PolicyUtils.GetMatchingClassifications(context, culture).Values.Take(20);
		if (enumerable != null && enumerable.Any())
		{
			return Utility.GetResxResourceString(SPLocalizedStrings.LocalizedStrings.ResxPredicateDetailsContentContainsSensitiveInformation, culture) + string.Join(", ", enumerable);
		}
		return null;
	}

	internal static string GetMatchedAccessScope(PredicateCondition condition, PolicyEvaluationContext context, CultureInfo culture)
	{
		EqualPredicate equalPredicate = (EqualPredicate)condition;
		if (string.Equals(equalPredicate.Property.Name, "Item.AccessScope", StringComparison.InvariantCultureIgnoreCase))
		{
			if (AccessScope.IncludeExternalUsers == (AccessScope)equalPredicate.Value.ParsedValue)
			{
				return Utility.GetResxResourceString(SPLocalizedStrings.LocalizedStrings.ResxPredicateDetailsAccessScopeIncludeExternalUsers, culture);
			}
			return Utility.GetResxResourceString(SPLocalizedStrings.LocalizedStrings.ResxPredicateDetailsAccessScopeInternalUsersOnly, culture);
		}
		context.TraceAndLogError(null, "SPGenerateIncidentReportAction: unknown EqualPredicate property: '{0}. Rule Id'{1}'", equalPredicate.Property.Name, context.CurrentRule.ImmutableId);
		return string.Empty;
	}

	internal static void AddMatchedRulesAndContext(SPHtmlEmailWriter writer, PolicyEvaluationContext context, GirContentOptions contentOptions)
	{
		if (writer == null)
		{
			throw new ArgumentNullException("writer");
		}
		if (context.SourceItem.ComplianceItemProperties == null)
		{
			throw new ArgumentNullException("context.SourceItem.ComplianceItemProperties");
		}
		Dictionary<Guid, string> matchingClassifications = PolicyUtils.GetMatchingClassifications(context);
		SPListItemComplianceItem sPListItemComplianceItem = SPComplianceUtility.GetSPListItemComplianceItem(context);
		ILookup<Guid, ClientClassificationContext> lookup = EmptyClassificationContextLookup;
		if ((contentOptions & GirContentOptions.DetectionContext) == GirContentOptions.DetectionContext && SPComplianceUtility.ShouldGIREmailIncludeContexts())
		{
			lookup = sPListItemComplianceItem.ClassificationContexts.ToLookup((ClientClassificationContext c) => Guid.Parse(c.SensitiveType));
		}
		else
		{
			ULS.SendTraceTag(19792283u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.High, "Classification contexts are not included in the GIR email.");
		}
		foreach (Guid ruleId in context.SourceItem.ComplianceItemProperties.Rules.Keys)
		{
			ICollection<PolicyRule> rules = context.Rules;
			Func<PolicyRule, bool> predicate = (PolicyRule r) => r.ImmutableId == ruleId;
			PolicyRule policyRule = rules.FirstOrDefault(predicate);
			if (policyRule == null)
			{
				context.TraceAndLogInformation("Rule '{0}' not found in current rule set. Skipping for Incident Report Generation", ruleId);
				continue;
			}
			writer.Write(SPLocalizedStrings.LocalizedStrings.ContentTitlesRuleMatched).Write(policyRule.Name).WriteEOL()
				.Write(SPLocalizedStrings.LocalizedStrings.ContentTitlesRuleActions)
				.Write(GetActionsFromRule(policyRule))
				.WriteEOL()
				.Write(SPLocalizedStrings.LocalizedStrings.ContentTitlesPolicyName)
				.Write(PolicyUtils.GetSingleValueRuleTagValue(policyRule, "policyName"))
				.WriteEOL()
				.Write(SPLocalizedStrings.LocalizedStrings.ContentTitlesPolicyId)
				.Write(PolicyUtils.GetSingleValueRuleTagValue(policyRule, "policyId"))
				.WriteEOL();
			foreach (Guid key in matchingClassifications.Keys)
			{
				string text = matchingClassifications[key];
				RuleDefinitionDetails ruleDetails = context.ClassificationStore.GetRuleDetails(text, null);
				ClassificationResult classificationResult = context.SourceItem.ClassificationDiscovered[ruleDetails.RuleId];
				writer.Write(string.Format(CultureInfo.CurrentCulture, SPLocalizedStrings.LocalizedStrings.ContentTitlesDetection, new object[3] { text, classificationResult.Count, classificationResult.Confidence }));
				writer.WriteEOL();
				if (!lookup.Contains(key))
				{
					continue;
				}
				ClientClassificationContext clientClassificationContext = lookup[key].FirstOrDefault();
				if (clientClassificationContext == null)
				{
					continue;
				}
				writer.Write("<ol>", encode: false);
				foreach (MatchEntry match in clientClassificationContext.Matches)
				{
					if (match != null && !string.IsNullOrEmpty(match.Context) && match.MatchRange != null && match.MatchRange.Start + match.MatchRange.Length <= match.Context.Length)
					{
						string context2 = match.Context;
						string value = context2.Substring(0, (int)match.MatchRange.Start);
						string text2 = context2.Substring((int)match.MatchRange.Start, (int)match.MatchRange.Length);
						string value2 = (((int)match.MatchRange.Start + text2.Length < context2.Length - 1) ? context2.Substring((int)match.MatchRange.Start + text2.Length) : string.Empty);
						writer.Write("<li>", encode: false).Write(value).WriteMarkerText(text2)
							.Write(value2)
							.Write("</li>", encode: false);
					}
				}
				writer.Write("</ol>", encode: false);
			}
			writer.WriteEOL();
		}
	}

	internal static string GetActionsFromRule(PolicyRule rule)
	{
		return string.Join(", ", rule.Actions.Select((Microsoft.Office.CompliancePolicy.PolicyEvaluation.Action a) => a.Name));
	}

	internal static string GetAppliedActions(PolicyEvaluationContext context)
	{
		IList<Microsoft.Office.CompliancePolicy.PolicyEvaluation.Action> appliedRestrictiveActions = GetAppliedRestrictiveActions(context);
		if (!appliedRestrictiveActions.Any())
		{
			return string.Empty;
		}
		return ContentTitlesAppliedActionsTitle + string.Join("<br />\r\n", appliedRestrictiveActions.Select((Microsoft.Office.CompliancePolicy.PolicyEvaluation.Action a) => (!ActionDescriptionResources.ContainsKey(a.GetType())) ? a.ExternalName : Utility.GetResxResourceString(ActionDescriptionResources[a.GetType()], CultureInfo.CurrentCulture)));
	}

	internal static IList<Microsoft.Office.CompliancePolicy.PolicyEvaluation.Action> GetAppliedRestrictiveActions(PolicyEvaluationContext context)
	{
		List<Microsoft.Office.CompliancePolicy.PolicyEvaluation.Action> list = new List<Microsoft.Office.CompliancePolicy.PolicyEvaluation.Action>();
		if (context.SourceItem.ComplianceItemProperties == null || context.SourceItem.ComplianceItemProperties.Rules == null)
		{
			context.TraceAndLogVerbose("SPGenerateInidentReportAction: no rule data is available for the item");
			return list;
		}
		foreach (KeyValuePair<Guid, ComplianceItemRuleInfo> ruleInfo in context.SourceItem.ComplianceItemProperties.Rules)
		{
			KeyValuePair<Guid, ComplianceItemRuleInfo> keyValuePair = ruleInfo;
			if (keyValuePair.Value.Actions == null)
			{
				continue;
			}
			KeyValuePair<Guid, ComplianceItemRuleInfo> keyValuePair2 = ruleInfo;
			foreach (string appliedActionName in keyValuePair2.Value.Actions.Select((KeyValuePair<string, ComplianceItemActionInfo> keyValuePair5) => keyValuePair5.Value.ActionName))
			{
				if (string.Equals("TagReporting", appliedActionName, StringComparison.OrdinalIgnoreCase) || string.Equals("TagShowPolicyTip", appliedActionName, StringComparison.OrdinalIgnoreCase))
				{
					continue;
				}
				PolicyRule policyRule = context.Rules.FirstOrDefault(delegate(PolicyRule r)
				{
					Guid immutableId = r.ImmutableId;
					KeyValuePair<Guid, ComplianceItemRuleInfo> keyValuePair5 = ruleInfo;
					return immutableId == keyValuePair5.Key;
				});
				if (policyRule != null)
				{
					Microsoft.Office.CompliancePolicy.PolicyEvaluation.Action action = policyRule.Actions.FirstOrDefault((Microsoft.Office.CompliancePolicy.PolicyEvaluation.Action a) => string.Equals(a.Name, appliedActionName, StringComparison.InvariantCultureIgnoreCase));
					if (action != null)
					{
						if (PolicyUtils.IsRestrictiveAction(action))
						{
							list.Add(action);
						}
						continue;
					}
					object[] array = new object[2] { appliedActionName, null };
					KeyValuePair<Guid, ComplianceItemRuleInfo> keyValuePair3 = ruleInfo;
					array[1] = keyValuePair3.Key;
					context.TraceAndLogError(null, "SPGenerateIncidentReportAction: no matching acion '{0}' found for rule '{1}'", array);
				}
				else
				{
					object[] array2 = new object[1];
					KeyValuePair<Guid, ComplianceItemRuleInfo> keyValuePair4 = ruleInfo;
					array2[0] = keyValuePair4.Key;
					context.TraceAndLogError(null, "SPGenerateIncidentReportAction: no matching rule fount in context. Rule Id'{0}'", array2);
				}
			}
		}
		return list;
	}
}
