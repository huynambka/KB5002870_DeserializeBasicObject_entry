using System.Runtime.Serialization;
using Newtonsoft.Json;

namespace Microsoft.SharePoint.ClientSideComponent.Capability;

[DataContract]
[JsonConverter(typeof(BingMapsKeyCapabilitySerializer))]
public class BingMapsKeyCapability : ICapability
{
	public bool Required { get; set; }

	public ICapability DeepCopy()
	{
		BingMapsKeyCapability bingMapsKeyCapability = new BingMapsKeyCapability();
		bingMapsKeyCapability.Required = Required;
		return bingMapsKeyCapability;
	}

	public bool CheckRequirements(SPWeb web)
	{
		if (Required)
		{
			string bingMapsKey = SPFieldGeolocation.GetBingMapsKey(web);
			return !string.IsNullOrWhiteSpace(bingMapsKey);
		}
		return true;
	}
}
