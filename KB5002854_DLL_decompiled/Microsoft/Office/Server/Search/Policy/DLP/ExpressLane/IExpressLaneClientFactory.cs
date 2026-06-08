using Microsoft.Office.Compliance.Policy.DLP.XPL.Client;

namespace Microsoft.Office.Server.Search.Policy.DLP.ExpressLane;

public interface IExpressLaneClientFactory
{
	IDLPExpressLaneClient ExpressLaneClientInstance { get; }

	IClientFASTConfigurationService ConfigurationInstance { get; }

	IClientLoggingService LoggingInstance { get; }
}
