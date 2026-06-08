using System.Collections.Generic;

namespace Microsoft.PerformancePoint.Scorecards.ServerCommon;

public sealed class ClientWebPartRecord
{
	private string _id;

	private string _clientId;

	private object _configuration;

	private bool _hidden;

	private string _assemblyQualifiedName;

	private string _consumerInputs;

	private Dictionary<string, string> _viewState;

	private List<string> _inUseProviderParameterNames;

	private bool _isProviderSelectionsViewState;

	private string _visibilityParameterName;

	public string Id
	{
		get
		{
			return _id;
		}
		set
		{
			_id = value;
		}
	}

	public string ClientId
	{
		get
		{
			return _clientId;
		}
		set
		{
			_clientId = value;
		}
	}

	public object Configuration
	{
		get
		{
			return _configuration;
		}
		set
		{
			_configuration = value;
		}
	}

	public string AssemblyQualifiedName
	{
		get
		{
			return _assemblyQualifiedName;
		}
		set
		{
			_assemblyQualifiedName = value;
		}
	}

	public bool Hidden
	{
		get
		{
			return _hidden;
		}
		set
		{
			_hidden = value;
		}
	}

	public string ConsumerInputs
	{
		get
		{
			return _consumerInputs;
		}
		set
		{
			_consumerInputs = value;
		}
	}

	public Dictionary<string, string> ViewState
	{
		get
		{
			return _viewState;
		}
		set
		{
			_viewState = value;
		}
	}

	public bool IsProviderSelectionsViewState
	{
		get
		{
			return _isProviderSelectionsViewState;
		}
		set
		{
			_isProviderSelectionsViewState = value;
		}
	}

	public List<string> InUseProviderParameterNames
	{
		get
		{
			return _inUseProviderParameterNames;
		}
		set
		{
			_inUseProviderParameterNames = value;
		}
	}

	public string VisibilityParameterName
	{
		get
		{
			return _visibilityParameterName;
		}
		set
		{
			_visibilityParameterName = value;
		}
	}

	public ClientWebPartRecord()
	{
	}

	public ClientWebPartRecord(Dictionary<string, string> viewState, List<string> inUseProviderParameterNames)
	{
		_viewState = viewState;
		_inUseProviderParameterNames = inUseProviderParameterNames;
	}

	public ClientWebPartRecord(IClientConnectable connectable)
	{
		_id = connectable.ID;
		_clientId = connectable.ClientID;
		_configuration = connectable.SaveConfiguration();
		_assemblyQualifiedName = connectable.AssemblyQualifiedName;
		_hidden = connectable.Hidden;
		_consumerInputs = connectable.SerializeLegacyFilterSelectionsToJson();
		_viewState = connectable.SaveClientViewState();
		_inUseProviderParameterNames = connectable.InUseProviderParameterNames;
		_isProviderSelectionsViewState = connectable.IsProviderSelectionsViewState;
		_visibilityParameterName = connectable.VisibilityParameterName;
	}

	public override bool Equals(object other)
	{
		if (!(other is ClientWebPartRecord clientWebPartRecord))
		{
			return false;
		}
		if (_clientId != clientWebPartRecord._clientId || _id != clientWebPartRecord._id || _assemblyQualifiedName != clientWebPartRecord.AssemblyQualifiedName)
		{
			return false;
		}
		return true;
	}

	public override int GetHashCode()
	{
		return string.Concat(_id, _clientId, _configuration, _assemblyQualifiedName).GetHashCode();
	}

	public void Validate()
	{
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		if (_id == null || _id.Length <= 0 || _clientId == null || _clientId.Length <= 0 || _assemblyQualifiedName == null || _assemblyQualifiedName.Length <= 0 || _configuration == null || _consumerInputs == null || _viewState == null || _inUseProviderParameterNames == null)
		{
			throw new BpmRenderingException(ServerCommonResources.GetString("Ajax_InvalidClientWebPartRecord"), (ErrorCode)21200);
		}
	}
}
