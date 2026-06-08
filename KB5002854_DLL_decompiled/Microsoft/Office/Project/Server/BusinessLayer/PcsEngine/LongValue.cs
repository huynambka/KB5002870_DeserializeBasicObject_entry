using System.Runtime.Serialization;

namespace Microsoft.Office.Project.Server.BusinessLayer.PcsEngine;

[DataContract]
public class LongValue : BaseValue
{
	[DataMember]
	public long data { get; internal set; }

	public LongValue(long data)
	{
		this.data = data;
	}

	public override object GetData()
	{
		return data;
	}
}
