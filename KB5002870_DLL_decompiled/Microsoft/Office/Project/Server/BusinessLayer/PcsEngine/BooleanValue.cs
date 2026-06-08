using System.Runtime.Serialization;

namespace Microsoft.Office.Project.Server.BusinessLayer.PcsEngine;

[DataContract]
public class BooleanValue : BaseValue
{
	[DataMember]
	public bool data { get; internal set; }

	public BooleanValue(bool data)
	{
		this.data = data;
	}

	public override object GetData()
	{
		return data;
	}
}
