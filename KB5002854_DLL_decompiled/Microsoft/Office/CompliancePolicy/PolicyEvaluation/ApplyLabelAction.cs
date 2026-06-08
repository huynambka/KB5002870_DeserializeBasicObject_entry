using System;
using System.Collections.Generic;

namespace Microsoft.Office.CompliancePolicy.PolicyEvaluation;

public sealed class ApplyLabelAction : Action
{
	internal const string ActionName = "ApplyLabel";

	private static readonly Version minVersion = new Version("1.00.0005.000");

	public override string Name => "ApplyLabel";

	public override Version MinimumVersion => minVersion;

	public ApplyLabelAction(string externalName)
		: this(new List<Argument>(0), externalName)
	{
	}

	public ApplyLabelAction(List<Argument> arguments, string externalName)
		: base(arguments, externalName)
	{
	}

	public ApplyLabelAction(ActionData actionData, CreationContext creationContext)
		: base(actionData, creationContext)
	{
	}

	public static ApplyLabelAction Create(ActionData actionData, CreationContext creationContext)
	{
		return new ApplyLabelAction(actionData, creationContext);
	}

	public override void ValidateArguments(List<Argument> inputArguments)
	{
		if (inputArguments == null)
		{
			throw new CompliancePolicyValidationException("Argument list is null - action '{0}'", Name);
		}
	}

	protected override ExecutionControl OnExecute(PolicyEvaluationContext context)
	{
		return ExecutionControl.Execute;
	}
}
