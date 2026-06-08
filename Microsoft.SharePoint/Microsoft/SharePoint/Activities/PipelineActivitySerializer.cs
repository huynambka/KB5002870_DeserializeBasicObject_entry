using System;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;

namespace Microsoft.SharePoint.Activities
{
	// Token: 0x02000268 RID: 616
	internal class PipelineActivitySerializer : IActivitySerializer
	{
		// Token: 0x06001F60 RID: 8032 RVA: 0x001D3888 File Offset: 0x001D1A88
		string IActivitySerializer.Serialize(ISPActivity activity, ActivityResource resource)
		{
			SPActivityEntityPipeline spactivityEntityPipeline = new SPActivityEntityPipeline(activity, resource);
			return JsonConvert.SerializeObject(spactivityEntityPipeline, Formatting.None, PipelineActivitySerializer.jsonSerializerSettings);
		}

		// Token: 0x04001585 RID: 5509
		private static readonly JsonSerializerSettings jsonSerializerSettings = new JsonSerializerSettings
		{
			NullValueHandling = NullValueHandling.Ignore,
			DateFormatHandling = DateFormatHandling.IsoDateFormat,
			DateTimeZoneHandling = DateTimeZoneHandling.Utc,
			ContractResolver = new CamelCasePropertyNamesContractResolver()
		};
	}
}
