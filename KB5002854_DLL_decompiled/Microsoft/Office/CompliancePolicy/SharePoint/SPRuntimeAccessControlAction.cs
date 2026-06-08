using System;
using System.Collections.Generic;
using Microsoft.Office.CompliancePolicy.PolicyEvaluation;
using Microsoft.SharePoint.Internal;

namespace Microsoft.Office.CompliancePolicy.SharePoint;

public sealed class SPRuntimeAccessControlAction : Microsoft.Office.CompliancePolicy.PolicyEvaluation.Action
{
	private static readonly Guid DlpSPRuntimeActionKillSwitch = new Guid("fc0fe9d0-676b-4786-bbf6-048db4c38577");

	private static readonly Version minVersion = new Version("1.00.0006.000");

	public override bool IsUnExecutable => true;

	public override Version MinimumVersion => minVersion;

	public override string Name => "SPAccessTimeControl";

	public SPRuntimeAccessControlAction(List<Argument> arguments, string externalName)
		: base(arguments, externalName)
	{
	}

	private SPRuntimeAccessControlAction(ActionData actionData, CreationContext creationContext)
		: base(actionData, creationContext)
	{
	}

	public static SPRuntimeAccessControlAction Create(ActionData actionData, CreationContext creationContext)
	{
		return new SPRuntimeAccessControlAction(actionData, creationContext);
	}

	protected override ExecutionControl OnExecute(PolicyEvaluationContext context)
	{
		if (SPKillSwitch.IsActivated(DlpSPRuntimeActionKillSwitch, "03/09/2017", "SPDLP"))
		{
			return ExecutionControl.SkipAll;
		}
		if (!SetAccessPolicy(context, setPolicyBits: true))
		{
			return ExecutionControl.SkipThis;
		}
		return ExecutionControl.Execute;
	}

	protected override ExecutionControl OnUnExecute(PolicyEvaluationContext context)
	{
		if (SPKillSwitch.IsActivated(DlpSPRuntimeActionKillSwitch, "03/09/2017", "SPDLP"))
		{
			return ExecutionControl.SkipAll;
		}
		if (!SetAccessPolicy(context, setPolicyBits: false))
		{
			return ExecutionControl.SkipThis;
		}
		return ExecutionControl.Execute;
	}

	internal bool SetAccessPolicy(PolicyEvaluationContext context, bool setPolicyBits)
	{
		return false;
	}
}
