namespace Microsoft.OData;

public sealed class ODataNullValue : ODataValue
{
	internal override bool IsNullValue => true;
}
