using System;
using System.ServiceModel;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Server.Interfaces;

[ServiceContract(Namespace = "http://schemas.microsoft.com/office/project/server/webservices/PortfolioAnalyses/", Name = "PortfolioAnalyses")]
[XmlSerializerFormat(Style = OperationFormatStyle.Document)]
public interface IPortfolioAnalyses
{
	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PortfolioAnalyses/ReadOptimizerSolutionList", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PortfolioAnalyses/ReadOptimizerSolutionListResponse")]
	OptimizerSolutionDataSet ReadOptimizerSolutionList(Guid analysisUid);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PortfolioAnalyses/ReadOptimizerSolution", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PortfolioAnalyses/ReadOptimizerSolutionResponse")]
	OptimizerSolutionDataSet ReadOptimizerSolution(Guid solutionUid);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PortfolioAnalyses/QueueDeleteOptimizerSolutions", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PortfolioAnalyses/QueueDeleteOptimizerSolutionsResponse")]
	void QueueDeleteOptimizerSolutions(Guid[] solutionUids, Guid[] jobUids);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PortfolioAnalyses/QueueCreateOptimizerSolution", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PortfolioAnalyses/QueueCreateOptimizerSolutionResponse")]
	void QueueCreateOptimizerSolution(Guid analysisUid, OptimizerSolutionDataSet solutionDS, Guid jobUid);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PortfolioAnalyses/ReadAnalysis", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PortfolioAnalyses/ReadAnalysisResponse")]
	AnalysisDataSet ReadAnalysis(Guid analysisUid);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PortfolioAnalyses/ReadAnalysisList", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PortfolioAnalyses/ReadAnalysisListResponse")]
	AnalysisDataSet ReadAnalysisList();

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PortfolioAnalyses/CreateDependency", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PortfolioAnalyses/CreateDependencyResponse")]
	OptimizerDependencyDataSet CreateDependency(OptimizerDependencyDataSet dependencyDataSet);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PortfolioAnalyses/ReadDependency", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PortfolioAnalyses/ReadDependencyResponse")]
	OptimizerDependencyDataSet ReadDependency(Guid dependencyUid);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PortfolioAnalyses/DeleteDependencies", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PortfolioAnalyses/DeleteDependenciesResponse")]
	void DeleteDependencies(Guid[] dependencyUids);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PortfolioAnalyses/UpdateDependency", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PortfolioAnalyses/UpdateDependencyResponse")]
	OptimizerDependencyDataSet UpdateDependency(OptimizerDependencyDataSet dependencyDataSet);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PortfolioAnalyses/ReadDependencyList", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PortfolioAnalyses/ReadDependencyListResponse")]
	OptimizerDependencyDataSet ReadDependencyList();

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PortfolioAnalyses/ReadPlannerSolutionList", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PortfolioAnalyses/ReadPlannerSolutionListResponse")]
	PlannerSolutionDataSet ReadPlannerSolutionList(Guid parentSolutionUid);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PortfolioAnalyses/ReadPlannerSolution", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PortfolioAnalyses/ReadPlannerSolutionResponse")]
	PlannerSolutionDataSet ReadPlannerSolution(Guid solutionUid);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PortfolioAnalyses/QueueDeletePlannerSolutions", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PortfolioAnalyses/QueueDeletePlannerSolutionsResponse")]
	void QueueDeletePlannerSolutions(Guid[] solutionUIDs, Guid[] jobUids);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PortfolioAnalyses/QueueCreatePlannerSolution", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PortfolioAnalyses/QueueCreatePlannerSolutionResponse")]
	void QueueCreatePlannerSolution(PlannerSolutionDataSet plannerSolutionDataSet, Guid jobUid);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PortfolioAnalyses/QueueDeleteAnalyses", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PortfolioAnalyses/QueueDeleteAnalysesResponse")]
	void QueueDeleteAnalyses(Guid[] analysesUIDs, Guid[] jobUids);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PortfolioAnalyses/QueueCreateAnalysis", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PortfolioAnalyses/QueueCreateAnalysisResponse")]
	void QueueCreateAnalysis(AnalysisDataSet analysisDataSet, Guid jobUid);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PortfolioAnalyses/QueueUpdateAnalysis", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PortfolioAnalyses/QueueUpdateAnalysisResponse")]
	void QueueUpdateAnalysis(AnalysisDataSet analysisDataSet, bool forceRefreshPlannerData, Guid jobUid);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PortfolioAnalyses/CommitOptimizerSolution", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PortfolioAnalyses/CommitOptimizerSolutionResponse")]
	void CommitOptimizerSolution(Guid solutionUid);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PortfolioAnalyses/CommitPlannerSolution", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PortfolioAnalyses/CommitPlannerSolutionResponse")]
	void CommitPlannerSolution(Guid solutionUid);
}
