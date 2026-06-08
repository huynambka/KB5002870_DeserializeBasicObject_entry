using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Office.CompliancePolicy.PolicyConfiguration;

namespace Microsoft.Office.CompliancePolicy.PolicyEvaluation;

public class PolicyRule
{
	public const string DefaultStage = "Default";

	public static readonly Version BaseVersion = new Version("1.00.0000.000");

	private static readonly char[] SupportedStagesSeparator = new char[1] { ';' };

	private static readonly HashSet<string> DefaultSupportedStages = new HashSet<string>(new string[1] { "Default" }, StringComparer.InvariantCultureIgnoreCase);

	private readonly Dictionary<string, List<RuleTag>> tags = new Dictionary<string, List<RuleTag>>();

	private HashSet<string> supportedStages = DefaultSupportedStages;

	private string supportedStageString = "Default";

	public Condition Condition { get; set; }

	public IList<Action> Actions { get; set; }

	public string Name { get; set; }

	public Guid ImmutableId { get; set; }

	public string Comments { get; set; }

	public RuleState Enabled { get; set; }

	public PolicyRuleErrorAction? RuleErrorAction { get; set; }

	public Guid StorageId { get; set; }

	public Guid? ManagementRuleId { get; set; }

	public Guid ParentPolicyId { get; set; }

	public string SupportedStageString => supportedStageString;

	public Version MinimumVersion
	{
		get
		{
			Version version = Condition.MinimumVersion;
			foreach (Action action in Actions)
			{
				Version minimumVersion = action.MinimumVersion;
				if (version < minimumVersion)
				{
					version = minimumVersion;
				}
			}
			return version;
		}
	}

	public DateTime? WhenChangedUtc { get; set; }

	public bool IsCompatibleVersion { get; set; }

	public DateTime? ExpiryDate { get; set; }

	public DateTime? ActivationDate { get; set; }

	public RuleMode Mode { get; set; }

	public bool IsOverridable => PolicyUtils.GetRuleOverrideOptions(this) != RuleOverrideOptions.None;

	public RuleSeverity ReportSeverityLevel { get; set; }

	public int Priority { get; set; }

	public Workload ApplicableWorkload { get; set; }

	public RuleType RuleType { get; set; }

	public IList<KeyValuePair<string, string>> Settings { get; set; }

	public IList<object> LabelActions { get; set; }

	public PolicyRule()
	{
		InitializeProperties();
	}

	public IEnumerable<RuleTag> GetTags()
	{
		return tags.SelectMany((KeyValuePair<string, List<RuleTag>> tagItem) => tagItem.Value);
	}

	public IEnumerable<RuleTag> GetTags(string tagType)
	{
		if (tags.TryGetValue(tagType, out var value))
		{
			return value;
		}
		return new List<RuleTag>(0);
	}

	public void AddTag(RuleTag tag)
	{
		if (tags.TryGetValue(tag.TagType, out var value))
		{
			value.Add(tag);
			return;
		}
		tags.Add(tag.TagType, new List<RuleTag>(1) { tag });
	}

	public void RemoveAllTags(string tagType)
	{
		tags.Remove(tagType);
	}

	public void GetSupplementalData(SupplementalData data)
	{
		if (Condition != null)
		{
			Condition.GetSupplementalData(data);
		}
	}

	internal static PolicyRule Create(PolicyRuleData policyRuleData, CreationContext creationContext, Loader loader)
	{
		if (!policyRuleData.IsCompatibleVersion)
		{
			PolicyRule policyRule = new PolicyRule();
			policyRule.Name = policyRuleData.Name;
			policyRule.IsCompatibleVersion = false;
			policyRule.StorageId = policyRuleData.StorageId;
			return policyRule;
		}
		policyRuleData.AttributeData.TryGetValue("comments", out var value);
		Guid result = Guid.Empty;
		if (PolicyUtils.ContainsNonNullOrEmptyValue(policyRuleData.AttributeData, "id") && !Guid.TryParse(policyRuleData.AttributeData["id"], out result))
		{
			throw new CompliancePolicyParserException(string.Format("Invalid Attribute {0} {1}", "id", policyRuleData.AttributeData["id"]));
		}
		Guid result2 = Guid.Empty;
		if (PolicyUtils.ContainsNonNullOrEmptyValue(policyRuleData.AttributeData, "managementRuleId") && !Guid.TryParse(policyRuleData.AttributeData["managementRuleId"], out result2))
		{
			throw new CompliancePolicyParserException(string.Format("Invalid Attribute {0} {1}", "managementRuleId", policyRuleData.AttributeData["managementRuleId"]));
		}
		RuleState state = RuleState.Enabled;
		if (PolicyUtils.ContainsNonNullOrEmptyValue(policyRuleData.AttributeData, "enabled") && !RuleConstants.TryParseEnabled(policyRuleData.AttributeData["enabled"], out state))
		{
			throw new CompliancePolicyParserException(string.Format("Invalid Attribute {0} {1}", "enabled", policyRuleData.AttributeData["enabled"]));
		}
		DateTime? outputDate = null;
		if (policyRuleData.AttributeData.ContainsKey("expiryDate") && !PolicyUtils.TryParseNullableDateTimeUtc(policyRuleData.AttributeData["expiryDate"], out outputDate))
		{
			throw new CompliancePolicyParserException(string.Format("Invalid Attribute {0} {1}", "expiryDate", policyRuleData.AttributeData["expiryDate"]));
		}
		DateTime? outputDate2 = null;
		if (policyRuleData.AttributeData.ContainsKey("activationDate") && !PolicyUtils.TryParseNullableDateTimeUtc(policyRuleData.AttributeData["activationDate"], out outputDate2))
		{
			throw new CompliancePolicyParserException(string.Format("Invalid Attribute {0} {1}", "activationDate", policyRuleData.AttributeData["activationDate"]));
		}
		policyRuleData.AttributeData.TryGetValue("severity", out var value2);
		RuleSeverity reportSeverityLevel = RuleConstants.TryParseEnum(value2, RuleSeverity.Low);
		policyRuleData.AttributeData.TryGetValue("mode", out var value3);
		RuleMode mode = RuleConstants.TryParseEnum(value3, RuleMode.Enforce);
		policyRuleData.AttributeData.TryGetValue("errorAction", out var value4);
		PolicyRuleErrorAction? ruleErrorAction = RuleConstants.ParseRuleErrorAction(value4);
		List<RuleTag> list = PolicyUtils.ConstructRuleTags(policyRuleData.RuleTags);
		PolicyRule policyRule2 = new PolicyRule();
		policyRule2.Comments = value ?? string.Empty;
		policyRule2.Name = policyRuleData.Name;
		policyRule2.IsCompatibleVersion = true;
		policyRule2.StorageId = policyRuleData.StorageId;
		PolicyRule policyRule3 = policyRule2;
		if (policyRuleData.ConditionData != null)
		{
			policyRule3.Condition = loader.CreateCondition(policyRuleData.ConditionData, creationContext);
		}
		if (policyRuleData.ActionsData != null)
		{
			policyRule3.Actions = policyRuleData.ActionsData.Select((ActionData actionData) => loader.CreateAction(actionData, creationContext)).ToList();
		}
		if (policyRuleData.AttributeData.TryGetValue("supportedStages", out var value5) && !string.IsNullOrWhiteSpace(value5))
		{
			policyRule3.SetSupportedStages(value5.Split(SupportedStagesSeparator));
		}
		policyRuleData.AttributeData.TryGetValue("type", out var value6);
		if (!Enum.TryParse<RuleType>(value6, ignoreCase: true, out var result3))
		{
			result3 = RuleType.Undefined;
		}
		policyRule3.Enabled = state;
		policyRule3.ExpiryDate = outputDate;
		policyRule3.ActivationDate = outputDate2;
		policyRule3.Mode = mode;
		policyRule3.ImmutableId = result;
		policyRule3.ReportSeverityLevel = reportSeverityLevel;
		policyRule3.RuleErrorAction = ruleErrorAction;
		policyRule3.RuleType = result3;
		policyRule3.Settings = policyRuleData.Settings;
		list.ForEach(policyRule3.AddTag);
		if (result2 != Guid.Empty)
		{
			policyRule3.ManagementRuleId = result2;
		}
		return policyRule3;
	}

	internal void Link(LinkingContext context)
	{
		if (!IsCompatibleVersion)
		{
			return;
		}
		if (Condition != null)
		{
			Condition.Link(context);
		}
		foreach (Action action in Actions)
		{
			action.Link(context);
		}
	}

	internal bool IsSupportedForStage(string stage)
	{
		return supportedStages.Contains(stage);
	}

	private void SetSupportedStages(string[] stages)
	{
		if (stages == null || stages.Length == 0)
		{
			throw new CompliancePolicyParserException("Supported stages is invalid");
		}
		if (stages.Any(string.IsNullOrWhiteSpace))
		{
			throw new CompliancePolicyParserException(string.Format("Invalid supported stages = {0}", string.Join(",", stages)));
		}
		supportedStages = new HashSet<string>(stages.Select((string item) => item.Trim()), StringComparer.InvariantCultureIgnoreCase);
		supportedStageString = string.Join(";", supportedStages);
	}

	private void InitializeProperties()
	{
		Condition = null;
		Actions = new List<Action>(0);
		Name = string.Empty;
		ImmutableId = Guid.NewGuid();
		Comments = string.Empty;
		Enabled = RuleState.Enabled;
		IsCompatibleVersion = true;
		Mode = RuleMode.Enforce;
	}
}
