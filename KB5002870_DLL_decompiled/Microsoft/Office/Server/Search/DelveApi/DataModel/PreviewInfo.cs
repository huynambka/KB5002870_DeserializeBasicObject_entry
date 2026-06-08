using System.Runtime.Serialization;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace Microsoft.Office.Server.Search.DelveApi.DataModel;

[DataContract]
public class PreviewInfo
{
	public enum FileSupport
	{
		Unknown,
		Full,
		Partial,
		None
	}

	[DataMember]
	public string Address { get; set; }

	[DataMember]
	public int? Width { get; set; }

	[DataMember]
	public int? Height { get; set; }

	[DataMember]
	[JsonConverter(typeof(StringEnumConverter))]
	public FileSupport Support { get; set; }
}
