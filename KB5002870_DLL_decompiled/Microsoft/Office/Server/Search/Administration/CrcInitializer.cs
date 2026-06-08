namespace Microsoft.Office.Server.Search.Administration;

internal class CrcInitializer
{
	private CrcComputation _crc;

	public CrcComputation Crc => _crc;

	public CrcInitializer()
	{
		_crc = new CrcComputation();
		_crc.InitInternalTables();
	}
}
