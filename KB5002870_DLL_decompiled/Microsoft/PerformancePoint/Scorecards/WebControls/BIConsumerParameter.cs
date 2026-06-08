using System;

namespace Microsoft.PerformancePoint.Scorecards.WebControls;

public class BIConsumerParameter
{
	private readonly bool _acceptsMultipleValues;

	private readonly string _name;

	private readonly Type _type;

	public bool AcceptsMultipleValues => _acceptsMultipleValues;

	public string Name => _name;

	public Type Type => _type;

	public BIConsumerParameter(string name, bool acceptsMultipleValues, Type type)
	{
		_name = name;
		_acceptsMultipleValues = acceptsMultipleValues;
		_type = type;
	}
}
