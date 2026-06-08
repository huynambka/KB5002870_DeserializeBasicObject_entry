using System.Runtime.Serialization;

namespace Microsoft.Office.Server.Search.DelveApi.DataModel;

[DataContract]
public sealed class PersonMru
{
	public const int SchemaVersion = 1;

	[DataMember]
	public string Name { get; set; }

	[DataMember]
	public string Email { get; set; }
}
