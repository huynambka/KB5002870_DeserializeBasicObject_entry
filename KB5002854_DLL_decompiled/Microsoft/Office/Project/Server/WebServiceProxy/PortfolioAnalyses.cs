using System;
using System.Security.Permissions;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.Interfaces;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.Office.Project.Server.Wcf.Implementation;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Project.Server.WebServiceProxy;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public sealed class PortfolioAnalyses : WcfWorkflowProxyBase<IPortfolioAnalyses>
{
	private IPlatformContext _context;

	private IPortfolioAnalyses Impl => new PortfolioAnalysesImpl(_context, FaultExceptionFactory.ConvertContextErrorsIntoFaultException);

	public OptimizerSolutionDataSet ReadOptimizerSolutionList(Guid analysisUid)
	{
		return Impl.ReadOptimizerSolutionList(analysisUid);
	}

	public OptimizerSolutionDataSet ReadOptimizerSolution(Guid solutionUid)
	{
		return Impl.ReadOptimizerSolution(solutionUid);
	}

	public void QueueDeleteOptimizerSolutions(Guid[] solutionUids, Guid[] jobUids)
	{
		Impl.QueueDeleteOptimizerSolutions(solutionUids, jobUids);
	}

	public void QueueCreateOptimizerSolution(Guid analysisUid, OptimizerSolutionDataSet solutionDS, Guid jobUid)
	{
		Impl.QueueCreateOptimizerSolution(analysisUid, solutionDS, jobUid);
	}

	public AnalysisDataSet ReadAnalysis(Guid analysisUid)
	{
		return Impl.ReadAnalysis(analysisUid);
	}

	public AnalysisDataSet ReadAnalysisList()
	{
		return Impl.ReadAnalysisList();
	}

	public OptimizerDependencyDataSet CreateDependency(OptimizerDependencyDataSet dependencyDataSet)
	{
		return Impl.CreateDependency(dependencyDataSet);
	}

	public OptimizerDependencyDataSet ReadDependency(Guid dependencyUid)
	{
		return Impl.ReadDependency(dependencyUid);
	}

	public void DeleteDependencies(Guid[] dependencyUids)
	{
		Impl.DeleteDependencies(dependencyUids);
	}

	public OptimizerDependencyDataSet UpdateDependency(OptimizerDependencyDataSet dependencyDataSet)
	{
		return Impl.UpdateDependency(dependencyDataSet);
	}

	public OptimizerDependencyDataSet ReadDependencyList()
	{
		return Impl.ReadDependencyList();
	}

	public PlannerSolutionDataSet ReadPlannerSolutionList(Guid parentSolutionUid)
	{
		return Impl.ReadPlannerSolutionList(parentSolutionUid);
	}

	public PlannerSolutionDataSet ReadPlannerSolution(Guid solutionUid)
	{
		return Impl.ReadPlannerSolution(solutionUid);
	}

	public void QueueDeletePlannerSolutions(Guid[] solutionUIDs, Guid[] jobUids)
	{
		Impl.QueueDeletePlannerSolutions(solutionUIDs, jobUids);
	}

	public void QueueCreatePlannerSolution(PlannerSolutionDataSet plannerSolutionDataSet, Guid jobUid)
	{
		Impl.QueueCreatePlannerSolution(plannerSolutionDataSet, jobUid);
	}

	public void QueueDeleteAnalyses(Guid[] analysesUIDs, Guid[] jobUids)
	{
		Impl.QueueDeleteAnalyses(analysesUIDs, jobUids);
	}

	public void QueueCreateAnalysis(AnalysisDataSet analysisDataSet, Guid jobUid)
	{
		Impl.QueueCreateAnalysis(analysisDataSet, jobUid);
	}

	public void QueueUpdateAnalysis(AnalysisDataSet analysisDataSet, bool forceRefreshPlannerData, Guid jobUid)
	{
		Impl.QueueUpdateAnalysis(analysisDataSet, forceRefreshPlannerData, jobUid);
	}

	public void CommitOptimizerSolution(Guid solutionUid)
	{
		Impl.CommitOptimizerSolution(solutionUid);
	}

	public void CommitPlannerSolution(Guid solutionUid)
	{
		Impl.CommitPlannerSolution(solutionUid);
	}

	internal PortfolioAnalyses(IPlatformContext context)
	{
		_context = context;
	}
}
