using System.Collections.Generic;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using Newtonsoft.Json.Serialization;

namespace Microsoft.Office.Web.Common.Telemetry;

public class UserIdAndNamespace
{
	public string Id { get; set; }

	public string Namespace { get; set; }

	public string TenantId { get; set; }

	public string GetJson()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Expected O, but got Unknown
		//IL_0011: Expected O, but got Unknown
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Expected O, but got Unknown
		JsonSerializerSettings val = new JsonSerializerSettings
		{
			ContractResolver = (IContractResolver)new CamelCasePropertyNamesContractResolver()
		};
		val.Converters.Add((JsonConverter)new KeyValuePairConverter());
		return JsonConvert.SerializeObject((object)new Dictionary<string, string>
		{
			{ "Value", Id },
			{ "Namespace", Namespace },
			{ "TenantId", TenantId }
		}, (Formatting)0, val);
	}
}
