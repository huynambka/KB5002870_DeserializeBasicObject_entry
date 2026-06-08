using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading;
using Microsoft.Office.CompliancePolicy.ComplianceData;

namespace Microsoft.Office.CompliancePolicy.PolicyEvaluation;

public class NotifyUserAction : NotifyActionBase
{
	public static class ContentParameters
	{
		public const string MatchedConditions = "%%MatchedConditions%%";

		public const string ContentUrl = "%%ContentUrl%%";

		public const string ContentName = "%%ContentName%%";

		public const string AppliedActions = "%%AppliedActions%%";
	}

	internal const string PolicyTipDelimiter = ":";

	private static readonly Version minVersion = new Version("1.00.0003.000");

	private static readonly Lazy<PolicyLocalizedStrings> localizedStrings = new Lazy<PolicyLocalizedStrings>(() => new PolicyLocalizedStrings(), LazyThreadSafetyMode.PublicationOnly);

	public override string Name => "NotifyUser";

	public override Version MinimumVersion
	{
		get
		{
			if (base.Arguments.Count >= 5 && base.Arguments[4].Type == typeof(List<string>))
			{
				return minVersion;
			}
			return new Version("1.00.0002.000");
		}
	}

	public virtual bool ShouldShowPolicyTip => true;

	public RuleOverrideOptions OverrideOption { get; private set; }

	public string CustomizedEmailContent { get; private set; }

	public Dictionary<string, string> CustomizedPolicyTipContents { get; private set; }

	internal string DefaultEmailContent => string.Format("{0} {1} {2}:<br />{3}<br />{4}<br />", LocalizedStrings.NotifyUserGeneralText, "%%AppliedActions%%", LocalizedStrings.IssuesTitle, "%%MatchedConditions%%", "%%ContentUrl%%");

	protected internal string EmailContent { get; private set; }

	protected virtual PolicyLocalizedStrings LocalizedStrings => localizedStrings.Value;

	protected internal NotifyUserAction(List<Argument> arguments, string externalName)
		: base(arguments, externalName)
	{
		Initialize(arguments);
	}

	protected internal NotifyUserAction(ActionData actionData, CreationContext creationContext)
		: base(actionData, creationContext)
	{
		Initialize(base.Arguments);
	}

	public static NotifyUserAction Create(ActionData actionData, CreationContext creationContext)
	{
		return new NotifyUserAction(actionData, creationContext);
	}

	public virtual string GetPolicyTipContent(CultureInfo culture)
	{
		string text = null;
		if (CustomizedPolicyTipContents != null)
		{
			text = PolicyUtils.GetLocalizedValue(CustomizedPolicyTipContents, culture);
		}
		if (string.IsNullOrWhiteSpace(text))
		{
			text = LocalizedStrings.PolicyTipContent;
		}
		return text;
	}

	public override bool ShouldExecute(PolicyRule rule)
	{
		if (rule.Enabled == RuleState.Enabled)
		{
			if (rule.Mode != RuleMode.Enforce)
			{
				return rule.Mode == RuleMode.AuditAndNotify;
			}
			return true;
		}
		return false;
	}

	public override void ValidateArguments(List<Argument> inputArguments)
	{
		base.ValidateArguments(inputArguments);
		if (inputArguments.Count >= 3)
		{
			if (!(inputArguments[2] is Value { ParsedValue: not null } value))
			{
				throw new CompliancePolicyValidationException("Argument 'allow override' must not be empty - action '{0}'", Name);
			}
			if (!Enum.TryParse<RuleOverrideOptions>(value.RawValues[0], ignoreCase: true, out var _))
			{
				throw new CompliancePolicyValidationException("Argument {0} has the wrong type - action '{1}'", value.RawValues[0], Name);
			}
			if (inputArguments.Count < 4)
			{
				return;
			}
			if (!(inputArguments[3] is Value { ParsedValue: not null } value2) || !(value2.ParsedValue is string))
			{
				throw new CompliancePolicyValidationException("Argument 'email text' must not be empty - action '{0}'", Name);
			}
			if (inputArguments.Count == 4)
			{
				ArgumentValidator.ThrowIfNullOrWhiteSpace("EmailText", (string)value2.ParsedValue);
			}
			if (inputArguments.Count >= 5)
			{
				if (!(inputArguments[4] is Value { ParsedValue: not null } value3) || (!(value3.ParsedValue is string) && !(value3.ParsedValue is List<string>)))
				{
					throw new CompliancePolicyValidationException("Argument 'policy tip text' must not be empty - action '{0}'", Name);
				}
				if (value3.ParsedValue is string)
				{
					ArgumentValidator.ThrowIfNullOrWhiteSpace("PolicyTipText", (string)value3.ParsedValue);
				}
				else if (((List<string>)value3.ParsedValue).Any(string.IsNullOrWhiteSpace))
				{
					throw new CompliancePolicyValidationException("Argument 'policy tip text' must not contain empty values - action '{0}'", Name);
				}
			}
			return;
		}
		throw new CompliancePolicyValidationException("Wrong argument count: Expected 2 or 3, but {0} actually. The - action '{1}'", inputArguments.Count, Name);
	}

	internal static void BuildMultiLocalePolicyTipContent(string policyTipContent, Dictionary<string, string> customizedPolicyTips)
	{
		int num = policyTipContent.IndexOf(":");
		if (num <= 0 || num == policyTipContent.Length - 1)
		{
			throw new CompliancePolicyValidationException("Argument for NotifyUserAction is in incorrect format: '{0}'", policyTipContent);
		}
		string text = policyTipContent.Substring(0, num).Trim();
		if (string.IsNullOrWhiteSpace(text))
		{
			throw new CompliancePolicyValidationException("Argument for NotifyUserAction is in incorrect format: '{0}'", policyTipContent);
		}
		string value = policyTipContent.Substring(num + ":".Length);
		if (string.IsNullOrWhiteSpace(value))
		{
			throw new CompliancePolicyValidationException("Argument for NotifyUserAction is in incorrect format: '{0}'", policyTipContent);
		}
		if (customizedPolicyTips.ContainsKey(text))
		{
			throw new CompliancePolicyValidationException("Argument for NotifyUserAction is in incorrect format: '{0}'. Duplicated culture found: {1}", policyTipContent, text);
		}
		customizedPolicyTips.Add(text, value);
	}

	internal override void SetActionTag(ComplianceItem item, PolicyRule rule, bool addTag)
	{
		base.SetActionTag(item, rule, addTag);
		if (ShouldShowPolicyTip)
		{
			Action.InternalSetActionTag(item, rule, this, addTag, "TagShowPolicyTip", Action.DefaultHashCode, null);
		}
	}

	private void BuildPolicyTipFromSingleString(string legacyPolicyTip)
	{
		CustomizedPolicyTipContents = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase) { { "default", legacyPolicyTip } };
	}

	private void BuildPolicyTipFromStringList(IEnumerable<string> mulitLocalePolicyTips)
	{
		CustomizedPolicyTipContents = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
		foreach (string mulitLocalePolicyTip in mulitLocalePolicyTips)
		{
			BuildMultiLocalePolicyTipContent(mulitLocalePolicyTip, CustomizedPolicyTipContents);
		}
	}

	private void Initialize(IList<Argument> arguments)
	{
		OverrideOption = (RuleOverrideOptions)Enum.Parse(typeof(RuleOverrideOptions), ((Value)arguments[2]).RawValues[0]);
		if (arguments.Count >= 4)
		{
			CustomizedEmailContent = (string)arguments[3].GetValue(null);
			EmailContent = ((!string.IsNullOrWhiteSpace(CustomizedEmailContent)) ? CustomizedEmailContent : DefaultEmailContent);
			if (arguments.Count < 5)
			{
				return;
			}
			if (arguments[4].Type == typeof(string))
			{
				string text = (string)arguments[4].GetValue(null);
				if (!string.IsNullOrWhiteSpace(text))
				{
					BuildPolicyTipFromSingleString(text);
				}
			}
			else
			{
				List<string> list = (List<string>)arguments[4].GetValue(null);
				if (list != null && list.Any((string mpt) => !string.IsNullOrWhiteSpace(mpt)))
				{
					BuildPolicyTipFromStringList(list);
				}
			}
		}
		else
		{
			EmailContent = DefaultEmailContent;
			CustomizedPolicyTipContents = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
		}
	}
}
