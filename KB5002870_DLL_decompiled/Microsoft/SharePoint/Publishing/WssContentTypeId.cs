namespace Microsoft.SharePoint.Publishing;

internal static class WssContentTypeId
{
	public static SPContentTypeId Document => new SPContentTypeId("0x0101");

	public static SPContentTypeId Item => new SPContentTypeId("0x01");

	public static SPContentTypeId BasicPage => new SPContentTypeId("0x010109");

	public static SPContentTypeId MasterPage => new SPContentTypeId("0x010105");

	public static SPContentTypeId Picture => new SPContentTypeId("0x010102");

	public static SPContentTypeId WebPartPage => new SPContentTypeId("0x01010901");

	public static SPContentTypeId Folder => new SPContentTypeId("0x0120");

	public static SPContentTypeId Discussion => new SPContentTypeId("0x012002");

	public static SPContentTypeId Announcement => new SPContentTypeId("0x0104");

	public static SPContentTypeId Issue => new SPContentTypeId("0x0103");

	public static SPContentTypeId Event => new SPContentTypeId("0x0102");

	public static SPContentTypeId Task => new SPContentTypeId("0x0108");

	public static SPContentTypeId ProductCatalogBase => new SPContentTypeId("0x0100660cf76371114f2ab72bd63111d90458");

	public static SPContentTypeId ProductCatalogWithImage => new SPContentTypeId("0x0100660cf76371114f2ab72bd63111d9045801");
}
