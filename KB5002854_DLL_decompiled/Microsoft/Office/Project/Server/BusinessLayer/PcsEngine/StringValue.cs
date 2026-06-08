using System.Runtime.Serialization;

namespace Microsoft.Office.Project.Server.BusinessLayer.PcsEngine;

[DataContract]
public class StringValue : BaseValue
{
	[DataMember]
	public string data { get; internal set; }

	public StringValue(string data)
	{
		this.data = data;
	}

	public override object GetData()
	{
		return data;
	}
}
