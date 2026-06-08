using System.Runtime.Serialization;

namespace Microsoft.Office.Project.Server.BusinessLayer.PcsEngine;

[DataContract]
public class DoubleValue : BaseValue
{
	[DataMember]
	public double data { get; internal set; }

	public DoubleValue(double data)
	{
		this.data = data;
	}

	public override object GetData()
	{
		return data;
	}
}
