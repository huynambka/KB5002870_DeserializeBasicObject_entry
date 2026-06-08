using System.Runtime.Serialization;

namespace Microsoft.Office.Project.Server.BusinessLayer.PcsEngine;

[DataContract]
public class FreeformValue : BaseValue
{
	[DataMember]
	public string text { get; internal set; }

	[DataMember]
	public long data { get; internal set; }

	public override bool Simple => false;

	protected FreeformValue(string text, long data)
	{
		this.text = text;
		this.data = data;
	}

	public override object GetData()
	{
		if (text != null)
		{
			return text;
		}
		return data;
	}
}
