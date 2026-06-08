using Microsoft.PerformancePoint.Scorecards.Common;

namespace Microsoft.PerformancePoint.Scorecards.WebControls;

public class ClientProviderRecord
{
	private string _id;

	private string _clientId;

	private object _configuration;

	private string _assemblyQualifiedName;

	private string _consumerInputs;

	private XmlSerializableDictionary<string, string> _viewState;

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

	public XmlSerializableDictionary<string, string> ViewState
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

	public void Validate()
	{
		if (string.IsNullOrEmpty(_id) || string.IsNullOrEmpty(_clientId) || _configuration == null || string.IsNullOrEmpty(AssemblyQualifiedName) || _consumerInputs == null || _viewState == null)
		{
			throw AjaxRenderExceptionCreator.InvalidClientProviderRecord();
		}
	}
}
