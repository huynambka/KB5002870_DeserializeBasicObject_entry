using System;
using System.Collections.Generic;
using Microsoft.Office.CompliancePolicy.PolicyEvaluation;

namespace Microsoft.Office.CompliancePolicy.SharePoint;

public sealed class SPBlockSharingGenerateIncidentReportAction : SPGenerateIncidentReportAction
{
	private static readonly Guid DlpSPBlockSharingGIRKillSwitch = new Guid("fc4b43ab-6d50-4575-9a90-ecd5f9d41911");

	private static readonly Version minVersion = new Version("1.00.0006.000");

	public override string Name => "SPSharingGenerateIncidentReport";

	public override Version MinimumVersion => minVersion;

	public SPBlockSharingGenerateIncidentReportAction(List<Argument> arguments, string externalName)
		: base(arguments, externalName)
	{
	}

	public SPBlockSharingGenerateIncidentReportAction(ActionData actionData, CreationContext creationContext)
		: base(actionData, creationContext)
	{
	}

	public new static Microsoft.Office.CompliancePolicy.PolicyEvaluation.Action Create(ActionData actionData, CreationContext creationContext)
	{
		if (SPPolicyParserFactory.IsUndoAction("SPSharingGenerateIncidentReport", actionData.Arguments))
		{
			return new SPUndoNoOpAction("SPSharingGenerateIncidentReport");
		}
		return new SPBlockSharingGenerateIncidentReportAction(actionData, creationContext);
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
