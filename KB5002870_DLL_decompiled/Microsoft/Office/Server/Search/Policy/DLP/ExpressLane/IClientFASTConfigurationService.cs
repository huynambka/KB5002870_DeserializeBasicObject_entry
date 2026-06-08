using Microsoft.Office.Compliance.Policy.DLP.XPL.Client;

namespace Microsoft.Office.Server.Search.Policy.DLP.ExpressLane;

public interface IClientFASTConfigurationService : IClientConfigurationService
{
	int ProcessTimeSpanInSeconds { get; }
}
