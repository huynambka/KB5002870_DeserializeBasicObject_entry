using System;
using System.Web.UI.WebControls.WebParts;
using Microsoft.PerformancePoint.Scorecards.ServerCommon;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.PerformancePoint.Scorecards.WebControls;

[CLSCompliant(false)]
public class ClientConnection : IClientConnection
{
	private SPWebPartConnection _webPartConnection;

	private string _providerParameterName;

	public bool IsConsumerClientConnectable
	{
		get
		{
			if (_webPartConnection.Consumer is IClientConnectable)
			{
				return _webPartConnection.ConsumerConnectionPointID == "BIDataProvider";
			}
			return false;
		}
	}

	public ClientConnectionRecord Record
	{
		get
		{
			if (!(_webPartConnection.Transformer is IClientConnectableTransformer clientConnectableTransformer))
			{
				throw WebPartException.MissingClientConnectableTransformer(_webPartConnection.Provider.DisplayTitle, _webPartConnection.Consumer.DisplayTitle);
			}
			return new ClientConnectionRecord(_webPartConnection.ProviderID, _providerParameterName, _webPartConnection.ConsumerID, _webPartConnection.ProviderConnectionPointID, _webPartConnection.ConsumerConnectionPointID, clientConnectableTransformer.ID);
		}
	}

	public IClientConnectable Consumer
	{
		get
		{
			WebPart consumer = _webPartConnection.Consumer;
			return (IClientConnectable)(object)((consumer is IClientConnectable) ? consumer : null);
		}
	}

	public ConsumerConnectionPoint ConsumerConnectionPoint => _webPartConnection.ConsumerConnectionPoint;

	public string ConsumerConnectionPointID => _webPartConnection.ConsumerConnectionPointID;

	public string ConsumerID => _webPartConnection.ConsumerID;

	public IClientConnectable Provider
	{
		get
		{
			WebPart provider = _webPartConnection.Provider;
			return (IClientConnectable)(object)((provider is IClientConnectable) ? provider : null);
		}
	}

	public ProviderConnectionPoint ProviderConnectionPoint => _webPartConnection.ProviderConnectionPoint;

	public string ProviderConnectionPointID => _webPartConnection.ProviderConnectionPointID;

	public string ProviderID => _webPartConnection.ProviderID;

	public string ProviderParameterName => _providerParameterName;

	public IClientConnectableTransformer Transformer
	{
		get
		{
			IClientConnectableTransformer clientConnectableTransformer = null;
			if (_webPartConnection.Transformer != null)
			{
				clientConnectableTransformer = _webPartConnection.Transformer as IClientConnectableTransformer;
			}
			if (clientConnectableTransformer == null)
			{
				throw WebPartException.MissingClientConnectableTransformer(_webPartConnection.Provider.DisplayTitle, _webPartConnection.Consumer.DisplayTitle);
			}
			return clientConnectableTransformer;
		}
	}

	public ClientConnection(SPWebPartConnection webPartConnection, string providerParameterName)
	{
		_webPartConnection = webPartConnection;
		_providerParameterName = providerParameterName;
	}
}
