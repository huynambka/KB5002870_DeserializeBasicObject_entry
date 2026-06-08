using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.Administration.SPUploadManagement;

[DataContract]
internal class WsaStreamEntry
{
	[DataMember(IsRequired = true)]
	internal uint Id { get; set; }

	[DataMember(IsRequired = true)]
	internal uint Width { get; set; }

	[DataMember(IsRequired = true)]
	internal IList<WsaStreamRow> Rows { get; set; }

	internal WsaStreamEntry(uint id, uint width)
	{
		Id = id;
		Width = width;
		Rows = new List<WsaStreamRow>();
	}
}
