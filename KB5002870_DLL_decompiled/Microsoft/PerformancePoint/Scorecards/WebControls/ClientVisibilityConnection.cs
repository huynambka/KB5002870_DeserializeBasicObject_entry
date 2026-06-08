using System;
using System.Collections.Generic;
using Microsoft.PerformancePoint.Scorecards.ServerCommon;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.PerformancePoint.Scorecards.WebControls;

public sealed class ClientVisibilityConnection
{
	private SPWebPartConnection _connection;

	private string _providerParameterName;

	private IBIVisibilityTransformer _transformer;

	public string ProviderId => _connection.ProviderID;

	public string ProviderParameterName => _providerParameterName;

	public string ConsumerId => _connection.ConsumerID;

	public bool IsClientConnectable => _connection.Consumer is IClientConnectable;

	public bool IsDefaultVisibility => _transformer.IsDefaultVisibility;

	public List<string> VisibilitySelections => _transformer.VisibilitySelections;

	public bool IsConsumerVisible => _transformer.IsVisible;

	[CLSCompliant(false)]
	public ClientVisibilityConnection(SPWebPartConnection webPartConnection, string providerParameterName)
	{
		if (webPartConnection == null)
		{
			throw new ArgumentNullException("webPartConnection");
		}
		_connection = webPartConnection;
		_providerParameterName = providerParameterName;
		_transformer = _connection.Transformer as IBIVisibilityTransformer;
		if (_transformer == null)
		{
			throw WebPartException.MissingVisibilityConnectionTransformer(webPartConnection.Provider.DisplayTitle, providerParameterName);
		}
	}
}
