using System;
using System.IO;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.SharePoint.Publishing;

internal class DataFetched
{
	private long bytesFromStart;

	private long bytesFromEnd;

	private long totalDataSize;

	private object lockObject;

	internal long BytesFromStart
	{
		get
		{
			return bytesFromStart;
		}
		set
		{
			bytesFromStart = value;
		}
	}

	internal long BytesFromEnd
	{
		get
		{
			return bytesFromEnd;
		}
		set
		{
			bytesFromEnd = value;
		}
	}

	internal long TotalDataSize
	{
		get
		{
			return totalDataSize;
		}
		set
		{
			totalDataSize = value;
		}
	}

	internal DataFetched(long dataSize)
	{
		lockObject = new object();
		totalDataSize = dataSize;
		ULS.SendTraceTag(1651323762u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.VerboseEx, "DataFetched : DataFetched object created with  totalDataSize = {0}.", totalDataSize);
	}

	internal void AddRange(long dataFrom, long dataTo)
	{
		ULS.SendTraceTag(1651323763u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Verbose, "AddRange : Input Parameters : = dataFrom = {0}, dataTo = {1}. Current State of DataFetched. bytesFromStart = {2}, bytesFromEnd {3}, totalDataSize {4}.", dataFrom, dataTo, bytesFromStart, bytesFromEnd, totalDataSize);
		if (dataFrom > dataTo)
		{
			throw new ArgumentException("dataFrom > dataTo");
		}
		checked
		{
			long num = 1 + dataTo - dataFrom;
			lock (lockObject)
			{
				if (dataFrom == bytesFromStart)
				{
					bytesFromStart += num;
					ULS.SendTraceTag(1651323764u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Verbose, "AddRange : Data added from start. New value for bytesFromStart = {0}", bytesFromStart);
					return;
				}
				if (totalDataSize - bytesFromEnd == dataTo + 1)
				{
					bytesFromEnd += num;
					ULS.SendTraceTag(1651323765u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Verbose, "AddRange : Data added from end. New value for bytesFromEnd = {0}", bytesFromEnd);
					return;
				}
				ULS.SendTraceTag(1651323766u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.High, "AddRange : Inconsistent data. totalDataSize ({0}) - bytesFromEnd({1}) != dataTo({2}) + 1", totalDataSize, bytesFromEnd, dataTo);
				throw new InvalidDataException();
			}
		}
	}

	internal bool CanSeekTo(long dataAt)
	{
		bool result = false;
		long num = checked(totalDataSize - bytesFromEnd);
		if (dataAt <= bytesFromStart || dataAt >= num)
		{
			result = true;
		}
		return result;
	}

	internal bool IsDataRangeFetched(long dataFrom, long dataTo)
	{
		bool flag = false;
		if (dataFrom > dataTo)
		{
			throw new ArgumentException("dataFrom > dataTo");
		}
		if (!IsAllDataFetched())
		{
			long num = checked(totalDataSize - bytesFromEnd);
			if (dataTo < bytesFromStart || dataFrom >= num)
			{
				flag = true;
			}
			ULS.SendTraceTag(1651323767u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.VerboseEx, "Data is available if  : dataTo({0}) < bytesFromStart({1}) or dataFrom({2}) >= dataAvailableFrom({3})", dataTo, bytesFromStart, dataFrom, num);
		}
		else
		{
			flag = true;
		}
		ULS.SendTraceTag(1651323768u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.VerboseEx, "IsDataRangeFetched :isPresent = {0}", flag);
		return flag;
	}

	internal bool IsAllDataFetched()
	{
		bool flag = checked(bytesFromStart + bytesFromEnd) >= totalDataSize;
		ULS.SendTraceTag(1651323769u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.VerboseEx, "IsAllDataFetched : bIsAllDataFetched = {0}", flag);
		return flag;
	}
}
