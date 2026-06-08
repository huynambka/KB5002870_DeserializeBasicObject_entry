namespace Microsoft.OData.Edm;

internal class PassThroughPrimitiveValueConverter : IPrimitiveValueConverter
{
	internal static readonly IPrimitiveValueConverter Instance = new PassThroughPrimitiveValueConverter();

	private PassThroughPrimitiveValueConverter()
	{
	}

	public object ConvertToUnderlyingType(object value)
	{
		return value;
	}

	public object ConvertFromUnderlyingType(object value)
	{
		return value;
	}
}
