using System.Collections.Generic;
using Microsoft.PerformancePoint.Scorecards.ServerCommon;

namespace Microsoft.PerformancePoint.Scorecards.WebControls;

public sealed class AjaxRenderRequestRecord
{
	private List<ClientConnectionRecord> _connectionRecords;

	private ClientConsumerRecord _consumerRecord;

	private List<ClientParameterRecord> _parameterRecords;

	private List<ClientProviderRecord> _providerRecords;

	private List<ClientTransformerRecord> _transformerRecords;

	public List<ClientConnectionRecord> ConnectionRecords
	{
		get
		{
			return _connectionRecords;
		}
		set
		{
			_connectionRecords = value;
		}
	}

	public ClientConsumerRecord ConsumerRecord
	{
		get
		{
			return _consumerRecord;
		}
		set
		{
			_consumerRecord = value;
		}
	}

	public List<ClientParameterRecord> ParameterRecords
	{
		get
		{
			return _parameterRecords;
		}
		set
		{
			_parameterRecords = value;
		}
	}

	public List<ClientProviderRecord> ProviderRecords
	{
		get
		{
			return _providerRecords;
		}
		set
		{
			_providerRecords = value;
		}
	}

	public List<ClientTransformerRecord> TransformerRecords
	{
		get
		{
			return _transformerRecords;
		}
		set
		{
			_transformerRecords = value;
		}
	}

	public void Validate()
	{
		if (_connectionRecords == null || _consumerRecord == null || _parameterRecords == null || _providerRecords == null || _transformerRecords == null)
		{
			throw AjaxRenderExceptionCreator.InvalidAjaxRenderRequestRecord();
		}
		_connectionRecords.ForEach(delegate(ClientConnectionRecord record)
		{
			record.Validate();
		});
		_consumerRecord.Validate();
		_parameterRecords.ForEach(delegate(ClientParameterRecord record)
		{
			record.Validate();
		});
		_providerRecords.ForEach(delegate(ClientProviderRecord record)
		{
			record.Validate();
		});
		_transformerRecords.ForEach(delegate(ClientTransformerRecord record)
		{
			record.Validate();
		});
	}
}
