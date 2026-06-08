using System.Collections.Generic;
using Microsoft.PerformancePoint.Scorecards.Common;

namespace Microsoft.PerformancePoint.Scorecards.WebControls;

public class ClientConsumerRecord
{
	private string _id;

	private string _clientId;

	private object _configuration;

	private string _assemblyQualifiedName;

	private string _consumerInputs;

	private XmlSerializableDictionary<string, string> _viewState;

	private XmlSerializableDictionary<string, List<string>> _providerSelections;

	private List<string> _inUseProviderParameterNames;

	private string _width;

	private string _height;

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

	public XmlSerializableDictionary<string, List<string>> ProviderSelections
	{
		get
		{
			return _providerSelections;
		}
		set
		{
			_providerSelections = value;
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

	public string Width
	{
		get
		{
			return _width;
		}
		set
		{
			_width = value;
		}
	}

	public string Height
	{
		get
		{
			return _height;
		}
		set
		{
			_height = value;
		}
	}

	public void Validate()
	{
		if (string.IsNullOrEmpty(_id) || string.IsNullOrEmpty(_clientId) || _configuration == null || string.IsNullOrEmpty(_assemblyQualifiedName) || _consumerInputs == null || _width == null || _height == null)
		{
			throw AjaxRenderExceptionCreator.InvalidClientConsumerRecord();
		}
		if (_viewState == null)
		{
			_viewState = new XmlSerializableDictionary<string, string>();
		}
		if (_providerSelections == null)
		{
			_providerSelections = new XmlSerializableDictionary<string, List<string>>();
		}
		if (_inUseProviderParameterNames == null)
		{
			_inUseProviderParameterNames = new List<string>();
		}
	}
}
