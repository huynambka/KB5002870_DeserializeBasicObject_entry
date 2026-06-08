using System;
using System.Collections.Generic;

namespace Microsoft.Office.CompliancePolicy.PolicyEvaluation;

public class RetentionRecycleAction : Action
{
	private static Type[] argumentTypes = new Type[1] { typeof(string) };

	public override Type[] ArgumentsType => argumentTypes;

	public override string Name => "RetentionRecycle";

	internal RetentionRecycleAction(List<Argument> arguments, string externalName)
		: base(arguments, externalName)
	{
	}

	internal RetentionRecycleAction(ActionData actionData, CreationContext creationContext)
		: base(actionData, creationContext)
	{
	}

	public static RetentionRecycleAction Create(ActionData actionData, CreationContext creationContext)
	{
		return new RetentionRecycleAction(actionData, creationContext);
	}

	protected override ExecutionControl OnExecute(PolicyEvaluationContext context)
	{
		throw new NotImplementedException("The RetentionRecycle can only be used for PS object model serialization. Workloads must implement OnExecute.");
	}
}
