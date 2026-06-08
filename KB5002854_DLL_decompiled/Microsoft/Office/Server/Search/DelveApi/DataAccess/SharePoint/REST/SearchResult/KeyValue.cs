using System.Runtime.Serialization;

namespace Microsoft.Office.Server.Search.DelveApi.DataAccess.SharePoint.REST.SearchResult;

[DataContract(Name = "element", Namespace = "http://schemas.microsoft.com/ado/2007/08/dataservices")]
internal sealed class KeyValue
{
	[DataMember]
	public string Key { get; set; }

	[DataMember]
	public string Value { get; set; }

	[DataMember]
	public string ValueType { get; set; }

	public override string ToString()
	{
		return Key + "=" + Value;
	}
}
