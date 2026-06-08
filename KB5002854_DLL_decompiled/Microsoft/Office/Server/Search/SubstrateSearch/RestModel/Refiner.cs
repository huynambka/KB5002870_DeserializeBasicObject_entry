using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Microsoft.Office.Server.Search.SubstrateSearch.RestModel;

[DataContract]
internal class Refiner
{
	[DataMember]
	public string Name { get; set; }

	[DataMember]
	public IEnumerable<RefinerEntry> Entries { get; set; }
}
