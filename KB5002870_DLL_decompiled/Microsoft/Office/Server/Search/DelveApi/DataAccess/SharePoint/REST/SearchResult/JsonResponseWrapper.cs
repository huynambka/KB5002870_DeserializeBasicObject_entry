using System.Runtime.Serialization;

namespace Microsoft.Office.Server.Search.DelveApi.DataAccess.SharePoint.REST.SearchResult;

[DataContract]
internal sealed class JsonResponseWrapper<T>
{
	[DataMember(Name = "d")]
	public T D { get; set; }
}
