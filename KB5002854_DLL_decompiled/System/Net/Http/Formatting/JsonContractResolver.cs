using System.Reflection;
using System.Web.Http;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;

namespace System.Net.Http.Formatting;

public class JsonContractResolver : DefaultContractResolver
{
	private readonly MediaTypeFormatter _formatter;

	public JsonContractResolver(MediaTypeFormatter formatter)
	{
		if (formatter == null)
		{
			throw Error.ArgumentNull("formatter");
		}
		_formatter = formatter;
		((DefaultContractResolver)this).IgnoreSerializableAttribute = false;
	}

	private void ConfigureProperty(MemberInfo member, JsonProperty property)
	{
		if (_formatter.RequiredMemberSelector != null && _formatter.RequiredMemberSelector.IsRequiredMember(member))
		{
			property.Required = (Required)1;
			property.DefaultValueHandling = (DefaultValueHandling)0;
			property.NullValueHandling = (NullValueHandling)0;
		}
		else
		{
			property.Required = (Required)0;
		}
	}

	protected override JsonProperty CreateProperty(MemberInfo member, MemberSerialization memberSerialization)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		JsonProperty val = ((DefaultContractResolver)this).CreateProperty(member, memberSerialization);
		ConfigureProperty(member, val);
		return val;
	}
}
