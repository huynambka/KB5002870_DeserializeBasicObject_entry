namespace Microsoft.OData.Edm;

public interface IPrimitiveValueConverter
{
	object ConvertToUnderlyingType(object value);

	object ConvertFromUnderlyingType(object value);
}
