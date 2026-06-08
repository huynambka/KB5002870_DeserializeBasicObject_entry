using System.Runtime.Serialization;

namespace Microsoft.Office.Server.Search.DelveApi.DataAccess.SharePoint.REST.SearchResult;

[DataContract]
internal sealed class JsonValueArrayWrapper<T>
{
	[DataMember(EmitDefaultValue = false, Name = "value", IsRequired = false)]
	public T[] Array { get; set; }

	[DataMember(EmitDefaultValue = false, Name = "odata.nextLink", IsRequired = false)]
	public string NextLink { get; set; }
}
