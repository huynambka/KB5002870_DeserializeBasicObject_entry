using System.Web.UI.WebControls.WebParts;
using Microsoft.PerformancePoint.Scorecards.ServerCommon;

namespace Microsoft.PerformancePoint.Scorecards.WebControls;

public interface IClientConnection
{
	ClientConnectionRecord Record { get; }

	bool IsConsumerClientConnectable { get; }

	IClientConnectable Consumer { get; }

	ConsumerConnectionPoint ConsumerConnectionPoint { get; }

	string ConsumerConnectionPointID { get; }

	string ConsumerID { get; }

	IClientConnectable Provider { get; }

	ProviderConnectionPoint ProviderConnectionPoint { get; }

	string ProviderConnectionPointID { get; }

	string ProviderID { get; }

	string ProviderParameterName { get; }

	IClientConnectableTransformer Transformer { get; }
}
