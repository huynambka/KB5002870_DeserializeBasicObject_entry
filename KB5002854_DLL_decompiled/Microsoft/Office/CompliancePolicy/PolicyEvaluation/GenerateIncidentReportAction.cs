using System;
using System.Collections.Generic;

namespace Microsoft.Office.CompliancePolicy.PolicyEvaluation;

public class GenerateIncidentReportAction : NotifyActionBase
{
	private static readonly Version minVersion = new Version("1.00.0002.000");

	public override string Name => "GenerateIncidentReport";

	public override Version MinimumVersion => minVersion;

	public GirContentOptions ContentOptions { get; private set; }

	protected internal GenerateIncidentReportAction(List<Argument> arguments, string externalName)
		: base(arguments, externalName)
	{
		Initialize(arguments);
	}

	protected internal GenerateIncidentReportAction(ActionData actionData, CreationContext creationContext)
		: base(actionData, creationContext)
	{
		Initialize(base.Arguments);
	}

	public static GenerateIncidentReportAction Create(ActionData actionData, CreationContext creationContext)
	{
		return new GenerateIncidentReportAction(actionData, creationContext);
	}

	public override bool ShouldExecute(PolicyRule rule)
	{
		if (rule.Enabled == RuleState.Enabled)
		{
			if (rule.Mode != RuleMode.Enforce && rule.Mode != RuleMode.AuditAndNotify)
			{
				return rule.Mode == RuleMode.Audit;
			}
			return true;
		}
		return false;
	}

	private void Initialize(IList<Argument> arguments)
	{
		if (arguments == null || arguments.Count < 3)
		{
			throw new CompliancePolicyValidationException("Argument list has wrong parameter number - action '{0}'", Name);
		}
		if (!(arguments[2] is Value { ParsedValue: not null } value))
		{
			throw new CompliancePolicyValidationException("Argument 'report content' must not be empty - action '{0}'", Name);
		}
		if (!Enum.TryParse<GirContentOptions>(value.RawValues[0], ignoreCase: true, out var result))
		{
			throw new CompliancePolicyValidationException("Argument {0} has the wrong type - action '{1}'", value.RawValues[0], Name);
		}
		ContentOptions = result;
	}
}
