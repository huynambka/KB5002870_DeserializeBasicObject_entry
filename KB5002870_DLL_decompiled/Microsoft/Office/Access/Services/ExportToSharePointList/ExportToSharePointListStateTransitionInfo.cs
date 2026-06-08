namespace Microsoft.Office.Access.Services.ExportToSharePointList;

internal class ExportToSharePointListStateTransitionInfo
{
	public ExportToSharePointListStatus CurrentState { get; private set; }

	public ExportToSharePointListOperation OperationForState { get; private set; }

	public ExportToSharePointListStatus NextStateForSuccess { get; private set; }

	public ExportToSharePointListStatus NextStateForFail { get; private set; }

	public bool StateValidToContinue { get; private set; }

	public bool StateBreakBeforeContinue { get; private set; }

	public bool StateToRemoveWorkItem { get; private set; }

	public int MinutesToSetDeliveryDate { get; private set; }

	internal ExportToSharePointListStateTransitionInfo(ExportToSharePointListStatus currentStatus, ExportToSharePointListOperation operationForState, ExportToSharePointListStatus nextStateForSuccess, ExportToSharePointListStatus nextStateForFail, bool stateValidToContinue, bool stateBreakBeforeContinue, bool stateToRemoveWorkItem, int minutesToSetDeliveryDate)
	{
		CurrentState = currentStatus;
		OperationForState = operationForState;
		NextStateForSuccess = nextStateForSuccess;
		NextStateForFail = nextStateForFail;
		StateValidToContinue = stateValidToContinue;
		StateBreakBeforeContinue = stateBreakBeforeContinue;
		StateToRemoveWorkItem = stateToRemoveWorkItem;
		MinutesToSetDeliveryDate = minutesToSetDeliveryDate;
	}
}
