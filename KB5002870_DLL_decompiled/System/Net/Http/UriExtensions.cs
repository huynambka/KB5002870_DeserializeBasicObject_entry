using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Net.Http.Formatting;
using System.Web.Http;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace System.Net.Http;

[EditorBrowsable(EditorBrowsableState.Never)]
public static class UriExtensions
{
	public static NameValueCollection ParseQueryString(this Uri address)
	{
		if (address == null)
		{
			throw Error.ArgumentNull("address");
		}
		return new FormDataCollection(address).ReadAsNameValueCollection();
	}

	public static bool TryReadQueryAsJson(this Uri address, out JObject value)
	{
		if (address == null)
		{
			throw Error.ArgumentNull("address");
		}
		IEnumerable<KeyValuePair<string, string>> nameValuePairs = new FormDataCollection(address);
		return FormUrlEncodedJson.TryParse(nameValuePairs, out value);
	}

	public static bool TryReadQueryAs(this Uri address, Type type, out object value)
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Expected O, but got Unknown
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		if (address == null)
		{
			throw Error.ArgumentNull("address");
		}
		if (type == null)
		{
			throw Error.ArgumentNull("type");
		}
		IEnumerable<KeyValuePair<string, string>> nameValuePairs = new FormDataCollection(address);
		if (FormUrlEncodedJson.TryParse(nameValuePairs, out var value2))
		{
			JTokenReader val = new JTokenReader((JToken)(object)value2);
			try
			{
				value = new JsonSerializer().Deserialize((JsonReader)(object)val, type);
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
			return true;
		}
		value = null;
		return false;
	}

	public static bool TryReadQueryAs<T>(this Uri address, out T value)
	{
		if (address == null)
		{
			throw Error.ArgumentNull("address");
		}
		IEnumerable<KeyValuePair<string, string>> nameValuePairs = new FormDataCollection(address);
		if (FormUrlEncodedJson.TryParse(nameValuePairs, out var value2))
		{
			value = ((JToken)value2).ToObject<T>();
			return true;
		}
		value = default(T);
		return false;
	}
}
