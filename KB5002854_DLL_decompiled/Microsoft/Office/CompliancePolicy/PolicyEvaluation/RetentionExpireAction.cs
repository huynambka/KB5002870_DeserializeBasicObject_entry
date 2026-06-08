using System;
using System.Collections.Generic;

namespace Microsoft.Office.CompliancePolicy.PolicyEvaluation;

public class RetentionExpireAction : Action
{
	private static Type[] argumentTypes = new Type[1] { typeof(string) };

	public override string Name => "RetentionExpire";

	public override Type[] ArgumentsType => argumentTypes;

	internal RetentionExpireAction(List<Argument> arguments, string externalName)
		: base(arguments, externalName)
	{
	}

	internal RetentionExpireAction(ActionData actionData, CreationContext creationContext)
		: base(actionData, creationContext)
	{
	}

	public static RetentionExpireAction Create(ActionData actionData, CreationContext creationContext)
	{
		return new RetentionExpireAction(actionData, creationContext);
	}

	protected override ExecutionControl OnExecute(PolicyEvaluationContext context)
	{
		throw new NotImplementedException("The RetentionExpireAction can only be used for PS object model serialization. Workloads must implement OnExecute.");
	}
}
