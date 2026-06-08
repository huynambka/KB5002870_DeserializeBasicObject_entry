using System;
using System.Collections.Generic;
using System.Linq;

namespace Microsoft.Office.CompliancePolicy.PolicyEvaluation;

public class ApplyTagAction : Action
{
	private static readonly Version minVersion = new Version("1.00.0005.000");

	private static readonly Type[] argumentTypes = new Type[3]
	{
		typeof(string),
		typeof(string),
		typeof(string)
	};

	public override string Name => "ApplyTag";

	public override Version MinimumVersion => minVersion;

	public Guid ComplianceTagId { get; private set; }

	public string TagName { get; private set; }

	public RetentionComplianceAction TagRetentionComplianceAction { get; private set; }

	public override Type[] ArgumentsType => argumentTypes;

	public ApplyTagAction(List<Argument> arguments, string externalName)
		: base(arguments, externalName)
	{
		Initialize(arguments);
	}

	public ApplyTagAction(ActionData actionData, CreationContext creationContext)
		: base(actionData, creationContext)
	{
		Initialize(base.Arguments);
	}

	public static ApplyTagAction Create(ActionData actionData, CreationContext creationContext)
	{
		return new ApplyTagAction(actionData, creationContext);
	}

	public override void ValidateArguments(List<Argument> inputArguments)
	{
		if (inputArguments == null)
		{
			throw new CompliancePolicyValidationException("Argument list is null - action '{0}'", Name);
		}
		if (inputArguments.Count == ArgumentsType.Count())
		{
			if (!ArgumentsType.SequenceEqual(inputArguments.Select((Argument x) => x.Type)))
			{
				throw new CompliancePolicyValidationException("Argument list mismatches - action '{0}'", Name);
			}
			return;
		}
		if (inputArguments.Count == ArgumentsType.Count() - 1)
		{
			if (ArgumentsType.First() != inputArguments.First().Type)
			{
				throw new CompliancePolicyValidationException("Argument list mismatches - action '{0}'", Name);
			}
			return;
		}
		throw new CompliancePolicyValidationException("Argument list mismatches - action '{0}'", Name);
	}

	protected override ExecutionControl OnExecute(PolicyEvaluationContext context)
	{
		throw new NotImplementedException();
	}

	private void Initialize(IList<Argument> arguments)
	{
		if (arguments == null)
		{
			throw new CompliancePolicyValidationException("Argument list is null");
		}
		if (arguments.Count == 0 || arguments[0].Type != typeof(string))
		{
			throw new CompliancePolicyValidationException("Argument list is not valid");
		}
		ComplianceTagId = (Guid.TryParse(arguments[0].GetValue(null).ToString(), out var result) ? result : Guid.Empty);
		TagName = arguments[1].GetValue(null).ToString();
		RetentionComplianceAction result2 = RetentionComplianceAction.None;
		if (!string.IsNullOrWhiteSpace(arguments[2].GetValue(null).ToString()) && !Enum.TryParse<RetentionComplianceAction>(arguments[2].GetValue(null).ToString(), out result2))
		{
			throw new CompliancePolicyValidationException($"retentionComplianceAction is not formated correctly: {arguments[2].GetValue(null).ToString()}");
		}
		TagRetentionComplianceAction = result2;
	}
}
