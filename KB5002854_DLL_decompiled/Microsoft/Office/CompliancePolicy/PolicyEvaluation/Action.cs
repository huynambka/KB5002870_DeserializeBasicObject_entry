using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Microsoft.Office.CompliancePolicy.ComplianceData;

namespace Microsoft.Office.CompliancePolicy.PolicyEvaluation;

public abstract class Action
{
	internal static readonly Type[] DefaultArgumentsTypeList = new Type[0];

	protected internal static readonly int DefaultHashCode = 0;

	private List<Argument> arguments = new List<Argument>(0);

	private string externalName;

	public abstract string Name { get; }

	public string ExternalName
	{
		get
		{
			if (string.IsNullOrWhiteSpace(externalName))
			{
				return Name;
			}
			return externalName;
		}
		set
		{
			externalName = value;
		}
	}

	public bool HasExternalName
	{
		get
		{
			if (!string.IsNullOrWhiteSpace(externalName))
			{
				return !Name.Equals(externalName);
			}
			return false;
		}
	}

	public virtual Version MinimumVersion => PolicyRule.BaseVersion;

	public IList<Argument> Arguments => arguments;

	public virtual Type[] ArgumentsType => DefaultArgumentsTypeList;

	public virtual bool IsUnExecutable => false;

	public virtual bool IsReExecutable => false;

	protected Action(List<Argument> arguments, string externalName)
	{
		ValidateArguments(arguments);
		this.arguments = arguments;
		if (externalName != null)
		{
			ExternalName = externalName;
		}
	}

	protected Action(ActionData actionData, CreationContext creationContext)
	{
		List<Argument> list = new List<Argument>(actionData.Arguments.Count);
		foreach (ArgumentData argument in actionData.Arguments)
		{
			Value item = ((argument.Values != null) ? new Value(argument.Values) : new Value(argument.Value));
			list.Add(item);
		}
		ValidateArguments(list);
		arguments = list;
		string value = null;
		if (actionData.Properties != null && actionData.Properties.TryGetValue("externalName", out value))
		{
			ExternalName = value;
		}
	}

	public virtual void ValidateArguments(List<Argument> inputArguments)
	{
		if (inputArguments == null)
		{
			throw new CompliancePolicyValidationException("Argument list is null - action '{0}'", Name);
		}
		Type[] argumentsType = ArgumentsType;
		if (argumentsType.Length != inputArguments.Count)
		{
			throw new CompliancePolicyValidationException("Argument list mismatches - action '{0}'", Name);
		}
		if (argumentsType.Where((Type t, int index) => t != inputArguments[index].Type).Any())
		{
			throw new CompliancePolicyValidationException("Argument list mismatches - action '{0}'", Name);
		}
	}

	public virtual bool ShouldExecute(PolicyRule rule)
	{
		if (rule.Enabled == RuleState.Enabled)
		{
			return rule.Mode == RuleMode.Enforce;
		}
		return false;
	}

	public override int GetHashCode()
	{
		return DefaultHashCode;
	}

	public ExecutionControl Execute(PolicyEvaluationContext context)
	{
		return OnExecute(context);
	}

	public ExecutionControl UnExecute(PolicyEvaluationContext context)
	{
		if (!IsUnExecutable)
		{
			throw new NotSupportedException("The action is not unexecutable!");
		}
		return OnUnExecute(context);
	}

	public virtual void Link(LinkingContext context)
	{
	}

	internal virtual void SetActionTag(ComplianceItem item, PolicyRule rule, bool addTag)
	{
		InternalSetActionTag(item, rule, this, addTag, null, null, GetActionTagProperties());
	}

	protected static void InternalSetActionTag(ComplianceItem item, PolicyRule rule, Action action, bool addTag, string actionName, int? actionHashCode, IDictionary<string, string> tagProperties)
	{
		string text = ((actionName == null) ? action.Name : actionName);
		string ruleVersion = (actionHashCode.HasValue ? actionHashCode.Value.ToString(CultureInfo.InvariantCulture) : action.GetHashCode().ToString());
		ComplianceItemRuleInfo value;
		if (addTag)
		{
			if (item.ComplianceItemProperties == null)
			{
				item.ComplianceItemProperties = new ComplianceItemProperties();
			}
			if (item.ComplianceItemProperties.Rules == null)
			{
				item.ComplianceItemProperties.Rules = new Dictionary<Guid, ComplianceItemRuleInfo>();
			}
			if (!item.ComplianceItemProperties.Rules.ContainsKey(rule.ImmutableId))
			{
				item.ComplianceItemProperties.Rules.Add(rule.ImmutableId, new ComplianceItemRuleInfo
				{
					RuleId = rule.ImmutableId
				});
			}
			if (item.ComplianceItemProperties.Rules[rule.ImmutableId].Actions == null)
			{
				item.ComplianceItemProperties.Rules[rule.ImmutableId].Actions = new Dictionary<string, ComplianceItemActionInfo>();
			}
			item.ComplianceItemProperties.Rules[rule.ImmutableId].Actions[text] = new ComplianceItemActionInfo
			{
				ActionName = text,
				RuleVersion = ruleVersion,
				CodeVersion = action.MinimumVersion.ToString(),
				LastAppliedTimeUTC = DateTime.UtcNow,
				Properties = tagProperties
			};
		}
		else if (item.ComplianceItemProperties != null && item.ComplianceItemProperties.Rules != null && item.ComplianceItemProperties.Rules.TryGetValue(rule.ImmutableId, out value) && value.Actions != null && value.Actions.ContainsKey(text))
		{
			value.Actions.Remove(text);
		}
	}

	protected virtual IDictionary<string, string> GetActionTagProperties()
	{
		return null;
	}

	protected abstract ExecutionControl OnExecute(PolicyEvaluationContext context);

	protected virtual ExecutionControl OnUnExecute(PolicyEvaluationContext context)
	{
		throw new NotImplementedException("The " + Name + " action can only be used for PS object model serialization. Workloads must implement OnUnExecute.");
	}
}
