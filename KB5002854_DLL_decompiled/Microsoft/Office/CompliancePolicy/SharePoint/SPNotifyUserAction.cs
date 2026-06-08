using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
using Microsoft.Office.CompliancePolicy.ComplianceData;
using Microsoft.Office.CompliancePolicy.PolicyEvaluation;
using Microsoft.Office.RecordsManagement.Internal;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Email;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Publishing;

namespace Microsoft.Office.CompliancePolicy.SharePoint;

public class SPNotifyUserAction : NotifyUserAction
{
	private static readonly List<string> dynamicParameters = new List<string> { "%%MatchedConditions%%", "%%ContentUrl%%", "%%ContentName%%", "%%AppliedActions%%" };

	private static int MaxNameLength = 128;

	protected override PolicyLocalizedStrings LocalizedStrings => SPLocalizedStrings.LocalizedStrings;

	public SPNotifyUserAction(List<Argument> arguments, string externalName)
		: base(arguments, externalName)
	{
	}

	public SPNotifyUserAction(ActionData actionData, CreationContext creationContext)
		: base(actionData, creationContext)
	{
	}

	public new static Microsoft.Office.CompliancePolicy.PolicyEvaluation.Action Create(ActionData actionData, CreationContext creationContext)
	{
		if (SPPolicyParserFactory.IsUndoAction("NotifyUser", actionData.Arguments))
		{
			return new SPUndoNoOpAction("NotifyUser");
		}
		return new SPNotifyUserAction(actionData, creationContext);
	}

	public override bool ShouldApplyToItem(ComplianceItem item)
	{
		if (base.ShouldApplyToItem(item))
		{
			return SPComplianceUtility.IsUnifiedDlpSendMailFlightEnabled();
		}
		return false;
	}

	public override string GetPolicyTipContent(CultureInfo culture)
	{
		string text = null;
		if (base.CustomizedPolicyTipContents != null)
		{
			text = PolicyUtils.GetLocalizedValue(base.CustomizedPolicyTipContents, culture);
		}
		if (string.IsNullOrWhiteSpace(text))
		{
			text = Utility.GetResxResourceString(SPLocalizedStrings.LocalizedStrings.ResxPolicyTipGenerateText, culture);
		}
		return text;
	}

	protected override ExecutionControl OnExecute(PolicyEvaluationContext context)
	{
		//IL_049a: Expected O, but got Unknown
		context.TraceAndLogVerbose("SPNotifyUserAction action OnExecute");
		Guid result = Guid.Empty;
		if (context != null)
		{
			Guid.TryParse(context.TenantId, out result);
		}
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SPNotifyUserAction::OnExecute", TaggingUtilities.ReserveTag(18903625u), TaggingUtilities.ReserveTag(18903626u), TaggingUtilities.ReserveTag(18903627u), string.Empty, result, null, null, (SPLogType)1);
		try
		{
			Microsoft.Office.CompliancePolicy.PolicyEvaluation.Action.InternalSetActionTag(context.SourceItem, context.CurrentRule, this, addTag: true, "TagShowPolicyTip", Microsoft.Office.CompliancePolicy.PolicyEvaluation.Action.DefaultHashCode, null);
			if (!ShouldApplyToItem(context.SourceItem))
			{
				context.TraceAndLogInformation("Mail notification is skipped for Item {0}", context.SourceItem.Id);
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(18903628u), "Mail notification is skipped either because email not enabled or item is not changed.");
				return ExecutionControl.Execute;
			}
			SPListItemComplianceItem sPListItemComplianceItem = SPComplianceUtility.GetSPListItemComplianceItem(context);
			SPWeb web = sPListItemComplianceItem.ListItem.Web;
			string contentTemplate = (SPGenerateIncidentReportAction.GetAppliedRestrictiveActions(context).Any() ? SPLocalizedStrings.LocalizedStrings.EmailSubjectWithBlockAccessApplied : SPLocalizedStrings.LocalizedStrings.EmailSubjectWithNoRestrictiveActionApplied);
			string text = GenerateContent(contentTemplate, context);
			string text2 = GenerateContent(base.EmailContent, context);
			ISet<string> set = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
			foreach (string recipient in base.RecipientList)
			{
				IEnumerable<string> specialRecipients = SPGenerateIncidentReportAction.GetSpecialRecipients(recipient, web, sPListItemComplianceItem, delegate(string errorInfo)
				{
					context.TraceAndLogError(null, errorInfo);
				});
				foreach (string item in specialRecipients)
				{
					if (!string.IsNullOrWhiteSpace(item))
					{
						if (!set.Contains(item))
						{
							if (SPMailMessageHelper.TryCreateMailAddress(item, out var result2))
							{
								if (!CommonUtilities.SendEmail(web, result2.Address, text, text2, "text/html"))
								{
									string message = $"SPNotifyUserAction: Mail send failed. Subject: '{text}'. Recipient: '{item}'";
									sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(18903629u), message);
									throw new PolicyEvaluationTransientException(message, null, isPerObjectException: true);
								}
								set.Add(item);
								ULS.SendTraceTag(36525648u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Monitorable, ActionUtils.GenerateMailContextString(RuleActionType.NotifyUser, "Mail sent", context.TenantId, sPListItemComplianceItem.ListItem.Web.Site.ID.ToString(), sPListItemComplianceItem.ComplianceItemProperties.UniqueId, context.CurrentRule.ImmutableId.ToString(), text, item, recipient));
							}
							else
							{
								ULS.SendTraceTag(18903630u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Monitorable, ActionUtils.GenerateMailContextString(RuleActionType.NotifyUser, "Send Mail :: skipping invalid recipient", context.TenantId, sPListItemComplianceItem.ListItem.Web.Site.ID.ToString(), sPListItemComplianceItem.ComplianceItemProperties.UniqueId, context.CurrentRule.ImmutableId.ToString(), text, item, recipient));
							}
						}
						else
						{
							ULS.SendTraceTag(18903631u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, ActionUtils.GenerateMailContextString(RuleActionType.NotifyUser, "Send Mail :: skipping duplicate recipient", context.TenantId, sPListItemComplianceItem.ListItem.Web.Site.ID.ToString(), sPListItemComplianceItem.ComplianceItemProperties.UniqueId, context.CurrentRule.ImmutableId.ToString(), text, item, recipient));
						}
					}
					else
					{
						ULS.SendTraceTag(18903632u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, ActionUtils.GenerateMailContextString(RuleActionType.NotifyUser, "Send Mail :: skipping blank recipient", context.TenantId, sPListItemComplianceItem.ListItem.Web.Site.ID.ToString(), sPListItemComplianceItem.ComplianceItemProperties.UniqueId, context.CurrentRule.ImmutableId.ToString(), text, item, recipient));
					}
				}
			}
			sPReliabilityMonitor.Success();
			return ExecutionControl.Execute;
		}
		catch (SPException ex)
		{
			SPException ex2 = ex;
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(18903633u), (Exception)(object)ex2);
			throw new PolicyEvaluationTransientException("SPNotifyUserAction OnExecute SPException", (Exception)(object)ex2, isPerObjectException: true);
		}
	}

	internal static string GenerateContent(string contentTemplate, PolicyEvaluationContext context)
	{
		return dynamicParameters.Aggregate(contentTemplate, (string current, string parameter) => Regex.Replace(current, parameter, GetParameterValue(parameter, context), RegexOptions.IgnoreCase));
	}

	internal static string GetParameterValue(string parameter, PolicyEvaluationContext context)
	{
		SPListItem spItem;
		SPWeb spWeb = SPComplianceUtility.GetSpWeb(context, out spItem);
		return parameter switch
		{
			"%%AppliedActions%%" => SPGenerateIncidentReportAction.GetAppliedActions(context), 
			"%%MatchedConditions%%" => SPGenerateIncidentReportAction.GetMatchedConditions(context), 
			"%%ContentUrl%%" => string.Format(SPLocalizedStrings.LocalizedStrings.ContentUrlTextSharepoint, SPGenerateIncidentReportAction.GetPolicyTipUrl(spItem, spWeb)), 
			"%%ContentName%%" => SPGenerateIncidentReportAction.GetItemName(spItem, MaxNameLength), 
			_ => throw new PolicyEvaluationPermanentException($"Invalid parameter name: '{parameter}'"), 
		};
	}
}
