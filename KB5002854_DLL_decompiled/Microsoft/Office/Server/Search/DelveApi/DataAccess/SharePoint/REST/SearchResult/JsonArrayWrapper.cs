using System.Runtime.Serialization;

namespace Microsoft.Office.Server.Search.DelveApi.DataAccess.SharePoint.REST.SearchResult;

[DataContract]
internal sealed class JsonArrayWrapper<T>
{
	[DataMember(EmitDefaultValue = false, Name = "results", IsRequired = false)]
	public T[] Array { get; set; }
}
