using System;
using Microsoft.Office.Project.SvrDataEdit;

namespace Microsoft.Office.Project.PWA.StatusingLib;

[Serializable]
internal struct StatusingChangeLog
{
	internal Guid m_projectGuid;

	internal Guid m_entityGuid;

	internal ChangeLog m_changes;

	internal StatusingChangeLog(Guid projectGuid, Guid entityGuid, ChangeLog changes)
	{
		m_projectGuid = projectGuid;
		m_entityGuid = entityGuid;
		m_changes = changes;
	}
}
