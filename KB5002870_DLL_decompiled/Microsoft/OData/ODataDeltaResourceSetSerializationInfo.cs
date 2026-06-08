namespace Microsoft.OData;

public sealed class ODataDeltaResourceSetSerializationInfo
{
	private string entitySetName;

	private string entityTypeName;

	private string expectedEntityTypeName;

	public string EntitySetName
	{
		get
		{
			return entitySetName;
		}
		set
		{
			ExceptionUtils.CheckArgumentStringNotNullOrEmpty(value, "EntitySetName");
			entitySetName = value;
		}
	}

	public string EntityTypeName
	{
		get
		{
			return entityTypeName;
		}
		set
		{
			ExceptionUtils.CheckArgumentStringNotNullOrEmpty(value, "EntityTypeName");
			entityTypeName = value;
		}
	}

	public string ExpectedTypeName
	{
		get
		{
			return expectedEntityTypeName ?? EntityTypeName;
		}
		set
		{
			ExceptionUtils.CheckArgumentStringNotEmpty(value, "ExpectedTypeName");
			expectedEntityTypeName = value;
		}
	}

	internal static ODataDeltaResourceSetSerializationInfo Validate(ODataDeltaResourceSetSerializationInfo serializationInfo)
	{
		if (serializationInfo != null)
		{
			ExceptionUtils.CheckArgumentNotNull(serializationInfo.EntitySetName, "serializationInfo.EntitySetName");
			ExceptionUtils.CheckArgumentNotNull(serializationInfo.EntityTypeName, "serializationInfo.EntityTypeName");
		}
		return serializationInfo;
	}
}
