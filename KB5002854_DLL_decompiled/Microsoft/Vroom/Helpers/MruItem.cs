using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Microsoft.Vroom.Helpers;

[DataContract]
public sealed class MruItem
{
	[DataMember]
	public string App { get; set; }

	[DataMember]
	public string Category { get; set; }

	[DataMember]
	public string Extension { get; set; }

	[DataMember]
	public long? File_size { get; set; }

	[DataMember]
	public bool Is_Pinned { get; set; }

	[DataMember]
	public DateTime Time_Stamp { get; set; }

	[DataMember]
	public string Title { get; set; }

	[DataMember]
	public string Url { get; set; }

	[DataMember]
	public string Mru_id { get; set; }

	[DataMember]
	public Dictionary<string, string> Meta_Data { get; set; }
}
