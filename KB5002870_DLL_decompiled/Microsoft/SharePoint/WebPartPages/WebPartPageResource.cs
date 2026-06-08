using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebPartPages;

[SubsetCallableType]
internal class WebPartPageResource
{
	private WebPartPageResource()
	{
	}

	internal static string GetString(string name, params object[] values)
	{
		return CoreResource.GetString(ResourceGroup.WebPartPage, name, values);
	}

	public static string GetVersionedString15(string name, params object[] values)
	{
		if (SPUtility.ContextCompatibilityLevel >= 15)
		{
			name += "_15";
		}
		return CoreResource.GetString(ResourceGroup.WebPartPage, name, values);
	}

	[SubsetCallableIncludeInternalMember]
	internal static string GetString(string name)
	{
		return CoreResource.GetString(ResourceGroup.WebPartPage, name);
	}

	[SubsetCallableIncludeInternalMember]
	internal static string GetStringTemp(string name, string value0)
	{
		return CoreResource.GetString(ResourceGroup.WebPartPage, name, value0);
	}

	[SubsetCallableIncludeInternalMember]
	internal static string GetStringTemp(string name, string value0, string value1)
	{
		return CoreResource.GetString(ResourceGroup.WebPartPage, name, value0, value1);
	}

	[SubsetCallableIncludeInternalMember]
	internal static string GetStringTemp(string name, string value0, string value1, string value2)
	{
		return CoreResource.GetString(ResourceGroup.WebPartPage, name, value0, value1, value2);
	}
}
