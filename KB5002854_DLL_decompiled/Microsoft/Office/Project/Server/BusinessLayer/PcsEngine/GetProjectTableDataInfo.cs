using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Microsoft.Office.Project.Server.BusinessLayer.PcsEngine;

[DataContract]
public class GetProjectTableDataInfo
{
	[DataMember]
	public ICollection<uint> PIDs { get; internal set; }

	[DataMember]
	public EntityType viewType { get; internal set; }

	[DataMember]
	public string filterString { get; internal set; }

	[DataMember]
	public bool setView { get; internal set; }

	public GetProjectTableDataInfo()
	{
	}

	public GetProjectTableDataInfo(ICollection<uint> PIDs, EntityType viewType, string filterString, bool setView)
	{
		this.PIDs = PIDs;
		this.viewType = viewType;
		this.filterString = filterString;
		this.setView = setView;
	}
}
