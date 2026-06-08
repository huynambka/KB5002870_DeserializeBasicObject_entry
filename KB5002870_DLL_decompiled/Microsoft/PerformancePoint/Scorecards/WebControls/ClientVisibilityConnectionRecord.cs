using System.Collections.Generic;

namespace Microsoft.PerformancePoint.Scorecards.WebControls;

public sealed class ClientVisibilityConnectionRecord
{
	private string _providerId;

	private string _providerParameterName;

	private string _consumerId;

	private bool _isClientConnectable;

	private bool _isDefaultVisibility;

	private List<string> _visibilitySelections;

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

	public bool IsClientConnectable
	{
		get
		{
			return _isClientConnectable;
		}
		set
		{
			_isClientConnectable = value;
		}
	}

	public bool IsDefaultVisibility
	{
		get
		{
			return _isDefaultVisibility;
		}
		set
		{
			_isDefaultVisibility = value;
		}
	}

	public List<string> VisibilitySelections
	{
		get
		{
			return _visibilitySelections;
		}
		set
		{
			_visibilitySelections = value;
		}
	}

	public ClientVisibilityConnectionRecord()
	{
	}

	public ClientVisibilityConnectionRecord(ClientVisibilityConnection connection)
	{
		_providerId = connection.ProviderId;
		_providerParameterName = connection.ProviderParameterName;
		_consumerId = connection.ConsumerId;
		_isClientConnectable = connection.IsClientConnectable;
		_isDefaultVisibility = connection.IsDefaultVisibility;
		_visibilitySelections = connection.VisibilitySelections;
	}
}
