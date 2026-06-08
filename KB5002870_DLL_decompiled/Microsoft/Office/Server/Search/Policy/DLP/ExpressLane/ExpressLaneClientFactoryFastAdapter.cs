using System;
using Microsoft.Office.Compliance.Policy.DLP.XPL.Client;

namespace Microsoft.Office.Server.Search.Policy.DLP.ExpressLane;

public class ExpressLaneClientFactoryFastAdapter : IExpressLaneClientFactory
{
	private static Lazy<IClientLoggingService> LoggingInstanceLazy = new Lazy<IClientLoggingService>(() => new DLPExpressLaneLoggingImpl());

	private static Lazy<IClientFASTConfigurationService> ConfigurationInstanceLazy = new Lazy<IClientFASTConfigurationService>(() => new DLPExpressLaneConfigurationImpl());

	private static Lazy<IDLPExpressLaneClient> DlpExpressLaneClientInstanceLazy = new Lazy<IDLPExpressLaneClient>(delegate
	{
		IDiscoveryService discoveryService = new LocalDiscoveryService(LoggingInstanceLazy.Value);
		IFrontEndService frontEndService = new WebFrontEndService(ConfigurationInstanceLazy.Value, LoggingInstanceLazy.Value);
		return new DLPExpressLaneClient(ConfigurationInstanceLazy.Value, LoggingInstanceLazy.Value, frontEndService, discoveryService, sendDataInBatch: true);
	});

	public IDLPExpressLaneClient ExpressLaneClientInstance => DlpExpressLaneClientInstanceLazy.Value;

	public IClientFASTConfigurationService ConfigurationInstance => ConfigurationInstanceLazy.Value;

	public IClientLoggingService LoggingInstance => LoggingInstanceLazy.Value;
}
