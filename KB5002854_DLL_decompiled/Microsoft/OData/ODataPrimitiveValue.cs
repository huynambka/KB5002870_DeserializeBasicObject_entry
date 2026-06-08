using System;
using Microsoft.OData.Metadata;

namespace Microsoft.OData;

public sealed class ODataPrimitiveValue : ODataValue
{
	public object Value { get; private set; }

	public ODataPrimitiveValue(object value)
	{
		if (value == null)
		{
			throw new ArgumentNullException(Strings.ODataPrimitiveValue_CannotCreateODataPrimitiveValueFromNull, (Exception)null);
		}
		if (!EdmLibraryExtensions.IsPrimitiveType(value.GetType()))
		{
			throw new ODataException(Strings.ODataPrimitiveValue_CannotCreateODataPrimitiveValueFromUnsupportedValueType(value.GetType()));
		}
		Value = value;
	}
}
