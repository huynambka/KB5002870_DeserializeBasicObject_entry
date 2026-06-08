using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.Project.Server.BusinessLayer.PcsEngine;

[DataContract]
public class CreateLinkValue : BaseValue
{
	[DataMember]
	public Guid linkGuid { get; internal set; }

	[DataMember]
	public Guid predGuid { get; internal set; }

	[DataMember]
	public Guid succGuid { get; internal set; }

	public override bool Simple => false;

	public CreateLinkValue(Guid linkGuid, Guid predGuid, Guid succGuid)
	{
		this.linkGuid = linkGuid;
		this.predGuid = predGuid;
		this.succGuid = succGuid;
	}
}
