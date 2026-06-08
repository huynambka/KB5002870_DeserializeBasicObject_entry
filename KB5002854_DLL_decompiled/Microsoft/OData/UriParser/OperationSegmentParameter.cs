namespace Microsoft.OData.UriParser;

public sealed class OperationSegmentParameter
{
	public string Name { get; private set; }

	public object Value { get; private set; }

	public OperationSegmentParameter(string name, object value)
	{
		ExceptionUtils.CheckArgumentStringNotNullOrEmpty(name, "name");
		Name = name;
		Value = value;
	}
}
