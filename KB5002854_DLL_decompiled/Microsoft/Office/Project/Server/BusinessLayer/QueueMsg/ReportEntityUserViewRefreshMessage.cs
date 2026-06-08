using System;
using Microsoft.Office.Project.Server.BusinessLayer.ReportingLayer;

namespace Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;

[Serializable]
internal class ReportEntityUserViewRefreshMessage
{
	private Guid m_EntityTypeGuid;

	public Guid EntityTypeGuid => m_EntityTypeGuid;

	public ReportEntityUserViewRefreshMessage(Guid entityTypeGuid)
	{
		m_EntityTypeGuid = entityTypeGuid;
	}

	public override string ToString()
	{
		string entityName = Utils.GetEntityName(m_EntityTypeGuid);
		return "Entity type ='" + entityName + "'";
	}
}
