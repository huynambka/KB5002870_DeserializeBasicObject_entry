using System.Collections.Generic;
using Microsoft.Office.CompliancePolicy.PolicyEvaluation;

namespace Microsoft.Office.CompliancePolicy.SharePoint;

internal class SPGenerateAlertAction : GenerateAlertAction
{
	public SPGenerateAlertAction(List<Argument> arguments, string externalName)
		: base(arguments, externalName)
	{
	}

	public SPGenerateAlertAction(ActionData actionData, CreationContext creationContext)
		: base(actionData, creationContext)
	{
	}

	public new static Action Create(ActionData actionData, CreationContext creationContext)
	{
		if (SPPolicyParserFactory.IsUndoAction("GenerateAlert", actionData.Arguments))
		{
			return new SPUndoNoOpAction("GenerateAlert");
		}
		return new SPGenerateAlertAction(actionData, creationContext);
	}
}
