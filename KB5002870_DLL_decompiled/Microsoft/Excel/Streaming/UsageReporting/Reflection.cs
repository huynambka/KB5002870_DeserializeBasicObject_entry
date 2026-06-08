using System.Net;
using Microsoft.AnalysisServices.Streaming;
using Microsoft.Excel.Streaming.OAuth2;

namespace Microsoft.Excel.Streaming.UsageReporting;

internal static class Reflection
{
	internal static ICredentials GetCredentialsUsingReflection(string certificateFriendlyName)
	{
		ServerPool.Diagnostics.LogInformationWithoutPII("Streaming::Reflection GetCredentialsUsingReflection()");
		return new OAuth2BearerCredentials(new UsageClientProperties(certificateFriendlyName));
	}
}
