using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Microsoft.Office.Project.Server.BusinessLayer.PcsEngine;

[DataContract]
public class GetProjectDataInfo
{
	[DataMember]
	public ICollection<GetProjectTableDataInfo> data { get; internal set; }

	public GetProjectDataInfo()
	{
		data = new List<GetProjectTableDataInfo>();
	}
}
