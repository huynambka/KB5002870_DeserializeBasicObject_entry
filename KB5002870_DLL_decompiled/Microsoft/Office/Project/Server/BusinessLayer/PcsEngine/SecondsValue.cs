using System.Runtime.Serialization;

namespace Microsoft.Office.Project.Server.BusinessLayer.PcsEngine;

[DataContract]
public class SecondsValue : BaseValue
{
	[DataMember]
	public ulong? seconds { get; internal set; }

	public SecondsValue(ulong? seconds)
	{
		this.seconds = seconds;
	}

	public override object GetData()
	{
		return seconds;
	}
}
