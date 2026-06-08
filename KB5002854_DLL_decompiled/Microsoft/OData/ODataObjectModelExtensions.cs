namespace Microsoft.OData;

public static class ODataObjectModelExtensions
{
	public static void SetSerializationInfo(this ODataResourceSet resourceSet, ODataResourceSerializationInfo serializationInfo)
	{
		ExceptionUtils.CheckArgumentNotNull(resourceSet, "resourceSet");
		resourceSet.SerializationInfo = serializationInfo;
	}

	public static void SetSerializationInfo(this ODataResource resource, ODataResourceSerializationInfo serializationInfo)
	{
		ExceptionUtils.CheckArgumentNotNull(resource, "resource");
		resource.SerializationInfo = serializationInfo;
	}

	public static void SetSerializationInfo(this ODataNestedResourceInfo nestedResourceInfo, ODataNestedResourceInfoSerializationInfo serializationInfo)
	{
		ExceptionUtils.CheckArgumentNotNull(nestedResourceInfo, "resource");
		nestedResourceInfo.SerializationInfo = serializationInfo;
	}

	public static void SetSerializationInfo(this ODataProperty property, ODataPropertySerializationInfo serializationInfo)
	{
		ExceptionUtils.CheckArgumentNotNull(property, "property");
		property.SerializationInfo = serializationInfo;
	}

	public static void SetSerializationInfo(this ODataCollectionStart collectionStart, ODataCollectionStartSerializationInfo serializationInfo)
	{
		ExceptionUtils.CheckArgumentNotNull(collectionStart, "collectionStart");
		collectionStart.SerializationInfo = serializationInfo;
	}

	public static void SetSerializationInfo(this ODataDeltaResourceSet deltaResourceSet, ODataDeltaResourceSetSerializationInfo serializationInfo)
	{
		ExceptionUtils.CheckArgumentNotNull(deltaResourceSet, "deltaResourceSet");
		deltaResourceSet.SerializationInfo = serializationInfo;
	}

	public static void SetSerializationInfo(this ODataDeltaDeletedEntry deltaDeletedEntry, ODataDeltaSerializationInfo serializationInfo)
	{
		ExceptionUtils.CheckArgumentNotNull(deltaDeletedEntry, "deltaDeletedEntry");
		deltaDeletedEntry.SerializationInfo = serializationInfo;
	}

	public static void SetSerializationInfo(this ODataDeltaLinkBase deltalink, ODataDeltaSerializationInfo serializationInfo)
	{
		ExceptionUtils.CheckArgumentNotNull(deltalink, "deltalink");
		deltalink.SerializationInfo = serializationInfo;
	}
}
