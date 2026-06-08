using Newtonsoft.Json;

namespace Microsoft.Office.Server.Search.ContentPush;

public class ScsTenantRefeedDocCountResponse
{
	private static readonly JsonSerializerSettings SerializerSettings;

	[JsonProperty]
	public string Realm { get; set; }

	[JsonProperty]
	public string Access { get; set; }

	[JsonProperty]
	public string Registered { get; set; }

	[JsonProperty]
	public int Quota { get; set; }

	[JsonProperty]
	public int Documents { get; set; }

	public static ScsTenantRefeedDocCountResponse Deserialize(string content)
	{
		return JsonConvert.DeserializeObject<ScsTenantRefeedDocCountResponse>(content, SerializerSettings);
	}

	private string Serialize()
	{
		return JsonConvert.SerializeObject((object)this, SerializerSettings);
	}

	public override string ToString()
	{
		return "Realm:" + Realm + ", Access:" + Access + ", Registered:" + Registered + ", Quota:" + Quota + ", Documents:" + Documents;
	}

	static ScsTenantRefeedDocCountResponse()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		JsonSerializerSettings val = new JsonSerializerSettings();
		val.NullValueHandling = (NullValueHandling)1;
		SerializerSettings = val;
	}
}
