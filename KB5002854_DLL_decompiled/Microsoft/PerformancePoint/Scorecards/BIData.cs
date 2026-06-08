using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Microsoft.PerformancePoint.Scorecards;

[DataContract]
public class BIData
{
	[DataMember]
	private bool _dataValidated;

	[DataMember]
	private string _consumerParameter;

	[DataMember]
	private string _valuesColumnName;

	[DataMember]
	private string _displayColumnName;

	[DataMember]
	private IList<IDictionary<string, object>> _providerValues = new List<IDictionary<string, object>>();

	public string ConsumerParameter => _consumerParameter;

	public string ValuesColumnName => _valuesColumnName;

	public string DisplayColumnName => _displayColumnName;

	public bool DataValidated => _dataValidated;

	public IList<IDictionary<string, object>> ProviderValues => _providerValues;

	public BIData(string consumerParameter, string valuesColumnName, string displayColumnName, bool dataValidated)
	{
		_consumerParameter = consumerParameter ?? string.Empty;
		_dataValidated = dataValidated;
		_valuesColumnName = valuesColumnName ?? string.Empty;
		_displayColumnName = displayColumnName ?? string.Empty;
	}
}
