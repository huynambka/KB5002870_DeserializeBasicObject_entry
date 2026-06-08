using System;

namespace Microsoft.OData;

public sealed class ODataCollectionStart : ODataAnnotatable
{
	private ODataCollectionStartSerializationInfo serializationInfo;

	public string Name { get; set; }

	public long? Count { get; set; }

	public Uri NextPageLink { get; set; }

	internal ODataCollectionStartSerializationInfo SerializationInfo
	{
		get
		{
			return serializationInfo;
		}
		set
		{
			serializationInfo = ODataCollectionStartSerializationInfo.Validate(value);
		}
	}
}
