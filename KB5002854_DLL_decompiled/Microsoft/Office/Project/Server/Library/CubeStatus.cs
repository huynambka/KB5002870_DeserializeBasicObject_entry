namespace Microsoft.Office.Project.Server.Library;

public class CubeStatus
{
	public enum BuildStage
	{
		Init,
		PreBuildEvent,
		StructDetermine,
		BuildOlapCube,
		PostBuildEvent,
		ProcessOlapCube,
		PostProcessEvent,
		Done
	}

	public enum CbsProcessErrorId
	{
		Success,
		GeneralFailure,
		AmoNotInstalled,
		ASConnectionFailure,
		OlapProcessingFailure,
		MetadataProcessingFailure,
		ASServerLockTimeOut,
		OlapDatabaseSetupFailure,
		ASEntityLimitation,
		CBSCanceledByPreEvent,
		AttemptToOverwrite
	}

	public enum MessageStatus
	{
		Fail,
		Succeed,
		Warning,
		Information
	}

	public enum OlapDatabaseStatus
	{
		NotBuilt,
		Success,
		Failure,
		Processing
	}

	public enum OlapDatabaseErrorReturn
	{
		OlapDbDoesNotExist = -4,
		OlapDbIsDefault,
		InvalidParams,
		ErrorOccured,
		Success
	}

	public enum MessageLevel
	{
		Summary,
		SubLevel,
		ProcessSubLevel,
		ProcessSubLevelHidden
	}
}
