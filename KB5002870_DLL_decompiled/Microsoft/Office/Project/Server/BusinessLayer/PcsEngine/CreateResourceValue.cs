using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.Project.Server.BusinessLayer.PcsEngine;

[DataContract]
public class CreateResourceValue : BaseValue
{
	[DataMember]
	public Guid resGuid { get; internal set; }

	public override bool Simple => false;

	public CreateResourceValue(Guid resGuid)
	{
		this.resGuid = resGuid;
	}
}
