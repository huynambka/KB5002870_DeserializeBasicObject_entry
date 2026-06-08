using System;

namespace Microsoft.PerformancePoint.Scorecards;

[Serializable]
public class TransformProviderConsumerRecord
{
	private string _mappingId;

	private string _consumerParameterName;

	private string _providerParameterDisplayName;

	private string _providerParameterName;

	private string _typeFullName;

	private string _providerFormula;

	private string _valuesColumnName;

	private string _displayColumnName;

	private bool _encodeAsSet;

	public string MappingId
	{
		get
		{
			if (string.IsNullOrEmpty(_mappingId))
			{
				_mappingId = Guid.NewGuid().ToString();
			}
			return _mappingId;
		}
		set
		{
			_mappingId = value;
		}
	}

	public string ConsumerParameterName
	{
		get
		{
			return _consumerParameterName;
		}
		set
		{
			_consumerParameterName = value;
		}
	}

	public string ProviderParameterDisplayName
	{
		get
		{
			return _providerParameterDisplayName;
		}
		set
		{
			_providerParameterDisplayName = value;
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

	public string TypeFullName
	{
		get
		{
			return _typeFullName;
		}
		set
		{
			_typeFullName = value;
		}
	}

	public string ProviderFormula
	{
		get
		{
			return _providerFormula;
		}
		set
		{
			_providerFormula = value;
		}
	}

	public string ValuesColumnName
	{
		get
		{
			return _valuesColumnName;
		}
		set
		{
			_valuesColumnName = value;
		}
	}

	public string DisplayColumnName
	{
		get
		{
			return _displayColumnName;
		}
		set
		{
			_displayColumnName = value;
		}
	}

	public bool EncodeAsSet
	{
		get
		{
			return _encodeAsSet;
		}
		set
		{
			_encodeAsSet = value;
		}
	}

	public TransformProviderConsumerRecord()
	{
	}

	public TransformProviderConsumerRecord(string consumerParameterName, string providerParameterName, string providerParameterDisplayName, string valuesColumnName, string displayColumnName, Type parameterType, string providerFormula)
	{
		_mappingId = Guid.NewGuid().ToString();
		_consumerParameterName = consumerParameterName;
		_providerParameterDisplayName = providerParameterDisplayName;
		_providerParameterName = providerParameterName;
		if (parameterType != null)
		{
			_typeFullName = parameterType.FullName;
		}
		_providerFormula = providerFormula;
		_valuesColumnName = valuesColumnName;
		_displayColumnName = displayColumnName;
		_encodeAsSet = false;
	}

	public bool IsValid()
	{
		if (string.IsNullOrEmpty(_consumerParameterName) || string.IsNullOrEmpty(_displayColumnName) || string.IsNullOrEmpty(_mappingId) || string.IsNullOrEmpty(_providerParameterDisplayName) || string.IsNullOrEmpty(_typeFullName) || string.IsNullOrEmpty(_valuesColumnName))
		{
			return false;
		}
		return true;
	}
}
