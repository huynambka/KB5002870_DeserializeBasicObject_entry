using System;
using System.Collections.Generic;
using System.Linq;

namespace Microsoft.Office.CompliancePolicy.PolicyEvaluation;

public class HoldAction : Action
{
	public const string ActionName = "Hold";

	internal const int PermanentHoldDurationValue = 0;

	private static Type[] argumentTypes = new Type[2]
	{
		typeof(string),
		typeof(string)
	};

	public override string Name => "Hold";

	public HoldDurationHint HoldDurationDisplayHint { get; private set; }

	public int HoldDurationDays { get; private set; }

	public override Type[] ArgumentsType => argumentTypes;

	protected internal HoldAction(List<Argument> arguments, string externalName)
		: base(arguments, externalName)
	{
		InitializeHoldSettings(arguments);
	}

	protected internal HoldAction(ActionData actionData, CreationContext creationContext)
		: base(actionData, creationContext)
	{
		InitializeHoldSettings(base.Arguments);
	}

	public static HoldAction Create(ActionData actionData, CreationContext creationContext)
	{
		return new HoldAction(actionData, creationContext);
	}

	public override void ValidateArguments(List<Argument> inputArguments)
	{
		if (inputArguments == null)
		{
			throw new CompliancePolicyValidationException("Argument list is null - action '{0}'", Name);
		}
		if (inputArguments.Count == ArgumentsType.Count())
		{
			if (!ArgumentsType.SequenceEqual(inputArguments.Select((Argument x) => x.Type)))
			{
				throw new CompliancePolicyValidationException("Argument list mismatches - action '{0}'", Name);
			}
			return;
		}
		if (inputArguments.Count == ArgumentsType.Count() - 1)
		{
			if (ArgumentsType.First() != inputArguments.First().Type)
			{
				throw new CompliancePolicyValidationException("Argument list mismatches - action '{0}'", Name);
			}
			return;
		}
		throw new CompliancePolicyValidationException("Argument list mismatches - action '{0}'", Name);
	}

	protected override ExecutionControl OnExecute(PolicyEvaluationContext context)
	{
		throw new NotImplementedException("The HoldAction can only be used for PS object model serialization. Workloads must implement OnExecute.");
	}

	private void InitializeHoldSettings(IList<Argument> arguments)
	{
		if (arguments == null)
		{
			throw new CompliancePolicyValidationException("Argument list is null");
		}
		string s = arguments[0].GetValue(null).ToString();
		HoldDurationDays = ((!int.TryParse(s, out var result)) ? int.MaxValue : result);
		if (arguments.Count == 2)
		{
			s = arguments[1].GetValue(null).ToString();
			HoldDurationDisplayHint = (Enum.TryParse<HoldDurationHint>(s, out var result2) ? result2 : HoldDurationHint.Days);
		}
		else
		{
			HoldDurationDisplayHint = HoldDurationHint.Days;
		}
	}
}
