using System.Runtime.Serialization;

namespace Microsoft.Office.Server.Search.DelveApi.DataModel;

[DataContract]
public sealed class DelveCultureData
{
	public const int SchemaVersion = 1;

	[DataMember]
	public string[] MUILanguages { get; set; }

	[DataMember]
	public bool? IsUsingCultureDefaultValues { get; set; }

	[DataMember]
	public int? Locale { get; set; }

	[DataMember]
	public int? Calendar { get; set; }

	[DataMember]
	public bool? IsTime24 { get; set; }
}
