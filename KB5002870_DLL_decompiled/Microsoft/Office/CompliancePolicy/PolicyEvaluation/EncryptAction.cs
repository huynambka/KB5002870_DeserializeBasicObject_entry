using System;
using System.Collections.Generic;

namespace Microsoft.Office.CompliancePolicy.PolicyEvaluation;

public class EncryptAction : Action
{
	public const int DefaultDocumentAccessExpireDays = -1;

	public const int DefaultLicenseCacheExpireDays = -1;

	private const int MinDocumentAccessExpireDays = 1;

	private const int MinLicenseCacheExpireDays = 0;

	private static readonly Version minVersion = new Version("1.00.0004.000");

	public Guid TemplateId { get; private set; }

	public EncryptRmsPermissions Permissions { get; private set; }

	public int DocumentAccessExpireDays { get; private set; }

	public int LicenseCacheExpireDays { get; private set; }

	public string PolicyName { get; private set; }

	public string PolicyDescription { get; private set; }

	public Guid AdditionalGroup { get; private set; }

	public override string Name => "Encrypt";

	public override Version MinimumVersion => minVersion;

	protected internal EncryptAction(List<Argument> arguments, string externalName)
		: base(arguments, externalName)
	{
		InitializeEncryptSetting(arguments);
	}

	protected internal EncryptAction(ActionData actionData, CreationContext creationContext)
		: base(actionData, creationContext)
	{
		InitializeEncryptSetting(base.Arguments);
	}

	public static EncryptAction Create(ActionData actionData, CreationContext creationContext)
	{
		return new EncryptAction(actionData, creationContext);
	}

	public override void ValidateArguments(List<Argument> inputArguments)
	{
		if (inputArguments == null || inputArguments.Count < 7)
		{
			throw new CompliancePolicyValidationException("Argument list is empty or have wrong number of parameters - action '{0}'", Name);
		}
		Argument argument = inputArguments[0];
		if (argument == null || argument.Type != typeof(string) || !Guid.TryParse((string)argument.GetValue(null), out var result))
		{
			throw new CompliancePolicyValidationException("Encypt action has invalid argument for Template Id - action '{0}'", Name);
		}
		if (result == Guid.Empty)
		{
			argument = inputArguments[1];
			if (argument == null || !Enum.TryParse<EncryptRmsPermissions>((string)argument.GetValue(null), ignoreCase: true, out var _))
			{
				throw new CompliancePolicyValidationException("Encypt action has invalid argument for Permissions - action '{0}'", Name);
			}
			argument = inputArguments[2];
			if (argument == null || argument.Type != typeof(string) || !int.TryParse((string)argument.GetValue(null), out var result3) || (result3 != -1 && result3 < 1))
			{
				throw new CompliancePolicyValidationException("Encypt action has invalid argument for DocumentAccessExpireDays - action '{0}'", Name);
			}
			argument = inputArguments[3];
			if (argument == null || argument.Type != typeof(string) || !int.TryParse((string)argument.GetValue(null), out result3) || (result3 != -1 && result3 < 0))
			{
				throw new CompliancePolicyValidationException("Encypt action has invalid argument for DocumentAccessExpireDays - action '{0}'", Name);
			}
			argument = inputArguments[4];
			if (argument == null || argument.Type != typeof(string) || string.IsNullOrWhiteSpace((string)argument.GetValue(null)))
			{
				throw new CompliancePolicyValidationException("Encypt action has invalid argument for PolicyName - action '{0}'", Name);
			}
			argument = inputArguments[5];
			if (argument == null || argument.Type != typeof(string) || string.IsNullOrWhiteSpace((string)argument.GetValue(null)))
			{
				throw new CompliancePolicyValidationException("Encypt action has invalid argument for PolicyDescription - action '{0}'", Name);
			}
			argument = inputArguments[6];
			if (argument == null || argument.Type != typeof(string) || !Guid.TryParse((string)argument.GetValue(null), out result))
			{
				throw new CompliancePolicyValidationException("Encypt action has invalid argument for AdditionalGroup - action '{0}'", Name);
			}
		}
		else if (inputArguments.Contains(null))
		{
			throw new CompliancePolicyValidationException("Encypt action's inputarguments contain null element - action '{0}'", Name);
		}
	}

	internal void InitializeEncryptSetting(IList<Argument> encryptArguments)
	{
		TemplateId = Guid.Parse((string)encryptArguments[0].GetValue(null));
		if (TemplateId == Guid.Empty)
		{
			Permissions = (EncryptRmsPermissions)Enum.Parse(typeof(EncryptRmsPermissions), (string)encryptArguments[1].GetValue(null), ignoreCase: true);
			string s = encryptArguments[2].GetValue(null) as string;
			DocumentAccessExpireDays = int.Parse(s);
			s = encryptArguments[3].GetValue(null) as string;
			LicenseCacheExpireDays = int.Parse(s);
			PolicyName = encryptArguments[4].GetValue(null) as string;
			PolicyDescription = encryptArguments[5].GetValue(null) as string;
			s = encryptArguments[6].GetValue(null) as string;
			AdditionalGroup = Guid.Parse(s);
		}
	}

	protected override ExecutionControl OnExecute(PolicyEvaluationContext context)
	{
		throw new NotImplementedException("The EncryptAction can only be used for PS object model serialization. Workloads must implement OnExecute.");
	}
}
