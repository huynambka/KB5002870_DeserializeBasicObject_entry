using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Microsoft.Office.Server.Search.SubstrateSearch.RestModel;

[DataContract]
internal sealed class SimpleDataTable
{
	[DataMember]
	internal IEnumerable<SimpleDataRow> Rows { get; set; }
}
