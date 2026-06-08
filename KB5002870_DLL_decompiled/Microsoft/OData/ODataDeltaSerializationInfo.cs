namespace Microsoft.OData;

public sealed class ODataDeltaSerializationInfo
{
	private string navigationSourceName;

	public string NavigationSourceName
	{
		get
		{
			return navigationSourceName;
		}
		set
		{
			ExceptionUtils.CheckArgumentStringNotNullOrEmpty(value, "NavigationSourceName");
			navigationSourceName = value;
		}
	}

	internal static ODataDeltaSerializationInfo Validate(ODataDeltaSerializationInfo serializationInfo)
	{
		if (serializationInfo != null)
		{
			ExceptionUtils.CheckArgumentNotNull(serializationInfo.NavigationSourceName, "serializationInfo.EntitySetName");
		}
		return serializationInfo;
	}
}
