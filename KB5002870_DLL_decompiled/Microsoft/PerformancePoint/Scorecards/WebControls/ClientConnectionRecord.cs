namespace Microsoft.PerformancePoint.Scorecards.WebControls;

public sealed class ClientConnectionRecord
{
	private string _providerId;

	private string _providerParameterName;

	private string _consumerId;

	private string _providerConnectionPointId;

	private string _consumerConnectionPointId;

	private string _transformerId;

	public string ProviderId
	{
		get
		{
			return _providerId;
		}
		set
		{
			_providerId = value;
		}
	}

	public string ProviderParameterName
	{
		get
		{
			return _providerParameterName;
		}
		set
		{
			_providerParameterName = value;
		}
	}

	public string ConsumerId
	{
		get
		{
			return _consumerId;
		}
		set
		{
			_consumerId = value;
		}
	}

	public string ProviderConnectionPointId
	{
		get
		{
			return _providerConnectionPointId;
		}
		set
		{
			_providerConnectionPointId = value;
		}
	}

	public string ConsumerConnectionPointId
	{
		get
		{
			return _consumerConnectionPointId;
		}
		set
		{
			_consumerConnectionPointId = value;
		}
	}

	public string TransformerId
	{
		get
		{
			return _transformerId;
		}
		set
		{
			_transformerId = value;
		}
	}

	public ClientConnectionRecord(string providerId, string providerParameterName, string consumerId, string providerConnectionPointId, string consumerConnectionPointId, string transformerId)
	{
		_providerId = providerId;
		_providerParameterName = providerParameterName;
		_consumerId = consumerId;
		_providerConnectionPointId = providerConnectionPointId;
		_consumerConnectionPointId = consumerConnectionPointId;
		_transformerId = transformerId;
	}

	public ClientConnectionRecord()
	{
	}

	public void Validate()
	{
		if (string.IsNullOrEmpty(_providerId) || _providerParameterName == null || string.IsNullOrEmpty(_consumerId) || string.IsNullOrEmpty(_providerConnectionPointId) || string.IsNullOrEmpty(_consumerConnectionPointId) || _transformerId == null || _providerId == _consumerId || _providerConnectionPointId == _consumerConnectionPointId)
		{
			throw AjaxRenderExceptionCreator.InvalidClientConnectionRecord();
		}
	}
}
