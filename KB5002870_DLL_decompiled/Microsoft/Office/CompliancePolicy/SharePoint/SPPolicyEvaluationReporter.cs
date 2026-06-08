using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using Microsoft.Office.Audit.Schema;
using Microsoft.Office.Audit.Schema.SLAPI;
using Microsoft.Office.Audit.Schema.SLAPI.Compliance.DLP;
using Microsoft.Office.Audit.Schema.SLAPI.SharePoint;
using Microsoft.Office.CompliancePolicy.Classification;
using Microsoft.Office.CompliancePolicy.ComplianceData;
using Microsoft.Office.CompliancePolicy.PolicyEvaluation;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.JsonUtilities;

namespace Microsoft.Office.CompliancePolicy.SharePoint;

public class SPPolicyEvaluationReporter : IPolicyEvaluationReporter, IAuditor
{
	private const string TimeFormat = "yyyy-MM-ddTHH:mm:ss.fffZ";

	private const string AccessScopeName = "AccessScope";

	private const int DIDlpDAlertWindowMinutes = 20;

	private const int MaxSensitiveInfoDetectionsCount = 100;

	private PolicyEvaluationContext evaluationContext;

	private string lastSeenTenantId;

	private string msoTenantId;

	public PolicyEvaluationContext EvaluationContext
	{
		get
		{
			return evaluationContext;
		}
		set
		{
			if (value == null)
			{
				throw new ArgumentNullException("EvaluationContext");
			}
			evaluationContext = value;
		}
	}

	public bool LogOneEntry()
	{
		if (EvaluationContext == null)
		{
			SPExecutionLog sPExecutionLog = new SPExecutionLog();
			sPExecutionLog.LogOneEntry(TaggingUtilities.ReserveTag(9185419u), "UPE", Guid.Empty.ToString(), string.Empty, ExecutionLog.EventType.Error, string.Empty, "The EvaluationContext is not set.  This is an error because the EvaluationContext contains the information necessary to write a reporting entry.", null);
			return false;
		}
		try
		{
			PolicyRule currentRule = EvaluationContext.CurrentRule;
			if (currentRule == null)
			{
				throw new InvalidOperationException("this.EvaluationContext did not have a CurrentRule.");
			}
			string text = PolicyUtils.GetSingleValueRuleTagValue(currentRule, "policyId");
			if (text == null)
			{
				EvaluationContext.TraceAndLogError(null, "No policyId associated with the current rule in the evaluation context.  Using the empty string for the policy ID for the purposes of reporting.  Current rule ID: {0}", currentRule.ImmutableId);
				text = string.Empty;
			}
			string text2 = PolicyUtils.GetSingleValueRuleTagValue(currentRule, "policyName");
			if (text2 == null)
			{
				EvaluationContext.TraceAndLogError(null, "No policyName associated with the current rule in the evaluation context.  Using the empty string for the policy Name for the purposes of reporting.  Current rule ID: {0}", currentRule.ImmutableId);
				text2 = string.Empty;
			}
			if (!(EvaluationContext.SourceItem is SPListItemComplianceItem { ListItem: var listItem } sPListItemComplianceItem))
			{
				throw new InvalidOperationException("this.EvaluationContext.SourceItem was not set or was not an SPListItemComplianceItem.");
			}
			if (listItem == null)
			{
				throw new InvalidOperationException("this.EvaluationContext.SourceItem.listItem was not set.");
			}
			SPWeb web = listItem.Web;
			if (web == null)
			{
				throw new InvalidOperationException("this.EvaluationContext.SourceItem.listItem.Web was not set.");
			}
			SPSite site = web.Site;
			if (site == null)
			{
				throw new InvalidOperationException("this.EvaluationContext.SourceItem.listItem.Web.Site was not set.");
			}
			long fileSize = 0L;
			if (listItem.File == null)
			{
				EvaluationContext.TraceAndLogVerbose("this.EvaluationContext.SourceItem.listItem.File was not set.  This is expected in cases where the item is not a file (such as a blog entry).  We will assume the size is zero.");
			}
			else
			{
				fileSize = listItem.File.Length;
			}
			if (lastSeenTenantId != EvaluationContext.TenantId)
			{
				lastSeenTenantId = EvaluationContext.TenantId;
				msoTenantId = SPComplianceUtility.GetMsoTenantId(site, throwForInvalidId: true).GetValueOrDefault().ToString("D");
			}
			string workload = (string.Equals(EvaluationContext.SourceItem.WorkloadIdentifier, "SharePoint") ? "SPO" : "ODB");
			string[] array = null;
			string[] array2 = null;
			if (!EvaluationContext.RulesEvaluationHistory.History.Any())
			{
				EvaluationContext.TraceAndLogInformation("There were no action results.  This situation might occur when we are either retrying actions or retrying reporting.  We will report all actions for the rule, but this may result in double-reporting.");
				array = ActionsToActionNames(currentRule.Actions);
			}
			else
			{
				IList<ActionExecutionResult> actions = EvaluationContext.RulesEvaluationHistory.History.First((RuleEvaluationResult p) => p.RuleId == currentRule.ImmutableId).Actions;
				IList<ActionExecutionResult> list = new List<ActionExecutionResult>();
				IList<ActionExecutionResult> list2 = new List<ActionExecutionResult>();
				foreach (ActionExecutionResult item in actions)
				{
					if (item.IsExecute)
					{
						list.Add(item);
					}
					else
					{
						list2.Add(item);
					}
				}
				if (list.Count > 0)
				{
					array = ActionsToActionNames(list);
				}
				if (list2.Count > 0)
				{
					array2 = ActionsToActionNames(list2);
				}
			}
			string internalDataString = CreateInternalDataString();
			if (array != null)
			{
				DlpOperation dlpOperation = DlpOperation.DLPRuleMatch;
				string categoryIdentifiersString = CreateCategoryIdentifiersString(msoTenantId, workload, web.Site.SiteId, listItem.UniqueId, dlpOperation.ToString());
				string customDataString = CreateCustomDataString(text, currentRule, array, fileSize, sPListItemComplianceItem, listItem, web);
				Guid incidentId = GenerateIncidentId(web.Site.SiteId, listItem.UniqueId, DateTime.UtcNow);
				WriteSlapiLog(incidentId, categoryIdentifiersString, customDataString, internalDataString, dlpOperation);
				ComplianceDLPSharePointAuditRecord auditRecord = CreateComplianceDLPSharePointAuditRecord(msoTenantId, listItem, sPListItemComplianceItem, web, workload);
				ConstructAuditRecordWithPerformedActions(sPListItemComplianceItem, array, text, text2, currentRule, auditRecord, sensitiveInfoDetectionIsIncluded: false);
				WriteUnifiedAuditRecord(auditRecord);
				EvaluationContext.TraceAndLogInformation("SPPolicyEvaluationReporter::LogOneEntry: Performed-action reporting entry written.");
				if (SPComplianceUtility.ShouldAuditRecordIncludeContexts())
				{
					ComplianceDLPSharePointAuditRecord auditRecord2 = CreateComplianceDLPSharePointAuditRecord(msoTenantId, listItem, sPListItemComplianceItem, web, workload);
					ConstructAuditRecordWithPerformedActions(sPListItemComplianceItem, array, text, text2, currentRule, auditRecord2, sensitiveInfoDetectionIsIncluded: true);
					WriteUnifiedAuditRecord(auditRecord2);
					EvaluationContext.TraceAndLogInformation("SPPolicyEvaluationReporter::LogOneEntry: Performed-action reporting entry with sensitive information detections written.");
				}
				else
				{
					ULS.SendTraceTag(19978389u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.High, "Classification contexts should not be included in the audit record.");
				}
			}
			if (array2 != null)
			{
				DlpOperation dlpOperation2 = DlpOperation.DLPRuleUndo;
				string categoryIdentifiersString2 = CreateCategoryIdentifiersString(msoTenantId, workload, web.Site.SiteId, listItem.UniqueId, dlpOperation2.ToString());
				string customDataString2 = CreateCustomDataString(text, currentRule, array2, fileSize, sPListItemComplianceItem, listItem, web);
				Guid incidentId2 = GenerateIncidentId(web.Site.SiteId, listItem.UniqueId, DateTime.UtcNow);
				WriteSlapiLog(incidentId2, categoryIdentifiersString2, customDataString2, internalDataString, dlpOperation2);
				ComplianceDLPSharePointAuditRecord auditRecord3 = CreateComplianceDLPSharePointAuditRecord(msoTenantId, listItem, sPListItemComplianceItem, web, workload);
				ConstructAuditRecordWithUndoneActions(sPListItemComplianceItem, array2, text, text2, currentRule, auditRecord3, sensitiveInfoDetectionIsIncluded: false);
				WriteUnifiedAuditRecord(auditRecord3);
				EvaluationContext.TraceAndLogInformation("SPPolicyEvaluationReporter::LogOneEntry: Undone-action reporting entry written.");
				if (SPComplianceUtility.ShouldAuditRecordIncludeContexts())
				{
					ComplianceDLPSharePointAuditRecord auditRecord4 = CreateComplianceDLPSharePointAuditRecord(msoTenantId, listItem, sPListItemComplianceItem, web, workload);
					ConstructAuditRecordWithUndoneActions(sPListItemComplianceItem, array2, text, text2, currentRule, auditRecord4, sensitiveInfoDetectionIsIncluded: true);
					WriteUnifiedAuditRecord(auditRecord4);
					EvaluationContext.TraceAndLogInformation("SPPolicyEvaluationReporter::LogOneEntry: Undone-action reporting entry with sensitive information detections written.");
				}
				else
				{
					ULS.SendTraceTag(19978390u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.High, "Classification contexts should not be included in the audit record.");
				}
			}
			return true;
		}
		catch (ThreadAbortException)
		{
			return false;
		}
		catch (OutOfMemoryException)
		{
			throw;
		}
		catch (Exception ex3)
		{
			EvaluationContext.TraceAndLogError(ex3, string.Empty);
			return false;
		}
	}

	private static void WriteSlapiLog(Guid incidentId, string categoryIdentifiersString, string customDataString, string internalDataString, DlpOperation dlpOperation)
	{
		if (SPGlobal.IsSPO)
		{
			DLPPolicyLog val = CreateLogEntry(incidentId, categoryIdentifiersString, customDataString, internalDataString, dlpOperation);
			SPSimpleUsageEventLog.WriteLog((SPSimpleUsageEvent)(object)val);
		}
	}

	private static void WriteUnifiedAuditRecord(ComplianceDLPSharePointAuditRecord auditRecord)
	{
		if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.IPDlpUnifiedAudit))
		{
			auditRecord.UpdateProperties();
			SPAuditLog.WriteBaseAuditRecord((AuditRecord)(object)auditRecord);
		}
	}

	private void ConstructAuditRecordWithUndoneActions(SPListItemComplianceItem policyItem, string[] undoneActionNames, string policyId, string policyName, PolicyRule currentRule, ComplianceDLPSharePointAuditRecord auditRecord, bool sensitiveInfoDetectionIsIncluded)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Expected O, but got Unknown
		//IL_019b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a1: Expected O, but got Unknown
		((BaseAuditRecord)auditRecord).Operation = DlpOperation.DLPRuleUndo.ToString();
		((ComplianceDLPBaseAuditRecord)auditRecord).ExceptionInfo = new ExceptionInfo();
		if (currentRule.IsOverridable)
		{
			ComplianceItemUserAction? ruleOverrideAction = policyItem.RuleOverrideAction;
			if ((ruleOverrideAction.GetValueOrDefault() == ComplianceItemUserAction.Override && ruleOverrideAction.HasValue) || policyItem.RuleOverrideAction == ComplianceItemUserAction.ReportFalsePositiveAndOverride)
			{
				((ComplianceDLPBaseAuditRecord)auditRecord).ExceptionInfo.Reason = DlpRuleUndoReason.Override.ToString();
				((ComplianceDLPBaseAuditRecord)auditRecord).ExceptionInfo.Justification = policyItem.RuleOverrideJustificationText;
				((ComplianceDLPBaseAuditRecord)auditRecord).ExceptionInfo.Rules = new List<Guid?> { currentRule.ImmutableId };
				goto IL_013f;
			}
		}
		DateTime dateTime = (policyItem.LastModifiedUtcWhenClassificationLastScanned.Equals(DateTime.MinValue) ? policyItem.WhenLastModifiedUtc : policyItem.LastModifiedUtcWhenClassificationLastScanned);
		if (EvaluationContext.PolicyLastModifiedUtc.HasValue && EvaluationContext.PolicyLastModifiedUtc.Value > dateTime)
		{
			((ComplianceDLPBaseAuditRecord)auditRecord).ExceptionInfo.Reason = DlpRuleUndoReason.PolicyModified.ToString();
		}
		else
		{
			((ComplianceDLPBaseAuditRecord)auditRecord).ExceptionInfo.Reason = DlpRuleUndoReason.DocumentModified.ToString();
		}
		goto IL_013f;
		IL_013f:
		if (policyItem.RuleOverrideAction == ComplianceItemUserAction.ReportFalsePositive || policyItem.RuleOverrideAction == ComplianceItemUserAction.ReportFalsePositiveAndOverride)
		{
			((ComplianceDLPBaseAuditRecord)auditRecord).ExceptionInfo.FalsePositive = true;
		}
		((ComplianceDLPBaseAuditRecord)auditRecord).SensitiveInfoDetectionIsIncluded = sensitiveInfoDetectionIsIncluded;
		PolicyMatchInfo val = new PolicyMatchInfo();
		val.PolicyName = policyName;
		if (Guid.TryParse(policyId, out var result))
		{
			val.PolicyId = result;
		}
		else
		{
			ULS.SendTraceTag(8704086u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.High, "Malformed PolicyId: {0}", policyId);
		}
		RuleMatchInfo item = ConstructRuleMatchInfo(EvaluationContext, DlpOperation.DLPRuleUndo, undoneActionNames.ToList(), sensitiveInfoDetectionIsIncluded);
		val.Rules = new List<RuleMatchInfo> { item };
		((ComplianceDLPBaseAuditRecord)auditRecord).PolicyDetails = new List<PolicyMatchInfo> { val };
	}

	private void ConstructAuditRecordWithPerformedActions(SPListItemComplianceItem policyItem, string[] performedActionNames, string policyId, string policyName, PolicyRule currentRule, ComplianceDLPSharePointAuditRecord auditRecord, bool sensitiveInfoDetectionIsIncluded)
	{
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Expected O, but got Unknown
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Expected O, but got Unknown
		if (!policyItem.RuleOverrideAction.HasValue)
		{
			((BaseAuditRecord)auditRecord).Operation = DlpOperation.DLPRuleMatch.ToString();
		}
		else if (policyItem.RuleOverrideAction == ComplianceItemUserAction.ReportFalsePositive)
		{
			((BaseAuditRecord)auditRecord).Operation = DlpOperation.DLPInfo.ToString();
			((ComplianceDLPBaseAuditRecord)auditRecord).ExceptionInfo = new ExceptionInfo();
			((ComplianceDLPBaseAuditRecord)auditRecord).ExceptionInfo.FalsePositive = true;
		}
		((ComplianceDLPBaseAuditRecord)auditRecord).SensitiveInfoDetectionIsIncluded = sensitiveInfoDetectionIsIncluded;
		PolicyMatchInfo val = new PolicyMatchInfo();
		val.PolicyName = policyName;
		if (Guid.TryParse(policyId, out var result))
		{
			val.PolicyId = result;
		}
		else
		{
			ULS.SendTraceTag(18718751u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.High, "Malformed PolicyId: {0}", policyId);
		}
		RuleMatchInfo item = ConstructRuleMatchInfo(EvaluationContext, (((ComplianceDLPBaseAuditRecord)auditRecord).ExceptionInfo != null) ? DlpOperation.DLPInfo : DlpOperation.DLPRuleMatch, performedActionNames.ToList(), sensitiveInfoDetectionIsIncluded);
		val.Rules = new List<RuleMatchInfo> { item };
		((ComplianceDLPBaseAuditRecord)auditRecord).PolicyDetails = new List<PolicyMatchInfo> { val };
	}

	internal string[] ActionsToActionNames(IList<ActionExecutionResult> actions)
	{
		string[] array = new string[actions.Count];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = actions[i].Name;
		}
		return array;
	}

	internal string[] ActionsToActionNames(IList<Microsoft.Office.CompliancePolicy.PolicyEvaluation.Action> actions)
	{
		string[] array = new string[actions.Count];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = actions[i].Name;
		}
		return array;
	}

	internal string CreateCustomDataString(string policyId, PolicyRule rule, string[] actions, long fileSize, SPListItemComplianceItem policyItem, SPListItem listItem, SPWeb web)
	{
		//IL_0292: Unknown result type (might be due to invalid IL or missing references)
		IList<ClassificationResult> matchedClassifications = GenerateClassificationArray(EvaluationContext.SourceItem.ClassificationDiscovered, rule);
		List<string> list = PolicyUtils.GenerateMatchedLabels(evaluationContext.SourceItem.Labels, rule);
		string value = string.Empty;
		if (list != null && list.Count > 0)
		{
			value = string.Join(",", list);
		}
		string[] value2 = FormatClassificationArray(matchedClassifications);
		bool flag = policyItem.AccessScope.HasFlag(AccessScope.IncludeExternalUsers);
		Guid guid = rule.ManagementRuleId ?? rule.ImmutableId;
		string value3 = rule.ReportSeverityLevel.ToString();
		string value4 = TranslateRuleMode(rule.Mode);
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add("DlpId", policyId);
		dictionary.Add("RuleId", guid.ToString());
		dictionary.Add("SensitiveType", value2);
		dictionary.Add("Label", value);
		dictionary.Add("Action", actions);
		dictionary.Add("Sev", value3);
		dictionary.Add("IsViewableByExternalUsers", flag.ToString(CultureInfo.InvariantCulture).ToLowerInvariant());
		dictionary.Add("Mode", value4);
		Dictionary<string, object> dictionary2 = dictionary;
		if (rule.ManagementRuleId.HasValue)
		{
			dictionary2["RuntimeRuleId"] = rule.ImmutableId.ToString();
		}
		PopulateOverrideAction(dictionary2, policyItem.RuleOverrideAction, EvaluationContext);
		dictionary2.Add("CreateTime", EvaluationContext.SourceItem.WhenCreatedUtc.ToString("yyyy-MM-ddTHH:mm:ss.fffZ", CultureInfo.InvariantCulture));
		dictionary2.Add("LastModifiedTime", EvaluationContext.SourceItem.WhenLastModifiedUtc.ToString("yyyy-MM-ddTHH:mm:ss.fffZ", CultureInfo.InvariantCulture));
		dictionary2.Add("FileSize", fileSize);
		dictionary2.Add("<FileName>", listItem.Name);
		string absoluteUri = web.GetFullUrlFromUrl(listItem.Url).AbsoluteUri;
		dictionary2.Add("<FilePathUrl>", absoluteUri);
		dictionary2.Add("<LastModifiedBy>", policyItem.LastModifier);
		if (policyItem.RuleOverrideJustificationText != null)
		{
			dictionary2.Add("<OverrideReason>", policyItem.RuleOverrideJustificationText);
		}
		if (policyItem.RuleOverrideActionUser != null)
		{
			dictionary2.Add("<From>", policyItem.RuleOverrideActionUser);
		}
		dictionary2.Add("<Owner>", EvaluationContext.SourceItem.Creator);
		return new Serializer().SerializeToJson((object)dictionary2);
	}

	internal static ConditionMatchInfo ConstructConditionMatchedInfo(PolicyEvaluationContext context, PolicyRule rule, bool sensitiveInfoDetectionIsIncluded)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Expected O, but got Unknown
		//IL_015a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0164: Expected O, but got Unknown
		//IL_0212: Unknown result type (might be due to invalid IL or missing references)
		//IL_0219: Expected O, but got Unknown
		ConditionMatchInfo val = new ConditionMatchInfo();
		IList<ClassificationResult> list = GenerateClassificationArray(context.SourceItem.ClassificationDiscovered, rule);
		List<string> list2 = PolicyUtils.GenerateMatchedLabels(context.SourceItem.Labels, rule);
		if (list != null && list.Count() > 0)
		{
			val.SensitiveInformation = new List<SensitiveInformationInfo>();
			foreach (ClassificationResult item2 in list)
			{
				SensitiveInformationInfo val2 = new SensitiveInformationInfo();
				val2.SensitiveType = item2.ClassificationId;
				val2.Count = item2.Count;
				val2.Confidence = item2.Confidence;
				SensitiveInformationInfo item = val2;
				val.SensitiveInformation.Add(item);
			}
			if (sensitiveInfoDetectionIsIncluded)
			{
				SPListItemComplianceItem sPListItemComplianceItem = context.SourceItem as SPListItemComplianceItem;
				ILookup<Guid, ClientClassificationContext> lookup = sPListItemComplianceItem.ClassificationContexts.ToLookup((ClientClassificationContext c) => Guid.Parse(c.SensitiveType));
				foreach (SensitiveInformationInfo item3 in val.SensitiveInformation)
				{
					if (!lookup.Contains(item3.SensitiveType.Value))
					{
						continue;
					}
					ClientClassificationContext clientClassificationContext = lookup[item3.SensitiveType.Value].FirstOrDefault();
					if (clientClassificationContext == null)
					{
						continue;
					}
					item3.SensitiveInformationDetections = new SensitiveInformationDetectionsInfo();
					item3.SensitiveInformationDetections.DetectedValues = new List<NameValuePair>();
					item3.SensitiveInformationDetections.ResultsTruncated = false;
					int num = 0;
					foreach (MatchEntry match in clientClassificationContext.Matches)
					{
						if (++num > 100)
						{
							item3.SensitiveInformationDetections.ResultsTruncated = true;
							break;
						}
						if (match != null && !string.IsNullOrEmpty(match.Context) && match.MatchRange != null && match.MatchRange.Start + match.MatchRange.Length <= match.Context.Length)
						{
							NameValuePair val3 = new NameValuePair();
							val3.Name = match.Context.Substring((int)match.MatchRange.Start, (int)match.MatchRange.Length);
							val3.Value = match.Context;
							item3.SensitiveInformationDetections.DetectedValues.Add(val3);
						}
					}
				}
			}
		}
		if (context.RulesEvaluationHistory == null)
		{
			ULS.SendTraceTag(18978507u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.High, "No History is in the context.");
			return val;
		}
		RuleEvaluationResult currentRuleResult = context.RulesEvaluationHistory.GetCurrentRuleResult(context);
		if (currentRuleResult == null)
		{
			ULS.SendTraceTag(18978508u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.High, "No current history is in the context.");
			return val;
		}
		IEnumerable<PredicateEvaluationResult> enumerable = currentRuleResult.Predicates.Where((PredicateEvaluationResult p) => p.IsMatch);
		foreach (PredicateEvaluationResult item4 in enumerable)
		{
			if (typeof(ContentContainsSensitiveInformationPredicate).IsAssignableFrom(item4.Type))
			{
				if (list2 != null && list2.Count > 0)
				{
					ConstructLabels(val, "Labels", list2);
				}
			}
			else if (typeof(EqualPredicate).IsAssignableFrom(item4.Type) && item4.PropertyName == "Item.AccessScope")
			{
				if (item4.Results.Count != 0 && Enum.TryParse<AccessScope>(item4.Results[0], out var _))
				{
					ConstructOtherConditions(val, "AccessScope", item4.Results[0]);
				}
			}
			else if (typeof(ContentMetadataContainsPredicate).IsAssignableFrom(item4.Type) && item4.Results.Count != 0)
			{
				foreach (string result2 in item4.Results)
				{
					string[] array = result2.Split(ContentMetadataContainsPredicate.PropertyAndValueDelimiter[0]);
					if (array.Length >= 2)
					{
						if (val.DocumentProperties == null)
						{
							val.DocumentProperties = new List<NameValuePair>();
						}
						AddNameValuePair(val.DocumentProperties, array[0], result2.Substring(array[0].Length + 1, result2.Length - array[0].Length - 1));
					}
				}
			}
			else if (typeof(IsPredicate).IsAssignableFrom(item4.Type) && item4.PropertyName == "Item.SharedBy")
			{
				if (item4.Results != null)
				{
					ConstructOtherConditions(val, "From", string.Join(";", item4.Results));
				}
			}
			else if (typeof(IsMemberOfPredicate).IsAssignableFrom(item4.Type) && item4.PropertyName == "Item.SharedBy" && item4.Results != null)
			{
				ConstructOtherConditions(val, "FromMemberOf", string.Join(";", item4.Results));
			}
		}
		return val;
	}

	internal static void AddNameValuePair(List<NameValuePair> list, string name, string value)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Expected O, but got Unknown
		if (list != null)
		{
			NameValuePair val = new NameValuePair();
			val.Name = name;
			val.Value = value;
			list.Add(val);
		}
	}

	internal static void ConstructOtherConditions(ConditionMatchInfo cmi, string conditionName, string matchedValue)
	{
		if (cmi.OtherConditions == null)
		{
			cmi.OtherConditions = new List<NameValuePair>();
		}
		AddNameValuePair(cmi.OtherConditions, conditionName, matchedValue);
	}

	internal static void ConstructLabels(ConditionMatchInfo cmi, string conditionName, IEnumerable<string> matchedValue)
	{
		if (cmi.OtherConditions == null)
		{
			cmi.OtherConditions = new List<NameValuePair>();
		}
		string empty = string.Empty;
		empty = string.Join(",", matchedValue.ToArray());
		AddNameValuePair(cmi.OtherConditions, conditionName, empty);
	}

	internal static RuleMatchInfo ConstructRuleMatchInfo(PolicyEvaluationContext context, DlpOperation dlpOperation, List<string> actions, bool sensitiveInfoDetectionIsIncluded)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		RuleMatchInfo val = new RuleMatchInfo();
		PolicyRule currentRule = context.CurrentRule;
		val.RuleId = currentRule.ImmutableId;
		val.RuleName = currentRule.Name;
		val.RuleMode = TranslateRuleMode(currentRule.Mode);
		switch (dlpOperation)
		{
		case DlpOperation.DLPRuleMatch:
			val.Actions = actions;
			val.ActionParameters = GenerateActionParameters(currentRule);
			break;
		case DlpOperation.DLPRuleUndo:
			val.OverriddenActions = actions;
			break;
		}
		val.Severity = currentRule.ReportSeverityLevel.ToString();
		val.ConditionsMatched = ConstructConditionMatchedInfo(context, currentRule, sensitiveInfoDetectionIsIncluded);
		return val;
	}

	internal static List<string> GenerateActionParameters(PolicyRule rule)
	{
		List<string> list = null;
		IEnumerable<Microsoft.Office.CompliancePolicy.PolicyEvaluation.Action> enumerable = rule.Actions.Where((Microsoft.Office.CompliancePolicy.PolicyEvaluation.Action action) => action is GenerateIncidentReportAction || action is GenerateAlertAction);
		if (enumerable.Any())
		{
			list = new List<string>();
			foreach (Microsoft.Office.CompliancePolicy.PolicyEvaluation.Action item in enumerable)
			{
				if (item is GenerateIncidentReportAction)
				{
					list.Add("GenerateIncidentReport:" + string.Join(",", ((GenerateIncidentReportAction)item).RecipientList));
				}
				else if (item is GenerateAlertAction)
				{
					list.Add("GenerateAlert:" + string.Join(",", ((GenerateAlertAction)item).RecipientList));
				}
			}
		}
		return list;
	}

	private static Guid GetPredictableGuid(string input)
	{
		using MD5CryptoServiceProvider mD5CryptoServiceProvider = new MD5CryptoServiceProvider();
		byte[] bytes = Encoding.Default.GetBytes(input);
		byte[] b = mD5CryptoServiceProvider.ComputeHash(bytes);
		return new Guid(b);
	}

	internal static Guid GenerateIncidentId(Guid siteId, Guid uniqueId, DateTime creationTime)
	{
		string input = string.Format(CultureInfo.InvariantCulture, "{0}_{1}", new object[2]
		{
			siteId.ToString(),
			uniqueId.ToString()
		});
		Guid predictableGuid = GetPredictableGuid(input);
		DateTime dateTime = new DateTime(creationTime.Year, creationTime.Month, creationTime.Day, creationTime.Hour, 20 * (creationTime.Minute / 20), 0).AddMinutes(20.0);
		return CombGuidGenerator.NewGuid(predictableGuid, dateTime);
	}

	internal static ComplianceDLPSharePointAuditRecord CreateComplianceDLPSharePointAuditRecord(string tenantId, SPListItem listItem, SPListItemComplianceItem policyItem, SPWeb web, string workload)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Expected O, but got Unknown
		ComplianceDLPSharePointAuditRecord val = new ComplianceDLPSharePointAuditRecord();
		if (Guid.TryParse(tenantId, out var result))
		{
			((BaseAuditRecord)val).OrganizationId = result;
		}
		else
		{
			ULS.SendTraceTag(8704087u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.High, "Malformed TenantId: {0}", tenantId);
		}
		((BaseAuditRecord)val).Workload = ((workload == "SPO") ? ((object)(WorkloadType)0).ToString() : ((object)(WorkloadType)1).ToString());
		((ComplianceDLPBaseAuditRecord)val).IncidentId = GenerateIncidentId(web.Site.SiteId, listItem.UniqueId, DateTime.UtcNow);
		val.SharePointMetaData = new SharePointMetaDataInfo();
		val.SharePointMetaData.From = policyItem.LastModifier;
		val.SharePointMetaData.ItemCreationTime = policyItem.WhenCreatedUtc;
		val.SharePointMetaData.SiteCollectionGuid = web.Site.SiteId;
		val.SharePointMetaData.UniqueID = listItem.UniqueId;
		val.SharePointMetaData.SiteCollectionUrl = web.Url.ToString();
		val.SharePointMetaData.FileName = listItem.Name;
		val.SharePointMetaData.FileOwner = policyItem.Creator;
		string absoluteUri = web.GetFullUrlFromUrl(listItem.Url).AbsoluteUri;
		val.SharePointMetaData.FilePathUrl = absoluteUri;
		val.SharePointMetaData.ItemLastModifiedTime = policyItem.WhenLastModifiedUtc;
		return val;
	}

	internal static void PopulateOverrideAction(Dictionary<string, object> customData, ComplianceItemUserAction? ruleOverrideAction, PolicyEvaluationContext logHolder)
	{
		if (ruleOverrideAction.HasValue)
		{
			string value;
			switch (ruleOverrideAction)
			{
			case ComplianceItemUserAction.Override:
				value = "Overrides";
				break;
			case ComplianceItemUserAction.ReportFalsePositive:
			case ComplianceItemUserAction.ReportFalsePositiveAndOverride:
				value = "FalsePositives";
				break;
			default:
				value = string.Empty;
				break;
			}
			if (!string.IsNullOrEmpty(value))
			{
				customData.Add("OverrideType", value);
				return;
			}
			logHolder.TraceAndLogError(null, "Unknown value for RuleOverrideAction on the SPListItemComplianceItem object.  Maybe the enumeration was updated without updating this part of the code.  Value:{0}", ruleOverrideAction);
		}
	}

	internal static string CreateInternalDataString()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return new Serializer().SerializeToJson((object)new Dictionary<string, object>
		{
			{
				"MachineName",
				Environment.MachineName
			},
			{
				"LogTime",
				DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:ss.fffZ", CultureInfo.InvariantCulture)
			}
		});
	}

	internal static DLPPolicyLog CreateLogEntry(Guid incidentId, string categoryIdentifiers, string customData, string internalData, DlpOperation dlpOperation)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Expected O, but got Unknown
		return new DLPPolicyLog(incidentId, categoryIdentifiers, customData, internalData, dlpOperation.ToString());
	}

	internal static string CreateCategoryIdentifiersString(string tenantId, string workload, Guid siteId, Guid itemUniqueId, string eventType)
	{
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add("EventTime", DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:ss.fffZ", CultureInfo.InvariantCulture));
		dictionary.Add("TenantId", tenantId);
		dictionary.Add("Agent", "DLP");
		dictionary.Add("Source", workload);
		dictionary.Add("Scope", siteId.ToString());
		dictionary.Add("ItemId", itemUniqueId.ToString());
		dictionary.Add("EventType", eventType);
		dictionary.Add("LineId", 1);
		Dictionary<string, object> dictionary2 = dictionary;
		return new Serializer().SerializeToJson((object)dictionary2);
	}

	internal static string[] CreateActionsArray(IList<ActionExecutionResult> actionResults)
	{
		string[] array = new string[actionResults.Count];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = actionResults[i].Name;
		}
		return array;
	}

	internal static string CreateActionsString(IList<string> actionNames)
	{
		StringBuilder stringBuilder = new StringBuilder("[");
		int count = actionNames.Count;
		if (count > 0)
		{
			stringBuilder.Append("\"");
			stringBuilder.Append(actionNames[0]);
			stringBuilder.Append("\"");
		}
		for (int i = 1; i < count; i++)
		{
			stringBuilder.Append(", \"");
			stringBuilder.Append(actionNames[i]);
			stringBuilder.Append("\"");
		}
		stringBuilder.Append("]");
		return stringBuilder.ToString();
	}

	internal static string TranslateRuleMode(RuleMode untranslatedMode)
	{
		return untranslatedMode switch
		{
			RuleMode.Audit => "TestWithoutNotifyUser", 
			RuleMode.AuditAndNotify => "TestWithNotifyUser", 
			RuleMode.Enforce => "Enable", 
			_ => untranslatedMode.ToString(), 
		};
	}

	internal static IList<ClassificationResult> GenerateClassificationArray(IDictionary<Guid, ClassificationResult> classificationResultsDictionary, PolicyRule rule)
	{
		List<ClassificationResult> list = new List<ClassificationResult>();
		if (classificationResultsDictionary != null && classificationResultsDictionary.Values != null)
		{
			HashSet<Guid> classificationsFromCondition = PolicyUtils.GetClassificationsFromCondition(rule.Condition);
			foreach (Guid item in classificationsFromCondition)
			{
				if (classificationResultsDictionary.ContainsKey(item))
				{
					list.Add(classificationResultsDictionary[item]);
				}
			}
		}
		return list;
	}

	internal static string[] FormatClassificationArray(IList<ClassificationResult> matchedClassifications)
	{
		string[] array = new string[matchedClassifications.Count];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = CreateSingleClassification(matchedClassifications[i]);
		}
		return array;
	}

	internal static string CreateSingleClassification(ClassificationResult classification)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("Id=");
		stringBuilder.Append(classification.ClassificationId);
		stringBuilder.Append(";Count=");
		stringBuilder.Append(classification.Count);
		stringBuilder.Append(";Confidence=");
		stringBuilder.Append(classification.Confidence);
		return stringBuilder.ToString();
	}
}
