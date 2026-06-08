using System;
using System.Collections.Generic;

namespace Microsoft.Office.CompliancePolicy.PolicyEvaluation;

public class GenerateAlertAction : NotifyActionBase
{
	private static readonly Version minVersion = new Version("1.00.0005.000");

	public override string Name => "GenerateAlert";

	public override Version MinimumVersion => minVersion;

	public GenerateAlertAction(List<Argument> arguments, string externalName)
		: base(arguments, externalName)
	{
		Initialize(base.Arguments);
	}

	protected internal GenerateAlertAction(ActionData actionData, CreationContext creationContext)
		: base(actionData, creationContext)
	{
		Initialize(base.Arguments);
	}

	public static GenerateAlertAction Create(ActionData actionData, CreationContext creationContext)
	{
		return new GenerateAlertAction(actionData, creationContext);
	}

	protected override ExecutionControl OnExecute(PolicyEvaluationContext context)
	{
		return ExecutionControl.Execute;
	}

	private void Initialize(IList<Argument> arguments)
	{
		if (arguments == null || arguments.Count < 1)
		{
			throw new CompliancePolicyValidationException("Argument list has wrong parameter number - action '{0}'", Name);
		}
		List<string> list = (List<string>)arguments[0].GetValue(null);
		if (list == null || list.Count == 0)
		{
			throw new CompliancePolicyValidationException("'Recipient list' must not be empty - action '{0}'", Name);
		}
	}
}
