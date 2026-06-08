using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace Microsoft.Office.Access.Services.ExportToSharePointList;

internal static class ExportToSharePointListStateTransitionTable
{
	private const bool StateValidToContinueTrue = true;

	private const bool StateValidToContinueFalse = false;

	private const bool StateToRemoveWorkItemTrue = true;

	private const bool StateToRemoveWorkItemFalse = false;

	private const bool StateBreakBeforeContinueTrue = true;

	private const bool StateBreakBeforeContinueFalse = false;

	private static Dictionary<ExportToSharePointListStatus, ExportToSharePointListStateTransitionInfo> stateTransitionTable = new Dictionary<ExportToSharePointListStatus, ExportToSharePointListStateTransitionInfo>
	{
		{
			ExportToSharePointListStatus.Unknown,
			new ExportToSharePointListStateTransitionInfo(ExportToSharePointListStatus.Unknown, ExportToSharePointListOperation.Unknown, ExportToSharePointListStatus.Unknown, ExportToSharePointListStatus.Unknown, stateValidToContinue: false, stateBreakBeforeContinue: false, stateToRemoveWorkItem: true, 0)
		},
		{
			ExportToSharePointListStatus.Created,
			new ExportToSharePointListStateTransitionInfo(ExportToSharePointListStatus.Created, ExportToSharePointListOperation.PrepareSharePointLists, ExportToSharePointListStatus.Created_PrepareFields, ExportToSharePointListStatus.ExportFailed, stateValidToContinue: true, stateBreakBeforeContinue: false, stateToRemoveWorkItem: false, 0)
		},
		{
			ExportToSharePointListStatus.Created_PrepareFields,
			new ExportToSharePointListStateTransitionInfo(ExportToSharePointListStatus.Created_PrepareFields, ExportToSharePointListOperation.PrepareSharePointFields, ExportToSharePointListStatus.ExportStarted, ExportToSharePointListStatus.ExportFailed, stateValidToContinue: true, stateBreakBeforeContinue: false, stateToRemoveWorkItem: false, 60)
		},
		{
			ExportToSharePointListStatus.ExportStarted,
			new ExportToSharePointListStateTransitionInfo(ExportToSharePointListStatus.ExportStarted, ExportToSharePointListOperation.PerformImageExport, ExportToSharePointListStatus.ExportStarted_AppData, ExportToSharePointListStatus.ExportFailed, stateValidToContinue: true, stateBreakBeforeContinue: false, stateToRemoveWorkItem: false, 60)
		},
		{
			ExportToSharePointListStatus.ExportStarted_AppData,
			new ExportToSharePointListStateTransitionInfo(ExportToSharePointListStatus.ExportStarted_AppData, ExportToSharePointListOperation.PerformDataExport, ExportToSharePointListStatus.ExportDataCompleted, ExportToSharePointListStatus.ExportFailed, stateValidToContinue: true, stateBreakBeforeContinue: false, stateToRemoveWorkItem: false, 60)
		},
		{
			ExportToSharePointListStatus.ExportDataCompleted,
			new ExportToSharePointListStateTransitionInfo(ExportToSharePointListStatus.ExportDataCompleted, ExportToSharePointListOperation.PerformLookupWrapup, ExportToSharePointListStatus.ExportDataCompleted_SwitchIndex, ExportToSharePointListStatus.ExportFailed, stateValidToContinue: true, stateBreakBeforeContinue: false, stateToRemoveWorkItem: false, 60)
		},
		{
			ExportToSharePointListStatus.ExportDataCompleted_SwitchIndex,
			new ExportToSharePointListStateTransitionInfo(ExportToSharePointListStatus.ExportDataCompleted_SwitchIndex, ExportToSharePointListOperation.PerformIndexWrapup, ExportToSharePointListStatus.ExportWrapupCompleted, ExportToSharePointListStatus.ExportFailed, stateValidToContinue: true, stateBreakBeforeContinue: false, stateToRemoveWorkItem: false, 60)
		},
		{
			ExportToSharePointListStatus.ExportWrapupCompleted,
			new ExportToSharePointListStateTransitionInfo(ExportToSharePointListStatus.ExportWrapupCompleted, ExportToSharePointListOperation.FinishExport, ExportToSharePointListStatus.ExportFinished, ExportToSharePointListStatus.ExportFailed, stateValidToContinue: true, stateBreakBeforeContinue: false, stateToRemoveWorkItem: false, 60)
		},
		{
			ExportToSharePointListStatus.ExportFailed,
			new ExportToSharePointListStateTransitionInfo(ExportToSharePointListStatus.ExportFailed, ExportToSharePointListOperation.CompleteExportWithFailure, ExportToSharePointListStatus.ExportFinishedWithError, ExportToSharePointListStatus.ExportFinishedWithError, stateValidToContinue: true, stateBreakBeforeContinue: false, stateToRemoveWorkItem: false, 60)
		},
		{
			ExportToSharePointListStatus.ExportFinished,
			new ExportToSharePointListStateTransitionInfo(ExportToSharePointListStatus.ExportFinished, ExportToSharePointListOperation.NoOperation, ExportToSharePointListStatus.WorkItemReadyToCleanUp, ExportToSharePointListStatus.WorkItemReadyToCleanUp, stateValidToContinue: true, stateBreakBeforeContinue: true, stateToRemoveWorkItem: false, 360)
		},
		{
			ExportToSharePointListStatus.ExportFinishedWithError,
			new ExportToSharePointListStateTransitionInfo(ExportToSharePointListStatus.ExportFinishedWithError, ExportToSharePointListOperation.NoOperation, ExportToSharePointListStatus.WorkItemReadyToCleanUp, ExportToSharePointListStatus.WorkItemReadyToCleanUp, stateValidToContinue: true, stateBreakBeforeContinue: true, stateToRemoveWorkItem: false, 1440)
		},
		{
			ExportToSharePointListStatus.WorkItemReadyToCleanUp,
			new ExportToSharePointListStateTransitionInfo(ExportToSharePointListStatus.WorkItemReadyToCleanUp, ExportToSharePointListOperation.NoOperation, ExportToSharePointListStatus.WorkItemReadyToCleanUp, ExportToSharePointListStatus.WorkItemReadyToCleanUp, stateValidToContinue: true, stateBreakBeforeContinue: false, stateToRemoveWorkItem: true, 1440)
		}
	};

	public static ExportToSharePointListStateTransitionInfo GetTransitionInfo(ExportToSharePointListStatus status)
	{
		if (!stateTransitionTable.Keys.Contains(status))
		{
			throw new NotImplementedException(string.Format(CultureInfo.InvariantCulture, "State {0} is not added to ExportToSharePointListStateManager", new object[1] { status.ToString() }));
		}
		return stateTransitionTable[status];
	}
}
