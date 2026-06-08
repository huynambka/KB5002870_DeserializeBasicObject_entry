using System;
using Microsoft.Office.InfoPath.Server.Converter;

namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

[Serializable]
internal class NonAdminConversionContext : ConversionContext
{
	private bool _deployInPartialTrust;

	internal override bool DeployInPartialTrust => _deployInPartialTrust;

	internal NonAdminConversionContext()
		: base(ConversionMode.Conversion)
	{
	}

	internal override void OnPostConversion(Solution solution)
	{
		base.OnPostConversion(solution);
		if (DeployInPartialTrust)
		{
			ConversionContext.CheckForPTCConversion(solution, base.ConverterLog);
		}
	}

	internal override void OnAfterSolutionInformationParse(SolutionInformation information)
	{
		base.OnAfterSolutionInformationParse(information);
		if (information.ClrVersion != ClrVersion.None && information.RequestedSecurityLevel != SecurityLevel.Domain)
		{
			base.ConverterLog.Add(ConverterLogId.ConverterBusinessLogicNotSupported, ConverterLogLocation.NoInformation());
		}
		else if (information.RequestedSecurityLevel == SecurityLevel.FullTrust)
		{
			base.ConverterLog.Add(ConverterLogId.ConverterFullTrustNotSupported, ConverterLogLocation.NoInformation());
		}
		else if (information.IsMobileEnabled)
		{
			base.ConverterLog.Add(ConverterLogId.ConverterMobileNotSupported, ConverterLogLocation.NoInformation());
		}
	}

	internal void SetPartialTrustDeployment()
	{
		_deployInPartialTrust = true;
	}
}
