namespace Microsoft.OData;

public sealed class ODataDeltaResourceSet : ODataResourceSetBase
{
	private ODataDeltaResourceSetSerializationInfo serializationInfo;

	internal ODataDeltaResourceSetSerializationInfo SerializationInfo
	{
		get
		{
			return serializationInfo;
		}
		set
		{
			serializationInfo = ODataDeltaResourceSetSerializationInfo.Validate(value);
		}
	}
}
