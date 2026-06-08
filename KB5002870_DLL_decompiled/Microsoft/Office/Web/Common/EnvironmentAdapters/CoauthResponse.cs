namespace Microsoft.Office.Web.Common.EnvironmentAdapters;

public class CoauthResponse
{
	public CoauthStatus coauthStatus;

	public LockType lockType;

	public ExclusiveLockReturnReason exclusiveLockReturnReason;

	public CellStorageErrorCode errorCode;

	public string transitionId;
}
