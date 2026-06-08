namespace Microsoft.OData;

public abstract class ODataValue : ODataAnnotatable
{
	internal virtual bool IsNullValue => false;
}
