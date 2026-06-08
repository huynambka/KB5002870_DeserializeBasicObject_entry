using System;
using Microsoft.Office.Project.Server.BusinessLayer.ReportingLayer;

namespace Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;

[Serializable]
internal class ReportEntityUserViewRefreshMessageEx : ReportingBaseMessage
{
	public Guid EntityTypeGuid => m_itemUID;

	public ReportEntityUserViewRefreshMessageEx(Guid entityTypeGuid, bool isPartOfRefresh)
		: base(MessageAreaType.Epm, entityTypeGuid, isPartOfRefresh)
	{
	}

	public override string ToString()
	{
		return "Entity type ='" + Utils.GetEntityName(EntityTypeGuid) + "'";
	}
}
