using Newtonsoft.Json;

namespace Microsoft.SharePoint.MicroService;

internal static class MicroServiceWorkItemPropertiesSerializer
{
	internal static string Serialize(MicroServiceWorkItemProperties workItemProperties)
	{
		return JsonConvert.SerializeObject((object)workItemProperties);
	}

	internal static MicroServiceWorkItemProperties Deserialize(string workItemPropertiesAsString)
	{
		return JsonConvert.DeserializeObject<MicroServiceWorkItemProperties>(workItemPropertiesAsString);
	}
}
