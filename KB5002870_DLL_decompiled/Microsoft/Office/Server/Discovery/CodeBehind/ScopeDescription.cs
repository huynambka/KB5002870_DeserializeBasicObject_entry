using System.Runtime.Serialization;

namespace Microsoft.Office.Server.Discovery.CodeBehind;

[DataContract]
public class ScopeDescription
{
	[DataMember]
	public string name { get; set; }

	[DataMember]
	public string title { get; set; }

	[DataMember]
	public string description { get; set; }
}
