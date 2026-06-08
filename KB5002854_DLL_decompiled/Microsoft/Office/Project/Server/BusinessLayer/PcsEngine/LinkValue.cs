using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Microsoft.Office.Project.Server.BusinessLayer.PcsEngine;

[DataContract]
public class LinkValue : BaseValue
{
	[DataMember]
	public ICollection<Link> data { get; internal set; }

	public override bool Simple => false;

	public void AddLink(Link link)
	{
		data.Add(link);
	}
}
