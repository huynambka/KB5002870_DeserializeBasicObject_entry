using System.Runtime.Serialization;
using Newtonsoft.Json;

namespace Microsoft.SharePoint.ClientSideComponent.Capability;

[DataContract]
[JsonConverter(typeof(AuthenticationModelCapabilitySerializer))]
public class AuthenticationModelCapability : ICapability
{
	public AuthenticationModel[] Value { get; set; }

	public ICapability DeepCopy()
	{
		AuthenticationModelCapability authenticationModelCapability = new AuthenticationModelCapability();
		if (Value != null)
		{
			authenticationModelCapability.Value = new AuthenticationModel[Value.Length];
			for (int i = 0; i < Value.Length; i++)
			{
				authenticationModelCapability.Value[i] = Value[i];
			}
		}
		return authenticationModelCapability;
	}

	public bool CheckRequirements(SPWeb web)
	{
		return true;
	}
}
