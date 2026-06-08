using System.Collections.Generic;
using Microsoft.Office.CompliancePolicy.PolicyEvaluation;

namespace Microsoft.Office.CompliancePolicy.SharePoint;

internal class SPHoldAction : HoldAction
{
	public SPHoldAction(List<Argument> arguments, string externalName)
		: base(arguments, externalName)
	{
	}

	public SPHoldAction(ActionData actionData, CreationContext creationContext)
		: base(actionData, creationContext)
	{
	}

	public new static SPHoldAction Create(ActionData actionData, CreationContext creationContext)
	{
		return new SPHoldAction(actionData, creationContext);
	}
}
