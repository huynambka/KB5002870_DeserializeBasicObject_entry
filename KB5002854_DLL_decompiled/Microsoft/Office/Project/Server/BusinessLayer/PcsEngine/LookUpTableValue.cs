using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Microsoft.Office.Project.Server.BusinessLayer.PcsEngine;

[DataContract]
public class LookUpTableValue : BaseValue
{
	[DataMember]
	public ICollection<Guid> data { get; internal set; }

	public override bool Simple => false;

	public void AddValue(Guid value)
	{
		data.Add(value);
	}
}
