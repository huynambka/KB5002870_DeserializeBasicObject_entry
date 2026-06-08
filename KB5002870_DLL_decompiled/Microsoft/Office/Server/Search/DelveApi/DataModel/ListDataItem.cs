using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Microsoft.Office.Server.Search.DelveApi.DataModel;

[DataContract]
public sealed class ListDataItem
{
	[DataMember]
	public string HttpRoot { get; set; }

	[DataMember]
	public string ContentTypeId { get; set; }

	[DataMember]
	public string DocId { get; set; }

	[DataMember]
	public List<Editor> Editor { get; set; }

	[DataMember]
	public string FileLeafRef { get; set; }

	[DataMember]
	public string FileRef { get; set; }

	[DataMember]
	public string File_x0020_Type { get; set; }

	[DataMember]
	public string HTML_x0020_File_x0020_Type { get; set; }

	[DataMember]
	public string Modified { get; set; }

	[DataMember]
	public string NextHref { get; set; }

	[DataMember]
	public string OriginalPath { get; set; }

	[DataMember]
	public string ServerRedirectedEmbedUrl { get; set; }

	[DataMember]
	public string UniqueId { get; set; }
}
