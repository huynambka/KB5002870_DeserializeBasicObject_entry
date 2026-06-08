using System;

namespace Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;

[Serializable]
internal class WSSSyncMessage
{
	private Guid m_projectUid;

	private bool m_forceFullSync;

	public Guid ProjectUid => m_projectUid;

	public bool ForceFullSync => m_forceFullSync;

	public WSSSyncMessage(Guid projectUid, bool forceFullSync)
	{
		m_projectUid = projectUid;
		m_forceFullSync = forceFullSync;
	}

	public override string ToString()
	{
		return string.Concat("ProjectUid='", ProjectUid, "'. ForceFullSync='", ForceFullSync, "'");
	}
}
