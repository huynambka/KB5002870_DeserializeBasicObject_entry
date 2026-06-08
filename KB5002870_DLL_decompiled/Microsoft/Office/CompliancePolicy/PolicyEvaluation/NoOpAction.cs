using System.Collections.Generic;

namespace Microsoft.Office.CompliancePolicy.PolicyEvaluation;

public sealed class NoOpAction : Action
{
	private readonly string name;

	public override string Name => name;

	public NoOpAction(List<Argument> arguments, string name, string externalName)
		: base(arguments, externalName)
	{
		this.name = name;
	}

	public NoOpAction(ActionData actionData, CreationContext creationContext)
		: base(actionData, creationContext)
	{
		name = actionData.Name;
	}

	public static NoOpAction Create(ActionData actionData, CreationContext creationContext)
	{
		return new NoOpAction(actionData, creationContext);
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
