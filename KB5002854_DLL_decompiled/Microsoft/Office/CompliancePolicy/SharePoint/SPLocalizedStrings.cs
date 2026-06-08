using System;
using System.Globalization;
using System.Threading;
using Microsoft.Office.CompliancePolicy.PolicyEvaluation;
using Microsoft.Office.RecordsManagement.Internal;

namespace Microsoft.Office.CompliancePolicy.SharePoint;

public class SPLocalizedStrings : PolicyLocalizedStrings
{
	private const string rid_EmailSubjectWithBlockAccessApplied = "$Resources:dlccore,GIR_EmailSubject_BlockAccessApplied;";

	private const string rid_EmailSubjectWithNoRestrictiveActionApplied = "$Resources:dlccore,GIR_EmailSubject_NoRestrictiveActionApplied;";

	private const string rid_ContentUrlTextSharePoint = "$Resources:dlccore,GIR_EmailBody_GeneralUrlText;";

	private const string rid_PolicyNotifyGeneralText = "$Resources:dlccore,Policy_Notify_GeneralText;";

	private const string rid_IssuesTitle = "$Resources:dlccore,GIR_EmailBody_IssuesTitle;";

	private const string rid_PredicateDetailsContentContainsSensitiveInformation = "$Resources:dlccore,GIR_Predicate_ContentContainsSensitiveInformation;";

	private const string rid_PredicateDetailsContentContainsLabelInformation = "$Resources:dlccore,GIR_Predicate_ContentContainsLabelInformation;";

	private const string rid_PredicateDetailsContentMetadataContains = "$Resources:dlccore,GIR_Predicate_ContentMetadataContains;";

	private const string rid_PredicateDetailsAccessScopeInternalUsersOnly = "$Resources:dlccore,GIR_Predicate_AccessScopeInternalUsersOnly;";

	private const string rid_PredicateDetailsAccessScopeIncludeExternalUsers = "$Resources:dlccore,GIR_Predicate_AccessScopeIncludeExternalUsers;";

	private const string rid_ActionBlockAccessSharePoint = "$Resources:dlccore,GIR_BlockAccessAction_Description;";

	private const string rid_BlockAccessActionDescription = "$Resources:dlccore,GIR_BlockAccessAction_Description;";

	private const string rid_BlockSharingWithGuestActionDescription = "$Resources:dlccore,GIR_BlockSharingWithGuestAction_Description;";

	private const string rid_ContentTitlesSubject = "$Resources:dlccore,Email_ContentTitle_Subject;";

	private const string rid_ContentTitlesMessageHeader = "$Resources:dlccore,Email_ContentTitle_MessageHeader;";

	private const string rid_ContentTitlesWorkload = "$Resources:dlccore,Email_ContentTitle_Workload;";

	private const string rid_ContentTitlesMatchedItem = "$Resources:dlccore,Email_ContentTitle_MatchedItem;";

	private const string rid_ContentTitlesTitle = "$Resources:dlccore,Email_ContentTitle_Title;";

	private const string rid_ContentTitlesDocumentAuthor = "$Resources:dlccore,Email_ContentTitle_DocumentAuthor;";

	private const string rid_ContentTitlesDocumentLastModifier = "$Resources:dlccore,Email_ContentTitle_DocumentLastModifier;";

	private const string rid_ContentTitlesSeverity = "$Resources:dlccore,Email_ContentTitle_Severity;";

	private const string rid_ContentTitlesLabel = "$Resources:dlccore,Email_ContentTitle_Label;";

	private const string rid_ContentTitlesMatchedCondition = "$Resources:dlccore,Email_ContentTitle_MatchedCondition;";

	private const string rid_ContentTitlesSensitiveInformationCondition = "$Resources:dlccore,Email_ContentTitle_SensitiveInformationCondition;";

	private const string rid_ContentTitlesRuleMatched = "$Resources:dlccore,Email_ContentTitle_RuleMatched;";

	private const string rid_ContentTitlesRuleActions = "$Resources:dlccore,Email_ContentTitle_RuleActions;";

	private const string rid_ContentTitlesPolicyName = "$Resources:dlccore,Email_ContentTitle_PolicyName;";

	private const string rid_ContentTitlesPolicyId = "$Resources:dlccore,Email_ContentTitle_PolicyId;";

	private const string rid_ContentTitlesDetection = "$Resources:dlccore,Email_ContentTitle_Detection;";

	private static readonly Lazy<SPLocalizedStrings> localizedStrings = new Lazy<SPLocalizedStrings>(() => new SPLocalizedStrings(), LazyThreadSafetyMode.PublicationOnly);

	public static SPLocalizedStrings LocalizedStrings => localizedStrings.Value;

	public override string PolicyTipContent => Utility.GetResxResourceString("$Resources:dlccore,Policy_Notify_GeneralText;", CultureInfo.CurrentCulture);

	public override string NotifyUserGeneralText => Utility.GetResxResourceString("$Resources:dlccore,Policy_Notify_GeneralText;", CultureInfo.CurrentCulture);

	public override string IssuesTitle => Utility.GetResxResourceString("$Resources:dlccore,GIR_EmailBody_IssuesTitle;", CultureInfo.CurrentCulture);

	public override string PredicateDetailsContentContainsSensitiveInformation => Utility.GetResxResourceString("$Resources:dlccore,GIR_Predicate_ContentContainsSensitiveInformation;", CultureInfo.CurrentCulture);

	public override string PredicateDetailsContentContainsLabelInformation => Utility.GetResxResourceString("$Resources:dlccore,GIR_Predicate_ContentContainsLabelInformation;", CultureInfo.CurrentCulture);

	public override string PredicateDetailsContentMetadataContains => Utility.GetResxResourceString("$Resources:dlccore,GIR_Predicate_ContentMetadataContains;", CultureInfo.CurrentCulture);

	public override string PredicateDetailsAccessScopeInternalUsersOnly => Utility.GetResxResourceString("$Resources:dlccore,GIR_Predicate_AccessScopeInternalUsersOnly;", CultureInfo.CurrentCulture);

	public override string PredicateDetailsAccessScopeIncludeExternalUsers => Utility.GetResxResourceString("$Resources:dlccore,GIR_Predicate_AccessScopeIncludeExternalUsers;", CultureInfo.CurrentCulture);

	public string BlockAccessActionDescription => Utility.GetResxResourceString("$Resources:dlccore,GIR_BlockAccessAction_Description;", CultureInfo.CurrentCulture);

	public string BlockSharingWithExternalUserDescription => Utility.GetResxResourceString("$Resources:dlccore,GIR_BlockSharingWithGuestAction_Description;", CultureInfo.CurrentCulture);

	public string ContentTitlesSubject => Utility.GetResxResourceString("$Resources:dlccore,Email_ContentTitle_Subject;", CultureInfo.CurrentCulture);

	public string ContentTitlesMessageHeader => Utility.GetResxResourceString("$Resources:dlccore,Email_ContentTitle_MessageHeader;", CultureInfo.CurrentCulture);

	public string ContentTitlesWorkload => Utility.GetResxResourceString("$Resources:dlccore,Email_ContentTitle_Workload;", CultureInfo.CurrentCulture);

	public string ContentTitlesMatchedItem => Utility.GetResxResourceString("$Resources:dlccore,Email_ContentTitle_MatchedItem;", CultureInfo.CurrentCulture);

	public string ContentTitlesTitle => Utility.GetResxResourceString("$Resources:dlccore,Email_ContentTitle_Title;", CultureInfo.CurrentCulture);

	public string ContentTitlesDocumentAuthor => Utility.GetResxResourceString("$Resources:dlccore,Email_ContentTitle_DocumentAuthor;", CultureInfo.CurrentCulture);

	public string ContentTitlesDocumentLastModifier => Utility.GetResxResourceString("$Resources:dlccore,Email_ContentTitle_DocumentLastModifier;", CultureInfo.CurrentCulture);

	public string ContentTitlesSeverity => Utility.GetResxResourceString("$Resources:dlccore,Email_ContentTitle_Severity;", CultureInfo.CurrentCulture);

	public string ContentTitlesLabel => Utility.GetResxResourceString("$Resources:dlccore,Email_ContentTitle_Label;", CultureInfo.CurrentCulture);

	public string ContentTitlesMatchedCondition => Utility.GetResxResourceString("$Resources:dlccore,Email_ContentTitle_MatchedCondition;", CultureInfo.CurrentCulture);

	public string ContentTitlesSensitiveInformationCondition => Utility.GetResxResourceString("$Resources:dlccore,Email_ContentTitle_SensitiveInformationCondition;", CultureInfo.CurrentCulture);

	public string ContentTitlesRuleMatched => Utility.GetResxResourceString("$Resources:dlccore,Email_ContentTitle_RuleMatched;", CultureInfo.CurrentCulture);

	public string ContentTitlesRuleActions => Utility.GetResxResourceString("$Resources:dlccore,Email_ContentTitle_RuleActions;", CultureInfo.CurrentCulture);

	public string ContentTitlesPolicyName => Utility.GetResxResourceString("$Resources:dlccore,Email_ContentTitle_PolicyName;", CultureInfo.CurrentCulture);

	public string ContentTitlesPolicyId => Utility.GetResxResourceString("$Resources:dlccore,Email_ContentTitle_PolicyId;", CultureInfo.CurrentCulture);

	public string ContentTitlesDetection => Utility.GetResxResourceString("$Resources:dlccore,Email_ContentTitle_Detection;", CultureInfo.CurrentCulture);

	public string EmailSubjectWithBlockAccessApplied => Utility.GetResxResourceString("$Resources:dlccore,GIR_EmailSubject_BlockAccessApplied;", CultureInfo.CurrentCulture) + "%%ContentName%%";

	public string EmailSubjectWithNoRestrictiveActionApplied => Utility.GetResxResourceString("$Resources:dlccore,GIR_EmailSubject_NoRestrictiveActionApplied;", CultureInfo.CurrentCulture) + "%%ContentName%%";

	public string ContentUrlTextSharepoint => Utility.GetResxResourceString("$Resources:dlccore,GIR_EmailBody_GeneralUrlText;", CultureInfo.CurrentCulture);

	public string ResxBlockGuestAccessActionDescription => "$Resources:dlccore,GIR_BlockSharingWithGuestAction_Description;";

	public string ResxBlockAccessActionDescription => "$Resources:dlccore,GIR_BlockAccessAction_Description;";

	public string ResxPredicateDetailsContentMetadataContains => "$Resources:dlccore,GIR_Predicate_ContentMetadataContains;";

	public string ResxPolicyTipGenerateText => "$Resources:dlccore,Policy_Notify_GeneralText;";

	public string ResxPredicateDetailsContentContainsSensitiveInformation => "$Resources:dlccore,GIR_Predicate_ContentContainsSensitiveInformation;";

	public string ResxPredicateDetailsContentContainsLabelInformation => "$Resources:dlccore,GIR_Predicate_ContentContainsLabelInformation;";

	public string ResxPredicateDetailsAccessScopeIncludeExternalUsers => "$Resources:dlccore,GIR_Predicate_AccessScopeIncludeExternalUsers;";

	public string ResxPredicateDetailsAccessScopeInternalUsersOnly => "$Resources:dlccore,GIR_Predicate_AccessScopeInternalUsersOnly;";
}
