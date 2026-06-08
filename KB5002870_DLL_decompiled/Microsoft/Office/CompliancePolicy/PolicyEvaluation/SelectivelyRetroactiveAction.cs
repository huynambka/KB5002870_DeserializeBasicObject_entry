using System;
using System.Collections.Generic;
using Microsoft.Office.CompliancePolicy.ComplianceData;

namespace Microsoft.Office.CompliancePolicy.PolicyEvaluation;

public abstract class SelectivelyRetroactiveAction : Action
{
	public DateTime? RetroactiveCutTime { get; protected set; }

	public int? RuleMajorVersion { get; protected set; }

	public bool ApplyRetroactively => RuleMajorVersion.HasValue;

	protected SelectivelyRetroactiveAction(List<Argument> arguments, string externalName)
		: base(arguments, externalName)
	{
	}

	protected SelectivelyRetroactiveAction(ActionData actionData, CreationContext creationContext)
		: base(actionData, creationContext)
	{
	}

	public virtual bool ShouldApplyToItem(ComplianceItem item)
	{
		if (RetroactiveCutTime.HasValue)
		{
			return RetroactiveCutTime.Value <= item.WhenLastModifiedUtc;
		}
		return false;
	}
}
