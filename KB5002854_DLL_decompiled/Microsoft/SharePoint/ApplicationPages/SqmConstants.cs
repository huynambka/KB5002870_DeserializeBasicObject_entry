namespace Microsoft.SharePoint.ApplicationPages;

internal class SqmConstants
{
	public const uint c_cbSectionHeader = 8u;

	public const uint c_SqmHeaderSize = 120u;

	public const uint c_cbDatapointEntry = 12u;

	public const uint c_cbStreamHeader = 12u;

	public const uint c_cbStreamEntry = 4u;

	public const uint c_cbTicks = 4u;

	public const uint c_cbMinRequestLength = 120u;

	public const uint c_cbMaxRequestLength = 262144u;

	public const uint c_cMaxStreamWidth = 9u;

	public const uint c_cSizeOfDWORD = 4u;

	public const uint guidEntrySize = 20u;

	public const uint dataPointIDForSessionId = 20001u;

	public const uint dataPointIDForCorrelationId = 20002u;

	public const uint dataPointIDForFlightId = 21001u;
}
