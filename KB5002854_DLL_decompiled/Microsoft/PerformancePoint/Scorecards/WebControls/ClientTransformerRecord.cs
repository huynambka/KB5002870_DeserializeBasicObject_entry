using System;

namespace Microsoft.PerformancePoint.Scorecards.WebControls;

public sealed class ClientTransformerRecord
{
	private string _id;

	private string _assemblyQualifiedName;

	private string _configuration;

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

	public string Configuration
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

	public ClientTransformerRecord(IClientConnectableTransformer transformer)
	{
		if (transformer == null)
		{
			throw new ArgumentNullException("transformer");
		}
		_id = transformer.ID;
		_assemblyQualifiedName = transformer.AssemblyQualifiedName;
		_configuration = transformer.SaveConfiguration();
	}

	public ClientTransformerRecord()
	{
	}

	public void Validate()
	{
		if (string.IsNullOrEmpty(_id) || string.IsNullOrEmpty(_configuration) || string.IsNullOrEmpty(AssemblyQualifiedName))
		{
			throw AjaxRenderExceptionCreator.InvalidClientTransformerRecord();
		}
	}
}
