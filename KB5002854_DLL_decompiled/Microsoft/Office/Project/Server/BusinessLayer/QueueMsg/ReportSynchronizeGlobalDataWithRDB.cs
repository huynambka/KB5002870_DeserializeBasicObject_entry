using System;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;

[Serializable]
internal class ReportSynchronizeGlobalDataWithRDB
{
	private ReportingDBSynchronizationPhase m_syncPhase;

	internal ReportingDBSynchronizationPhase SynchronizationPhase => m_syncPhase;

	internal ReportSynchronizeGlobalDataWithRDB(ReportingDBSynchronizationPhase syncPhase)
	{
		m_syncPhase = syncPhase;
	}

	public override string ToString()
	{
		return m_syncPhase.ToString();
	}
}
