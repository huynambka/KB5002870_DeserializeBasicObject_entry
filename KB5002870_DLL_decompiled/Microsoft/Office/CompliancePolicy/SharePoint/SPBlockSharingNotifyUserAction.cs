using System;
using System.Collections.Generic;
using Microsoft.Office.CompliancePolicy.ComplianceData;
using Microsoft.Office.CompliancePolicy.PolicyEvaluation;

namespace Microsoft.Office.CompliancePolicy.SharePoint;

public sealed class SPBlockSharingNotifyUserAction : SPNotifyUserAction
{
	private static readonly Guid DlpSPBlockSharingNotifyKillSwitch = new Guid("8813b6eb-d2bc-494b-835f-36b1782ef097");

	private static readonly Version minVersion = new Version("1.00.0006.000");

	public override string Name => "SPSharingNotifyUser";

	public override Version MinimumVersion => minVersion;

	public override bool ShouldShowPolicyTip => false;

	public SPBlockSharingNotifyUserAction(List<Argument> arguments, string externalName)
		: base(arguments, externalName)
	{
	}

	public SPBlockSharingNotifyUserAction(ActionData actionData, CreationContext creationContext)
		: base(actionData, creationContext)
	{
	}

	public new static Microsoft.Office.CompliancePolicy.PolicyEvaluation.Action Create(ActionData actionData, CreationContext creationContext)
	{
		if (SPPolicyParserFactory.IsUndoAction("SPSharingNotifyUser", actionData.Arguments))
		{
			return new SPUndoNoOpAction("SPSharingNotifyUser");
		}
		return new SPBlockSharingNotifyUserAction(actionData, creationContext);
	}

	public override bool ShouldApplyToItem(ComplianceItem item)
	{
		return base.ShouldApplyToItem(item);
	}

	protected override ExecutionControl OnExecute(PolicyEvaluationContext context)
	{
		return ExecutionControl.SkipThis;
	}

	protected override ExecutionControl OnUnExecute(PolicyEvaluationContext context)
	{
		return ExecutionControl.SkipThis;
	}
}
