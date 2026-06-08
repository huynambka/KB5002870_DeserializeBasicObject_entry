using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;

namespace Microsoft.Office.CompliancePolicy.PolicyEvaluation;

public abstract class NotifyActionBase : SelectivelyRetroactiveAction
{
	protected internal ReadOnlyCollection<string> RecipientList { get; private set; }

	protected NotifyActionBase(List<Argument> arguments, string externalName)
		: base(arguments, externalName)
	{
		List<string> list = (List<string>)arguments[0].GetValue(null);
		RecipientList = new ReadOnlyCollection<string>(list);
	}

	protected NotifyActionBase(ActionData actionData, CreationContext creationContext)
		: base(actionData, creationContext)
	{
		List<string> list = (List<string>)base.Arguments[0].GetValue(null);
		RecipientList = new ReadOnlyCollection<string>(list);
	}

	public override void ValidateArguments(List<Argument> inputArguments)
	{
		if (inputArguments == null || inputArguments.Count < 2)
		{
			throw new CompliancePolicyValidationException("Argument list is empty - action '{0}'", Name);
		}
		ValidateStringListArgument(inputArguments[0], "recipient list", Name);
		if (!(inputArguments[1].GetValue(null) is string text))
		{
			throw new CompliancePolicyValidationException("Argument 'retroactive parameter' is invalid - action '{0}'", Name);
		}
		ArgumentValidator.ThrowIfNullOrWhiteSpace("retroactive parameter", text);
		if (PolicyUtils.TryParseNullableDateTimeUtc(text, out var outputDate) && outputDate.HasValue)
		{
			base.RetroactiveCutTime = outputDate.Value;
			return;
		}
		if (int.TryParse(text, out var result))
		{
			ArgumentValidator.ThrowIfNegative("retroactive parameter", result);
			base.RuleMajorVersion = result;
			return;
		}
		throw new CompliancePolicyValidationException("Argument 'retroactive parameter' is invalid - action '{0}'", Name);
	}

	protected override ExecutionControl OnExecute(PolicyEvaluationContext context)
	{
		throw new NotImplementedException("The NotifyActionBase-based actions can only be used for PS object model serialization. Workloads must implement OnExecute.");
	}

	private static void ValidateStringListArgument(Argument argument, string parameterName, string actionName)
	{
		if (!(argument is Value { ParsedValue: not null } value))
		{
			throw new CompliancePolicyValidationException("Argument '{0}' must not be empty - action '{1}'", parameterName, actionName);
		}
		if (!(value.ParsedValue is List<string> source))
		{
			throw new CompliancePolicyValidationException("Argument '{0}' has the wrong type - action '{1}'", parameterName, actionName);
		}
		if (!source.Any() || source.Any((string p) => string.IsNullOrWhiteSpace(p)))
		{
			throw new CompliancePolicyValidationException("Argument '{0}' must not be empty or contain empty items - action '{1}'", parameterName, actionName);
		}
	}
}
