using System;
using System.Collections.Generic;

namespace Microsoft.Office.CompliancePolicy.PolicyEvaluation;

public class BlockAccessAction : Action
{
	private static readonly Version minVersion = new Version("1.00.0002.000");

	public override string Name => "BlockAccess";

	public override Version MinimumVersion => minVersion;

	protected internal BlockAccessAction(List<Argument> arguments, string externalName)
		: base(arguments, externalName)
	{
	}

	protected internal BlockAccessAction(ActionData actionData, CreationContext creationContext)
		: base(actionData, creationContext)
	{
	}

	public static BlockAccessAction Create(ActionData actionData, CreationContext creationContext)
	{
		return new BlockAccessAction(actionData, creationContext);
	}

	protected override ExecutionControl OnExecute(PolicyEvaluationContext context)
	{
		throw new NotImplementedException("The BlockAccessAction can only be used for PS object model serialization. Workloads must implement OnExecute.");
	}
}
