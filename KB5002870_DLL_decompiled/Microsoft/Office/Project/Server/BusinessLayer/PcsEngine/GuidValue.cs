using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.Project.Server.BusinessLayer.PcsEngine;

[DataContract]
public class GuidValue : BaseValue
{
	[DataMember]
	public Guid data { get; internal set; }

	public GuidValue(Guid data)
	{
		this.data = data;
	}

	public override object GetData()
	{
		return data;
	}
}
