using System;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.InfoPath.Server.Diagnostics;

internal sealed class InfoPathSqm
{
	internal static SQMDP SqmDPPointIdNone;

	public static void IncrementOne(InfoPathSqmId dataPointId)
	{
		if (ULS.ShouldTrace(ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.High))
		{
			ULS.SendTraceTag(1831957618u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.High, "Incrementing temporary SQM bucket {0}", dataPointId.ToString());
		}
	}

	public static void IncrementOne(SQMDP dpId)
	{
		try
		{
			SQM.DpIncrementOne(dpId);
		}
		catch (DllNotFoundException)
		{
		}
	}

	public static void SetValue(InfoPathSqmId dataPointId, uint value)
	{
		if (ULS.ShouldTrace(ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.High))
		{
			ULS.SendTraceTag(1831957620u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.High, "Setting SQM data value {0} to {1}", dataPointId.ToString(), value);
		}
	}

	public static void SetValue(SQMDP dpID, uint value)
	{
		try
		{
			SQM.SetDpValue(dpID, value);
		}
		catch (DllNotFoundException)
		{
		}
	}

	public static void Increment(InfoPathSqmId dataPointId, uint count)
	{
		if (ULS.ShouldTrace(ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.High))
		{
			ULS.SendTraceTag(1831957622u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.High, "Incrementing temporary SQM bucket {0} by {1}", dataPointId.ToString(), count);
		}
	}

	public static void Increment(SQMDP dpId, uint count)
	{
		try
		{
			SQM.DpIncrement(dpId, count);
		}
		catch (DllNotFoundException)
		{
		}
	}

	public static void SetBitsOr(InfoPathSqmId dataPointId, uint orBits)
	{
		if (ULS.ShouldTrace(ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.High))
		{
			ULS.SendTraceTag(1831957624u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.High, "SetBitsOr bucket {0}", dataPointId.ToString());
		}
	}

	public static void SetBitsOr(SQMDP dpId, uint bitsOrValue)
	{
		try
		{
			SQM.SetDpBitsOr(dpId, bitsOrValue);
		}
		catch (DllNotFoundException)
		{
		}
	}

	public static void SetIfMax(InfoPathSqmId dataPointId, ulong value)
	{
		if (ULS.ShouldTrace(ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.High))
		{
			ULS.SendTraceTag(1831957626u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.High, "SetIfMax bucket {0}", dataPointId.ToString());
		}
	}

	public static void SetIfMax(SQMDP dpId, uint value)
	{
		try
		{
			SQM.SetDpIfMax(dpId, value);
		}
		catch (DllNotFoundException)
		{
		}
	}

	public static void SetIfMin(InfoPathSqmId dataPointId, uint value)
	{
		if (ULS.ShouldTrace(ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.High))
		{
			ULS.SendTraceTag(1831957809u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.High, "SetIfMin bucket {0}", dataPointId.ToString());
		}
	}

	public static void SetIfMin(SQMDP dpId, uint value)
	{
		try
		{
			SQM.SetDpIfMin(dpId, value);
		}
		catch (DllNotFoundException)
		{
		}
	}

	public static void AddToAvg(InfoPathSqmId dataPointId, uint value)
	{
		if (ULS.ShouldTrace(ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.High))
		{
			ULS.SendTraceTag(1831957811u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.High, "AddToAvg bucket {0}", dataPointId.ToString());
		}
	}

	public static void AddToAvg(SQMDP dpId, uint value)
	{
		try
		{
			SQM.AddToAvgDp(dpId, value);
		}
		catch (DllNotFoundException)
		{
		}
	}

	public static bool SetStreamParameters(InfoPathSqmId dataPointId, uint maxElements, bool preAllocMax, ushort width, SQM.StreamType type)
	{
		if (ULS.ShouldTrace(ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.High))
		{
			ULS.SendTraceTag(1831957813u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.High, "SetStreamParameters bucket {0}", dataPointId.ToString());
		}
		return true;
	}

	public static void AddToStream(InfoPathSqmId dataPointId, uint value)
	{
		if (ULS.ShouldTrace(ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.High))
		{
			ULS.SendTraceTag(1831957815u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.High, "AddToStream bucket {0}", dataPointId.ToString());
		}
	}

	public static void AddToStream(InfoPathSqmId dataPointId, uint valueA, uint valueB)
	{
		if (ULS.ShouldTrace(ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.High))
		{
			ULS.SendTraceTag(1831957817u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.High, "AddToStream bucket {0}", dataPointId.ToString());
		}
	}

	public static void AddToStream(InfoPathSqmId dataPointId, uint valueA, uint valueB, uint valueC)
	{
		if (ULS.ShouldTrace(ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.High))
		{
			ULS.SendTraceTag(1831957858u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.High, "AddToStream bucket {0}", dataPointId.ToString());
		}
	}

	public static bool SetStreamParameters(SQMDP dpID, uint maxElements, bool preAllocMax, ushort width, SQM.StreamType type)
	{
		try
		{
			return SQM.SetStreamParameters(dpID, maxElements, preAllocMax, width, type);
		}
		catch (DllNotFoundException)
		{
			return false;
		}
	}

	public static void AddToStream(SQMDP dpId, uint value)
	{
		try
		{
			SQM.AddTo1WideStream(dpId, value);
		}
		catch (DllNotFoundException)
		{
		}
	}

	public static void AddToStream(SQMDP dpId, uint valueA, uint valueB)
	{
		try
		{
			SQM.AddTo2WideStream(dpId, valueA, valueB);
		}
		catch (DllNotFoundException)
		{
		}
	}

	public static void AddToStream(SQMDP dpId, uint valueA, uint valueB, uint valueC)
	{
		try
		{
			SQM.AddTo3WideStream(dpId, valueA, valueB, valueC);
		}
		catch (DllNotFoundException)
		{
		}
	}

	public static void IncrementInfoPathSqmBucketCounter(SqmBucketData<InfoPathSqmId>[] bucketData, ulong value)
	{
		InfoPathSqmId infoPathSqmId = InfoPathSqmId.NotFound;
		for (int num = bucketData.Length - 1; num >= 0; num--)
		{
			if (value >= bucketData[num].bucketStart)
			{
				infoPathSqmId = bucketData[num].dataPointId;
				break;
			}
		}
		if (infoPathSqmId != InfoPathSqmId.NotFound)
		{
			IncrementOne(infoPathSqmId);
		}
	}

	public static void IncrementBucketCounter(SqmBucketData<SQMDP>[] bucketData, ulong value)
	{
		SQMDP sQMDP = (SQMDP)0;
		for (int num = bucketData.Length - 1; num >= 0; num--)
		{
			if (value >= bucketData[num].bucketStart)
			{
				sQMDP = bucketData[num].dataPointId;
				break;
			}
		}
		if (sQMDP != 0)
		{
			IncrementOne(sQMDP);
		}
	}

	private InfoPathSqm()
	{
	}
}
