using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;

namespace Microsoft.SharePoint.Activities;

internal class PipelineActivitySerializer : IActivitySerializer
{
	private static readonly JsonSerializerSettings jsonSerializerSettings;

	string IActivitySerializer.Serialize(ISPActivity activity, ActivityResource resource)
	{
		SPActivityEntityPipeline sPActivityEntityPipeline = new SPActivityEntityPipeline(activity, resource);
		return JsonConvert.SerializeObject((object)sPActivityEntityPipeline, (Formatting)0, jsonSerializerSettings);
	}

	static PipelineActivitySerializer()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Expected O, but got Unknown
		JsonSerializerSettings val = new JsonSerializerSettings();
		val.NullValueHandling = (NullValueHandling)1;
		val.DateFormatHandling = (DateFormatHandling)0;
		val.DateTimeZoneHandling = (DateTimeZoneHandling)1;
		val.ContractResolver = (IContractResolver)new CamelCasePropertyNamesContractResolver();
		jsonSerializerSettings = val;
	}
}
