using Newtonsoft.Json;

namespace Microsoft.SharePoint;

internal static class JsonDeepCloner
{
	internal static T Clone<T>(T original)
	{
		string text = JsonConvert.SerializeObject((object)original);
		return JsonConvert.DeserializeObject<T>(text);
	}
}
