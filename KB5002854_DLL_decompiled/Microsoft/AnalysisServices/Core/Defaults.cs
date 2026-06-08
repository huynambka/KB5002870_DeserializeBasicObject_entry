namespace Microsoft.AnalysisServices.Core;

internal static class Defaults
{
	public const AnnotationVisibility Annotation_Visibility = AnnotationVisibility.None;

	public const PermissionSet ClrAssembly_PermissionSet = PermissionSet.Safe;

	public const ClrAssemblyFileType ClrAssemblyFile_Type = ClrAssemblyFileType.Main;

	public const bool Database_Visible = true;

	public const int Database_ProcessingPriority = 0;

	public const ReadWriteMode Database_ReadWriteMode = ReadWriteMode.ReadWrite;

	public const StorageEngineUsed Database_StorageEngineUsed = StorageEngineUsed.Traditional;

	public const int Database_CompatibilityLevel = 1050;

	public const DirectQueryMode Database_DirectQueryMode = DirectQueryMode.InMemory;

	public const bool DatabasePermission_Administer = false;

	public const long ErrorConfiguration_KeyErrorLimit = 0L;

	public const KeyErrorAction ErrorConfiguration_KeyErrorAction = KeyErrorAction.ConvertToUnknown;

	public const KeyErrorLimitAction ErrorConfiguration_KeyErrorLimitAction = KeyErrorLimitAction.StopProcessing;

	public const ErrorOption ErrorConfiguration_KeyNotFound = ErrorOption.ReportAndContinue;

	public const ErrorOption ErrorConfiguration_KeyDuplicate = ErrorOption.IgnoreError;

	public const ErrorOption ErrorConfiguration_NullKeyConvertedToUnknown = ErrorOption.IgnoreError;

	public const ErrorOption ErrorConfiguration_NullKeyNotAllowed = ErrorOption.ReportAndContinue;

	public const ErrorOption ErrorConfiguration_CalculationError = ErrorOption.IgnoreError;

	public const ImpersonationMode ImpersonationInfo_ImpersonationMode = ImpersonationMode.Default;

	public const ImpersonationInfoSecurity ImpersonationInfo_ImpersonationInfoSecurity = ImpersonationInfoSecurity.Unchanged;

	public const ServerEdition Server_Edition = ServerEdition.Standard;

	public const long Server_EditionID = -1L;

	public const ServerMode Server_ServerMode = ServerMode.Default;

	public const ServerLocation Server_ServerLocation = ServerLocation.OnPremise;

	public const int Server_Unknown_DefaultCompatibilityLevel = 0;

	public const bool ServerProperty_RequiresRestart = false;

	public const bool ServerProperty_IsReadOnly = false;

	public const bool ServerProperty_DisplayFlag = true;

	public const ServerPropertyCategory ServerProperty_Category = ServerPropertyCategory.Basic;

	public const bool Trace_LogFileAppend = true;

	public const bool Trace_Audit = false;

	public const bool Trace_LogFileRollover = false;

	public const bool Trace_AutoRestart = false;
}
