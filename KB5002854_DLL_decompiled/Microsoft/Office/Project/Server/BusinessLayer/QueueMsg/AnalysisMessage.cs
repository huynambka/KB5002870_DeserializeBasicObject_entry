using System;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;

[Serializable]
internal class AnalysisMessage
{
	private AnalysisDataSet _analysisDataSet;

	private Guid _analysisUid;

	private bool _refreshPlannerData;

	public AnalysisDataSet analysisDataSet => _analysisDataSet;

	public Guid analysisUid => _analysisUid;

	public bool forceRefreshPlannerData => _refreshPlannerData;

	public AnalysisMessage(Guid analysisUid)
	{
		_analysisUid = analysisUid;
	}

	public AnalysisMessage(AnalysisDataSet analysisDataSet, bool bForceRefreshPlannerData)
	{
		_analysisDataSet = analysisDataSet;
		_refreshPlannerData = bForceRefreshPlannerData;
	}
}
