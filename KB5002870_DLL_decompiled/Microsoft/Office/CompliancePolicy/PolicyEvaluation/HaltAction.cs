using System;
using System.Collections.Generic;

namespace Microsoft.Office.CompliancePolicy.PolicyEvaluation;

public class HaltAction : Action
{
	private static readonly Version minVersion = new Version("1.00.0005.000");

	private static Type[] argumentTypes = new Type[0];

	public override string Name => "Halt";

	public override Version MinimumVersion => minVersion;

	public override Type[] ArgumentsType => argumentTypes;

	public HaltAction(List<Argument> arguments, string externalName)
		: base(arguments, externalName)
	{
	}

	public HaltAction(ActionData actionData, CreationContext creationContext)
		: base(actionData, creationContext)
	{
	}

	public static HaltAction Create(ActionData actionData, CreationContext creationContext)
	{
		return new HaltAction(actionData, creationContext);
	}

	protected override ExecutionControl OnExecute(PolicyEvaluationContext context)
	{
		return ExecutionControl.SkipAll;
	}
}
