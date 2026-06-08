using System.Runtime.Serialization;

namespace Microsoft.SharePoint.Administration.SPUploadManagement;

[DataContract]
internal class WsaStreamRow
{
	[DataMember(IsRequired = true)]
	internal uint Tic { get; set; }

	[DataMember(IsRequired = true)]
	internal object[] Vals { get; set; }

	internal WsaStreamRow(params object[] values)
	{
		Tic = Ticks.GetTicks32();
		Vals = new object[values.Length];
		for (int i = 0; i < values.Length; i++)
		{
			Vals[i] = values[i];
		}
	}
}
