namespace Microsoft.OData;

public sealed class ODataCollectionStartSerializationInfo
{
	private string collectionTypeName;

	public string CollectionTypeName
	{
		get
		{
			return collectionTypeName;
		}
		set
		{
			ExceptionUtils.CheckArgumentStringNotNullOrEmpty(value, "CollectionTypeName");
			ValidationUtils.ValidateCollectionTypeName(value);
			collectionTypeName = value;
		}
	}

	internal static ODataCollectionStartSerializationInfo Validate(ODataCollectionStartSerializationInfo serializationInfo)
	{
		if (serializationInfo != null)
		{
			ExceptionUtils.CheckArgumentNotNull(serializationInfo.CollectionTypeName, "serializationInfo.CollectionTypeName");
		}
		return serializationInfo;
	}
}
