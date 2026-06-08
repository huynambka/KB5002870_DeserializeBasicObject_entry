using System.Runtime.Serialization;

namespace Microsoft.SharePoint.Taxonomy.Internal.Hybrid;

[DataContract]
internal class WsaDatapoint
{
	[DataMember(IsRequired = true)]
	internal uint Id { get; set; }

	[DataMember(IsRequired = true)]
	internal uint Val { get; set; }

	[DataMember(IsRequired = true)]
	internal uint Tic { get; set; }

	internal WsaDatapoint(uint id, uint value)
	{
		Id = id;
		Val = value;
		Tic = Ticks.GetTicks32();
	}
}
