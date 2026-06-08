using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.SharePoint.Publishing;

internal class FileFillerState
{
	private DataFetched fetchedData;

	private int chunkSize;

	private int chunksNeededFromEnd = 3;

	private int chunksFilledFromStart;

	private int chunksFilledFromEnd;

	private int multiplier = 2;

	private int offset = 50;

	internal FileFillerState(long dataSize, int fillerChunkSize)
	{
		fetchedData = new DataFetched(dataSize);
		chunkSize = fillerChunkSize;
		ULS.SendTraceTag(1651323770u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.VerboseEx, "New FileFillerState created with dataSize = {0} chunkSize = {1}", dataSize, chunkSize);
	}

	internal bool GetNextRange(out long bytesFrom, out int length)
	{
		bool flag = false;
		bytesFrom = 0L;
		length = 0;
		checked
		{
			if (!fetchedData.IsAllDataFetched())
			{
				bool flag2 = CalculateIfNextChunkIsFromStart();
				string text = (flag2 ? "start" : "end");
				ULS.SendTraceTag(1651323952u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Verbose, "Fetching data from {0} of file", text);
				if (flag2)
				{
					bytesFrom = fetchedData.BytesFromStart;
					long num = fetchedData.TotalDataSize - fetchedData.BytesFromEnd;
					length = chunkSize;
					if (num - bytesFrom < chunkSize)
					{
						length = (int)(num - bytesFrom);
					}
					chunksFilledFromStart++;
				}
				else
				{
					long num2 = fetchedData.TotalDataSize - fetchedData.BytesFromEnd;
					length = chunkSize;
					if (unchecked(num2 % chunkSize) != 0)
					{
						length = (int)unchecked(num2 % chunkSize);
					}
					bytesFrom = num2 - length;
					chunksFilledFromEnd++;
				}
				flag = true;
			}
			ULS.SendTraceTag(1651323953u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Verbose, "FileFillerState.GetNextRange. The next range to fetch : BytesFrom = {0} Length = {1} RangeAvailable = {2}", bytesFrom, length, flag);
			return flag;
		}
	}

	private bool CalculateIfNextChunkIsFromStart()
	{
		if (chunksFilledFromEnd < chunksNeededFromEnd)
		{
			return chunksFilledFromStart <= checked(offset + chunksFilledFromEnd * multiplier);
		}
		return true;
	}

	internal bool IsAllDataFetched()
	{
		return fetchedData.IsAllDataFetched();
	}

	internal void AddRange(long dataFrom, long dataTo)
	{
		fetchedData.AddRange(dataFrom, dataTo);
	}
}
