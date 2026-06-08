using System;
using System.Collections.ObjectModel;

namespace Microsoft.Office.CompliancePolicy.PolicyEvaluation;

public static class UpeConstants
{
	public enum DlpAccessTimeCondition
	{
		None,
		GuestUser,
		RequestFromUnmanagedDevice,
		RequestFromExternalNetwork,
		RequestRequireMultiFactorAuth
	}

	[Flags]
	public enum DlpAccessTimeActions
	{
		None = 0,
		BlockRuntimeAccess = 1,
		RestrictedViewOnly = 2
	}

	public static class UnifiedActions
	{
		public const string Hold = "Hold";

		public const string RetentionExpire = "RetentionExpire";

		public const string RetentionRecycle = "RetentionRecycle";

		public const string BlockAccess = "BlockAccess";

		public const string GenerateAlert = "GenerateAlert";

		public const string GenerateIncidentReport = "GenerateIncidentReport";

		public const string NotifyUser = "NotifyUser";

		public const string Encrypt = "Encrypt";

		public const string Halt = "Halt";

		public const string ApplyTag = "ApplyTag";

		public const string Log = "Log";

		public const string SupervisoryReview = "SupervisoryReview";

		public const string SupervisoryReviewInPurview = "SupervisoryReviewInPurview";

		public const string ApplyLabel = "ApplyLabel";

		public static readonly ReadOnlyCollection<string> AllActions = new ReadOnlyCollection<string>(new string[12]
		{
			"Hold", "RetentionExpire", "RetentionRecycle", "BlockAccess", "GenerateAlert", "GenerateIncidentReport", "NotifyUser", "Encrypt", "Halt", "ApplyTag",
			"SupervisoryReview", "SupervisoryReviewInPurview"
		});
	}

	public static class PolicyTagConstants
	{
		public const string TagShowPolicyTip = "TagShowPolicyTip";

		public const string RulePropertyOverride = "override";

		public const string RulePropertyReportFalsePositive = "falsePositive";

		public const string TagReporting = "TagReporting";
	}

	public static class WellKnownRuleTags
	{
		public const string TagTypeNonSerializable = "nonSerializableType";

		public const string TagNamePolicyId = "policyId";

		public const string TagNamePolicyName = "policyName";

		public const string RetentionComplianceAction = "retentionComplianceAction";

		public const string TagNameComplianceTagMetaInfo = "compliancetagMetaInfo";

		public const string TagNameRetentionRuleType = "retentionRuleType";

		public const string TagNameIsRecordLabel = "IsRecordLabel";

		public const string TagNameReviewerEmail = "ReviewerEmail";

		public const string TagNameEventTypeId = "EventTypeId";

		public const string TagNameHasRetentionAction = "HasRetentionAction";

		public const string TagNameExcludedItemClasses = "ExcludedItemClasses";

		public const string TagNameRetentionDuration = "RetentionDuration";

		public const string TagNameNotes = "Notes";

		public const string LabelId = "label";

		public const string LabelName = "labelname";

		public const string RetentionLabelActionType = "retention";

		public const string IsRecordLabel = "isrecordlabel";

		public const string RetentionAction = "retentioncomplianceaction";

		public const string RetetionDuration = "retentionduration";

		public const string RetetionBasedOn = "retentiontype";

		public const string RetetionEventType = "eventtypeid";

		public const string RetetionReviewerEmail = "revieweremail";

		public const string SiteLabelActionType = "sitelabel";

		public const string AllowAccessFromUnmanagedDevice = "allowaccessfromunmanageddevice";

		public const string SharingCapabilities = "sharingcapabilities";

		public const string AccessType = "accesstype";

		public const string RequireSenderAuthenticationEnabled = "requiresenderauthenticationenabled";

		public const string AcceptMessagesOnlyFromSendersOrMembers = "acceptmessagesonlyfromsendersormembers";

		public const string EncryptionLabelActionType = "encrypt";

		public const string ProtectionType = "protectiontype";

		public const string TemplateId = "templateid";

		public const string DisplayName = "displayname";

		public const string TagTypeSerializable = "serializableType";

		public const string RuleMajorVersion = "ruleMajorVersion";
	}

	public static class UnifiedPredicates
	{
		public const string EqualsPredicate = "equal";

		public const string IsPredicate = "is";

		public const string IsMemberOfPredicate = "isMemberOf";

		public const string ContainsDataClassificationPredicate = "containsDataClassification";

		public const string ContentMetadataContainsPredicate = "contentMetadataContains";
	}

	public static class WorkloadActions
	{
		public const string SPRuntimeAccessControl = "SPAccessTimeControl";

		public const string SPSharingGir = "SPSharingGenerateIncidentReport";

		public const string SPSharingNotify = "SPSharingNotifyUser";

		public const string SPSetNotifyUserOptions = "SPSetUserNotificationFlags";
	}

	public static class WorkloadPredicates
	{
		public const string SPHasPendingInvitation = "SPHasPendingInvitation";
	}

	public static class WorkloadFeatures
	{
		public const string DIMassiveOperationExtractor = "DIMassiveOperation";

		public const string DIAggregationCountExtractor = "DIAggregationCount";

		public const string DIDataPropertyExtractor = "DIDataProperty";

		public const string ProtectionDataPropertyExtractor = "ProtectionDataProperty";

		public const string ProtectionAggregationCountExtractor = "ProtectionAggregationCount";

		public const string ProtectionMassiveOperationCountExtractor = "ProtectionMassiveOperationCount";
	}
}
