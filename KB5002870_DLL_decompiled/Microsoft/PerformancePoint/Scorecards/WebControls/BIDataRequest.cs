using System;

namespace Microsoft.PerformancePoint.Scorecards.WebControls;

public class BIDataRequest
{
	private readonly string _providerParameterName;

	private readonly string _valuesColumnName;

	private readonly string _mappingId;

	private readonly string _queryFormula;

	public string ProviderParameterName => _providerParameterName;

	public string ValuesColumnName => _valuesColumnName;

	public string MappingId => _mappingId;

	public string QueryFormula => _queryFormula;

	public BIDataRequest(TransformProviderConsumerRecord record)
	{
		if (record == null)
		{
			throw new ArgumentNullException("record");
		}
		_providerParameterName = record.ProviderParameterName;
		_valuesColumnName = record.ValuesColumnName;
		_mappingId = record.MappingId;
		_queryFormula = record.ProviderFormula;
	}
}
