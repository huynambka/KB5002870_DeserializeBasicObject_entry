using System;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;

[Serializable]
internal class OptimizerSolutionCreateMessage
{
	private OptimizerSolutionDataSet _optimizerSolutionDataSet;

	private Guid _analysisUid;

	private bool _isTemporary;

	public Guid analysisUid => _analysisUid;

	public OptimizerSolutionDataSet optimizerSolutionDataSet => _optimizerSolutionDataSet;

	public bool isTemporary => _isTemporary;

	public OptimizerSolutionCreateMessage(Guid analysisUid, OptimizerSolutionDataSet optimizerSolutionDataSet, bool isTemporary)
	{
		_analysisUid = analysisUid;
		_optimizerSolutionDataSet = optimizerSolutionDataSet;
		_isTemporary = isTemporary;
	}

	public OptimizerSolutionCreateMessage(Guid analysisUid, OptimizerSolutionDataSet optimizerSolutionDataSet)
	{
		_analysisUid = analysisUid;
		_optimizerSolutionDataSet = optimizerSolutionDataSet;
	}
}
