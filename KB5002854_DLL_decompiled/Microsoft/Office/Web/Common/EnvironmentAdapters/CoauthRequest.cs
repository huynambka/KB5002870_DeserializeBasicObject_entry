namespace Microsoft.Office.Web.Common.EnvironmentAdapters;

public class CoauthRequest
{
	public BaseDocument BaseDoc;

	public CoauthRequestType RequestType;

	public string ClientID;

	public string SchemaLockID;

	public string ExclusiveLockID;

	public uint Timeout;

	public bool ReleaseLockOnConversionFailure;

	public bool AllowFallbackToExclusive;

	public bool DoNotAddToEditorsTable;

	public bool AsEditor;
}
