using System.Runtime.Serialization;

namespace Microsoft.Office.Server.Search.SubstrateSearch.RestModel;

[DataContract(Name = "element", Namespace = "http://schemas.microsoft.com/ado/2007/08/dataservices")]
public sealed class KeyValue
{
	[DataMember]
	public string Key { get; set; }

	[DataMember]
	public string Value { get; set; }

	[DataMember]
	public string ValueType { get; set; }

	internal KeyValue()
	{
	}

	internal KeyValue(string key, string value, string valueType)
	{
		Key = key;
		Value = value;
		ValueType = valueType;
	}
}
