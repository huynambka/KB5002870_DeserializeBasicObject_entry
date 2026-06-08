using System.Runtime.Serialization;

namespace Microsoft.Office.Server.Search.Internal.UI;

[DataContract]
public class PulsePersonMRU
{
	[DataMember]
	public string Name { get; set; }

	[DataMember]
	public string Email { get; set; }
}
