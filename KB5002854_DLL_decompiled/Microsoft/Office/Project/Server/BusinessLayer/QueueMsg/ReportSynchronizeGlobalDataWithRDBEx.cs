using System;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;

[Serializable]
internal class ReportSynchronizeGlobalDataWithRDBEx : ReportingBaseMessage
{
	private ReportingDBSynchronizationPhase Phase;

	internal ReportingDBSynchronizationPhase SynchronizationPhase => Phase;

	internal ReportSynchronizeGlobalDataWithRDBEx(ReportingDBSynchronizationPhase syncPhase, bool isPartOfRefresh)
		: base(MessageAreaType.Epm, Guid.Empty, isPartOfRefresh)
	{
		Phase = syncPhase;
	}

	public override string ToString()
	{
		return string.Concat("Synchronization Phase = '", SynchronizationPhase, "'");
	}
}
