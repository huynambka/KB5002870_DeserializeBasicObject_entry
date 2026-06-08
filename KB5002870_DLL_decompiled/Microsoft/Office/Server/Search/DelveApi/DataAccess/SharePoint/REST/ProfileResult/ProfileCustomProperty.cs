using System.Runtime.Serialization;
using Newtonsoft.Json.Linq;

namespace Microsoft.Office.Server.Search.DelveApi.DataAccess.SharePoint.REST.ProfileResult;

[DataContract]
public sealed class ProfileCustomProperty
{
	[DataMember]
	public string Name { get; set; }

	[DataMember]
	public string PropertyType { get; set; }

	[DataMember]
	public object Value { get; set; }

	public TValue GetValueObject<TValue>()
	{
		object value = Value;
		JObject val = (JObject)((value is JObject) ? value : null);
		if (val != null)
		{
			return ((JToken)val).ToObject<TValue>();
		}
		if (Value is TValue)
		{
			return (TValue)Value;
		}
		return default(TValue);
	}
}
