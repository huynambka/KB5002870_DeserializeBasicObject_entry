namespace Microsoft.Office.SecureStoreService.Server;

internal static class AuditManager
{
	private static ISecureStoreAuditProvider provider = new SecureStoreAuditProvider();

	public static ISecureStoreAuditProvider AuditProvider => provider;
}
