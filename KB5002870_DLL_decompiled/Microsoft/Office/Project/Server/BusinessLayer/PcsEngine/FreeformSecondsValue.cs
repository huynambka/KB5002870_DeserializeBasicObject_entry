using System.Runtime.Serialization;

namespace Microsoft.Office.Project.Server.BusinessLayer.PcsEngine;

[DataContract]
public class FreeformSecondsValue : BaseValue
{
	[DataMember]
	public ulong? seconds { get; internal set; }

	[DataMember]
	public string text { get; internal set; }

	[DataMember]
	public short format { get; internal set; }

	public override bool Simple => false;

	public FreeformSecondsValue(ulong? seconds, string text, short format)
	{
		this.seconds = seconds;
		this.text = text;
		this.format = format;
	}
}
