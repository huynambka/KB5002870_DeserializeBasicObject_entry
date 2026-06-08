using System.Linq;
using System.Reflection;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;

namespace Microsoft.Vroom.Helpers;

public sealed class JsonCachePropertyNameResolver : DefaultContractResolver
{
	protected override JsonProperty CreateProperty(MemberInfo member, MemberSerialization memberSerialization)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		JsonProperty val = ((DefaultContractResolver)this).CreateProperty(member, memberSerialization);
		JsonCachePropertyNameAttribute jsonCachePropertyNameAttribute = member.GetCustomAttributes(typeof(JsonCachePropertyNameAttribute)).FirstOrDefault() as JsonCachePropertyNameAttribute;
		string value = null;
		if (jsonCachePropertyNameAttribute != null)
		{
			value = jsonCachePropertyNameAttribute.PropertyName;
		}
		if (!string.IsNullOrEmpty(value))
		{
			val.PropertyName = jsonCachePropertyNameAttribute.PropertyName;
		}
		return val;
	}
}
