using System;
using Microsoft.Office.Project.Server.BusinessLayer;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Server.Webservice;

[WebServiceClass("PortfolioAnalyses")]
public interface IOptimizer
{
	[BusinessObjectName("Optimizer")]
	[PSIWebMethod("ReadOptimizerSolutionList", "ManagePortfolioAnalyses", IsReadOnlySafeMethod = true)]
	OptimizerSolutionDataSet ReadOptimizerSolutionList(Guid analysisUid);

	[BusinessObjectName("Optimizer")]
	[PSIWebMethod("ReadOptimizerSolution", "ManagePortfolioAnalyses", IsReadOnlySafeMethod = true)]
	OptimizerSolutionDataSet ReadOptimizerSolution(Guid solutionUid);

	[BusinessObjectName("Optimizer")]
	[PSIWebMethod("QueueDeleteOptimizerSolutions", "ManagePortfolioAnalyses")]
	void QueueDeleteOptimizerSolutions(Guid[] solutionUids, Guid[] jobUids);

	[BusinessObjectName("Optimizer")]
	[InProcessInvocationRequiresSerialization]
	[PSIWebMethod("QueueCreateOptimizerSolution", "ManagePortfolioAnalyses")]
	void QueueCreateOptimizerSolution(Guid analysisUid, OptimizerSolutionDataSet solutionDS, Guid jobUid);

	[AuditInfo(/*Could not decode attribute arguments.*/)]
	[BusinessObjectName("Optimizer")]
	[PSIWebMethod("ReadAnalysis", "ManagePortfolioAnalyses", IsReadOnlySafeMethod = true)]
	AnalysisDataSet ReadAnalysis(Guid analysisUid);

	[AuditInfo(/*Could not decode attribute arguments.*/)]
	[BusinessObjectName("Optimizer")]
	[PSIWebMethod("ReadAnalysisList", "ManagePortfolioAnalyses", IsReadOnlySafeMethod = true)]
	AnalysisDataSet ReadAnalysisList();

	[BusinessObjectName("Optimizer")]
	[InProcessInvocationRequiresSerialization]
	[PSIWebMethod("CreateDependency", "ManagePortfolioAnalyses")]
	OptimizerDependencyDataSet CreateDependency(OptimizerDependencyDataSet dependencyDataSet);

	[BusinessObjectName("Optimizer")]
	[PSIWebMethod("ReadDependency", "ManagePortfolioAnalyses", IsReadOnlySafeMethod = true)]
	OptimizerDependencyDataSet ReadDependency(Guid dependencyUid);

	[BusinessObjectName("Optimizer")]
	[PSIWebMethod("DeleteDependencies", "ManagePortfolioAnalyses")]
	void DeleteDependencies(Guid[] dependencyUids);

	[BusinessObjectName("Optimizer")]
	[InProcessInvocationRequiresSerialization]
	[PSIWebMethod("UpdateDependency", "ManagePortfolioAnalyses")]
	OptimizerDependencyDataSet UpdateDependency(OptimizerDependencyDataSet dependencyDataSet);

	[BusinessObjectName("Optimizer")]
	[PSIWebMethod("ReadDependencyList", "ManagePortfolioAnalyses", IsReadOnlySafeMethod = true)]
	OptimizerDependencyDataSet ReadDependencyList();

	[BusinessObjectName("Optimizer")]
	[PSIWebMethod("ReadPlannerSolutionList", "ManagePortfolioAnalyses", IsReadOnlySafeMethod = true)]
	PlannerSolutionDataSet ReadPlannerSolutionList(Guid parentSolutionUid);

	[BusinessObjectName("Optimizer")]
	[PSIWebMethod("ReadPlannerSolution", "ManagePortfolioAnalyses", IsReadOnlySafeMethod = true)]
	PlannerSolutionDataSet ReadPlannerSolution(Guid solutionUid);

	[BusinessObjectName("Optimizer")]
	[PSIWebMethod("QueueDeletePlannerSolutions", "ManagePortfolioAnalyses")]
	void QueueDeletePlannerSolutions(Guid[] solutionUIDs, Guid[] jobUids);

	[BusinessObjectName("Optimizer")]
	[InProcessInvocationRequiresSerialization]
	[PSIWebMethod("QueueCreatePlannerSolution", "ManagePortfolioAnalyses")]
	void QueueCreatePlannerSolution(PlannerSolutionDataSet plannerSolutionDataSet, Guid jobUid);

	[BusinessObjectName("Optimizer")]
	[PSIWebMethod("QueueDeleteAnalyses", "ManagePortfolioAnalyses")]
	void QueueDeleteAnalyses(Guid[] analysesUIDs, Guid[] jobUids);

	[BusinessObjectName("Optimizer")]
	[InProcessInvocationRequiresSerialization]
	[PSIWebMethod("QueueCreateAnalysis", "ManagePortfolioAnalyses")]
	void QueueCreateAnalysis(AnalysisDataSet analysisDataSet, Guid jobUid);

	[BusinessObjectName("Optimizer")]
	[InProcessInvocationRequiresSerialization]
	[PSIWebMethod("QueueUpdateAnalysis", "ManagePortfolioAnalyses")]
	void QueueUpdateAnalysis(AnalysisDataSet analysisDataSet, bool forceRefreshPlannerData, Guid jobUid);

	[BusinessObjectName("Optimizer")]
	[PSIWebMethod("CommitOptimizerSolution", "ManagePortfolioAnalyses")]
	void CommitOptimizerSolution(Guid solutionUid);

	[BusinessObjectName("Optimizer")]
	[PSIWebMethod("CommitPlannerSolution", "ManagePortfolioAnalyses")]
	void CommitPlannerSolution(Guid solutionUid);
}
