using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Microsoft.Office.Server.Search.SubstrateSearch.RestModel;

[DataContract]
internal sealed class SimpleDataRow
{
	[DataMember]
	internal IEnumerable<KeyValue> Cells { get; set; }
}
