using System.ComponentModel;

namespace Microsoft.ProjectServer.Client;

[EditorBrowsable(EditorBrowsableState.Never)]
public static class ProjectPropertyNames
{
	public const string ApprovedEnd = "ApprovedEnd";

	public const string ApprovedStart = "ApprovedStart";

	public const string CalculateActualCosts = "CalculateActualCosts";

	public const string CalculatesActualCosts = "CalculatesActualCosts";

	public const string CheckedOutDate = "CheckedOutDate";

	public const string CheckOutDescription = "CheckOutDescription";

	public const string CheckOutId = "CheckOutId";

	public const string CreatedDate = "CreatedDate";

	public const string CriticalSlackLimit = "CriticalSlackLimit";

	public const string DefaultFinishTime = "DefaultFinishTime";

	public const string DefaultOvertimeRateUnits = "DefaultOvertimeRateUnits";

	public const string DefaultStandardRateUnits = "DefaultStandardRateUnits";

	public const string DefaultStartTime = "DefaultStartTime";

	public const string HasMppPendingImport = "HasMppPendingImport";

	public const string HonorConstraints = "HonorConstraints";

	public const string Id = "Id";

	public const string IsCheckedOut = "IsCheckedOut";

	public const string LastPublishedDate = "LastPublishedDate";

	public const string LastSavedDate = "LastSavedDate";

	public const string MoveActualIfLater = "MoveActualIfLater";

	public const string MoveActualToStatus = "MoveActualToStatus";

	public const string MoveRemainingIfEarlier = "MoveRemainingIfEarlier";

	public const string MoveRemainingToStatus = "MoveRemainingToStatus";

	public const string MultipleCriticalPaths = "MultipleCriticalPaths";

	public const string OptimizerDecision = "OptimizerDecision";

	public const string PercentComplete = "PercentComplete";

	public const string PlannerDecision = "PlannerDecision";

	public const string ProjectSiteUrl = "ProjectSiteUrl";

	public const string ProjectType = "ProjectType";

	public const string SplitInProgress = "SplitInProgress";

	public const string SpreadActualCostsToStatus = "SpreadActualCostsToStatus";

	public const string SpreadPercentCompleteToStatus = "SpreadPercentCompleteToStatus";

	public const string SummaryTaskId = "SummaryTaskId";

	public const string TaskListId = "TaskListId";
}
