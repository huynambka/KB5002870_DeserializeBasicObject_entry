using Microsoft.Office.Server.Search.Administration;

namespace Microsoft.Office.Server.Search.Analytics;

internal class AnalyticsCrc
{
	private readonly CrcComputation crc;

	public AnalyticsCrc()
	{
		crc = new CrcComputation();
		crc.InitInternalTables();
	}

	internal int GetHash(string text)
	{
		if (string.IsNullOrEmpty(text))
		{
			return 0;
		}
		uint num = crc.Crc32(text);
		return (int)(num & 0x7FFFFFFF);
	}
}
