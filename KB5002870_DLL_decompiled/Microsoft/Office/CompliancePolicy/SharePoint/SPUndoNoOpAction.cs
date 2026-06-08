using System;
using System.Collections.Generic;
using Microsoft.Office.CompliancePolicy.PolicyEvaluation;

namespace Microsoft.Office.CompliancePolicy.SharePoint;

public class SPUndoNoOpAction : Microsoft.Office.CompliancePolicy.PolicyEvaluation.Action
{
	private string actionName = "UndoNoOpAction";

	public override string Name => actionName;

	public override bool IsUnExecutable => false;

	public SPUndoNoOpAction(string actionName)
		: base(new List<Argument>(0), string.Empty)
	{
		this.actionName = actionName;
	}

	public SPUndoNoOpAction(ActionData actionData, CreationContext creationContext)
		: base(actionData, creationContext)
	{
	}

	public static SPUndoNoOpAction Create(ActionData actionData, CreationContext creationContext)
	{
		return new SPUndoNoOpAction(actionData.Name);
	}

	protected override ExecutionControl OnExecute(PolicyEvaluationContext context)
	{
		throw new NotImplementedException("The " + Name + " action can only be used for SP actions unexecution control flow.");
	}
}
