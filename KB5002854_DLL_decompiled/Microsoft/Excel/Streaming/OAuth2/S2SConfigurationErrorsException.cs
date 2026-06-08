using System;
using System.Configuration;
using Microsoft.AnalysisServices.Streaming;

namespace Microsoft.Excel.Streaming.OAuth2;

[Serializable]
public class S2SConfigurationErrorsException : ConfigurationErrorsException
{
	public S2SConfigurationErrorsException(string message)
		: base(message)
	{
		ServerPool.Diagnostics.LogInformationWithoutPII("Streaming::S2SConfigurationErrorsException Ctor");
	}
}
