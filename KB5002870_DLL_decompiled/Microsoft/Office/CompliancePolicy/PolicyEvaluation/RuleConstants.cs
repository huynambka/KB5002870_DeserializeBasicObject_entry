using System;

namespace Microsoft.Office.CompliancePolicy.PolicyEvaluation;

public static class RuleConstants
{
	public static class RuleTagNames
	{
		public const string Tags = "tags";

		public const string Tag = "tag";

		public const string NameAttribute = "name";

		public const string TypeAttribute = "type";
	}

	public const string TagRules = "rules";

	public const string TagRule = "rule";

	public const string TagVersion = "version";

	public const string TagCondition = "condition";

	public const string TagAction = "action";

	public const string TagTrue = "true";

	public const string TagFalse = "false";

	public const string TagNot = "not";

	public const string TagAnd = "and";

	public const string TagOr = "or";

	public const string TagArgument = "argument";

	public const string TagGreaterThan = "greaterThan";

	public const string TagLessThan = "lessThan";

	public const string TagGreaterThanOrEqual = "greaterThanOrEqual";

	public const string TagLessThanOrEqual = "lessThanOrEqual";

	public const string TagEqual = "equal";

	public const string TagIsMemberOf = "isMemberOf";

	public const string TagNameValuesPairConfiguration = "NameValuesPairConfiguration";

	public const string TagNotEqual = "notEqual";

	public const string TagContains = "contains";

	public const string TagMatches = "matches";

	public const string TagMatchesRegex = "matchesRegex";

	public const string TagIs = "is";

	public const string TagExists = "exists";

	public const string TagNotExists = "notExists";

	public const string TagNumericMatch = "numericMatch";

	public const string TagIsEmpty = "isEmpty";

	public const string TagTextScan = "textScan";

	public const string TagQueryMatch = "queryMatch";

	public const string TagTextQueryMatch = "textQueryMatch";

	public const string TagValue = "value";

	public const string TagLhsValue = "lhsValue";

	public const string TagKeyValueCollection = "keyValues";

	public const string TagKeyValue = "keyValue";

	public const string TagProperties = "properties";

	public const string TagTextProperty = "textProperty";

	public const string TagNumericProperty = "numericProperty";

	public const string TagFunctionalProperty = "functionalProperty";

	public const string TagTextScanProperty = "textScanProperty";

	public const string AttributeKey = "key";

	public const string TagList = "list";

	public const string TagPartner = "partner";

	public const string TypeInteger = "integer";

	public const string TypeString = "string";

	public const string TagRuleCOllectionName = "rulesVersioned";

	public const string AttributeRate = "rate";

	public const string AttributeName = "name";

	public const string AttributeExternalName = "externalName";

	public const string AttributeComments = "comments";

	public const string AttributeValue = "value";

	public const string AttributeProperty = "property";

	public const string AttributePropertyName = "propertyName";

	public const string AttributeTarget = "target";

	public const string AttributeRhsTarget = "rhsTarget";

	public const string AttributeType = "type";

	public const string AttributeSupplementalInfo = "suppl";

	public const string AttributeEnabled = "enabled";

	public const string AttributeSeverity = "severity";

	public const string AttributeImmutableId = "id";

	public const string AttributeManagementRuleId = "managementRuleId";

	public const string AttributeExpiryDate = "expiryDate";

	public const string AttributeActivationDate = "activationDate";

	public const string AttributeException = "exception";

	public const string AttributeExtractor = "extractor";

	public const string AttributeMode = "mode";

	public const string AttributeSubType = "subType";

	public const string AttributeErrorAction = "errorAction";

	public const string AttributeSupportedStages = "supportedStages";

	public const string EnabledTrue = "true";

	public const string EnabledFalse = "false";

	public const string RequiredMinimumVersion = "requiredMinVersion";

	public const string RequiredMaximumVersion = "requiredMaxVersion";

	public const string TagAuditOperations = "auditOperations";

	public const string TagOperations = "operation";

	public const string TagContentMetadataContains = "contentMetadataContains";

	public const string TagContentContainsDataClassification = "containsDataClassification";

	public const string TagNumericConstantExtractor = "numericConstant";

	public const string TagTextToNumberExtractor = "textToNumber";

	public const string TagArithmeticAddExtractor = "add";

	public const string TagArithmeticSubtractExtractor = "subtract";

	public const string TagArithmeticMultiplyExtractor = "multiply";

	public const string TagArithmeticDivideExtractor = "divide";

	public const string TagArithmeticModuloExtractor = "modulo";

	public const string TagArithmeticDivideAndScaleExtractor = "divideAndScale";

	public const string TagTextConstantExtractor = "textConstant";

	public const string TagNumberToTextExtractor = "numberToText";

	public const string TagConcatExtractor = "concat";

	public const string TagRegexTextExtractor = "regexText";

	public const string CommonPropertyNamePrefix = "Item.";

	public const string WorkloadPropertyNamePrefix = "ExtendedItem.";

	public const string TagRegexMatchTextScanProcessor = "regexMatch";

	public const string TagLikeProcessor = "like";

	public const string TagKeywordMatchTextScanProcessor = "keywordMatch";

	public const string TagProcessorId = "processorId";

	public const string AttributeComplianceTag = "complianceTag";

	public const string StageFilterMatching = "FilterMatching";

	public const string StageAggregating = "Aggregating";

	public const string TagSampling = "Sampling";

	public const string TagAttachmentMatches = "AttachmentMatches";

	public const string TagSettings = "settings";

	public const string TagSetting = "setting";

	public const string TagApply = "apply";

	public const string AttributeDisplayName = "displayName";

	public const string AttributeParentId = "parentId";

	public const string TagLabelAction = "labelAction";

	public const string TagContainsClassification = "containsClassification";

	public const string TagContainsLabel = "ContainsLabel";

	public static bool TryParseEnabled(string enabledString, out RuleState state)
	{
		switch (enabledString)
		{
		case "true":
			state = RuleState.Enabled;
			return true;
		case "false":
			state = RuleState.Disabled;
			return true;
		default:
			state = RuleState.Enabled;
			return false;
		}
	}

	public static PolicyRuleErrorAction? ParseRuleErrorAction(string text)
	{
		if (string.IsNullOrEmpty(text) || !Enum.TryParse<PolicyRuleErrorAction>(text, ignoreCase: true, out var result))
		{
			return null;
		}
		return result;
	}

	public static T TryParseEnum<T>(string enumText, T defaultValue) where T : struct
	{
		if (string.IsNullOrEmpty(enumText) || !Enum.TryParse<T>(enumText, out var result))
		{
			return defaultValue;
		}
		return result;
	}

	public static string StringFromRuleState(RuleState state)
	{
		return state switch
		{
			RuleState.Enabled => "true", 
			RuleState.Disabled => "false", 
			_ => throw new InvalidOperationException("Invalid RuleState Enum Value."), 
		};
	}
}
