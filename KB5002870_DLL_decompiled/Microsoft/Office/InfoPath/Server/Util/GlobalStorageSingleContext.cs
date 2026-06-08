namespace Microsoft.Office.InfoPath.Server.Util;

internal sealed class GlobalStorageSingleContext : GlobalStorageContext
{
	private const string DefaultWebServiceFormId = "{F888E1A1-20CA-470d-A2F4-498A9ECD1C67}";

	internal GlobalStorageSingleContext()
		: base("{F888E1A1-20CA-470d-A2F4-498A9ECD1C67}")
	{
	}
}
