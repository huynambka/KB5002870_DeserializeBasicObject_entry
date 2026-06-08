using System.Runtime.Serialization;

namespace Microsoft.Office.Project.Server.BusinessLayer.PcsEngine;

[DataContract]
public class DurationValue : FreeformValue
{
	[DataMember]
	public short format { get; internal set; }

	public DurationValue(string text, long data, short format)
		: base(text, data)
	{
		this.format = format;
	}
}
