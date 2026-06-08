using Microsoft.OData.Edm;

namespace Microsoft.OData;

public sealed class ODataResourceSerializationInfo
{
	private string navigationSourceName;

	private string navigationSourceEntityTypeName;

	private string expectedTypeName;

	public string NavigationSourceName
	{
		get
		{
			return navigationSourceName;
		}
		set
		{
			navigationSourceName = value;
		}
	}

	public string NavigationSourceEntityTypeName
	{
		get
		{
			return navigationSourceEntityTypeName;
		}
		set
		{
			ExceptionUtils.CheckArgumentStringNotNullOrEmpty(value, "NavigationSourceEntityTypeName");
			navigationSourceEntityTypeName = value;
		}
	}

	public EdmNavigationSourceKind NavigationSourceKind { get; set; }

	public bool IsFromCollection { get; set; }

	public string ExpectedTypeName
	{
		get
		{
			return expectedTypeName ?? NavigationSourceEntityTypeName;
		}
		set
		{
			ExceptionUtils.CheckArgumentStringNotEmpty(value, "ExpectedTypeName");
			expectedTypeName = value;
		}
	}

	internal static ODataResourceSerializationInfo Validate(ODataResourceSerializationInfo serializationInfo)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Invalid comparison between Unknown and I4
		if (serializationInfo != null && (int)serializationInfo.NavigationSourceKind != 0)
		{
			if ((int)serializationInfo.NavigationSourceKind != 4)
			{
				ExceptionUtils.CheckArgumentNotNull(serializationInfo.NavigationSourceName, "serializationInfo.NavigationSourceName");
			}
			ExceptionUtils.CheckArgumentNotNull(serializationInfo.NavigationSourceEntityTypeName, "serializationInfo.NavigationSourceEntityTypeName");
		}
		return serializationInfo;
	}
}
