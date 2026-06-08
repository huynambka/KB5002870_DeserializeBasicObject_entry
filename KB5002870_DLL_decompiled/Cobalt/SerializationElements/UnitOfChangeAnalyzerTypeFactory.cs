using System;

namespace Cobalt.SerializationElements;

public static class UnitOfChangeAnalyzerTypeFactory
{
	public static UnitOfChangeAnalyzer CreateInstance(UnitOfChangeAnalyzerType value, UnitOfChangeAnalyzerElement arg0)
	{
		return value switch
		{
			UnitOfChangeAnalyzerType.Root => new RootAnalyzer(arg0), 
			UnitOfChangeAnalyzerType.FilterMax => new FilterMaxAnalyzer(arg0), 
			UnitOfChangeAnalyzerType.FixedChunk => new FixedChunkAnalyzer(arg0), 
			UnitOfChangeAnalyzerType.SingleChunk => new SingleChunkAnalyzer(arg0), 
			UnitOfChangeAnalyzerType.Zip => new ZipIncrementalAnalyzer(arg0), 
			_ => throw new ArgumentException(), 
		};
	}

	public static UnitOfChangeAnalyzerType GetTypeId(Type type)
	{
		if (type == typeof(RootAnalyzer))
		{
			return UnitOfChangeAnalyzerType.Root;
		}
		if (type == typeof(FilterMaxAnalyzer))
		{
			return UnitOfChangeAnalyzerType.FilterMax;
		}
		if (type == typeof(FixedChunkAnalyzer))
		{
			return UnitOfChangeAnalyzerType.FixedChunk;
		}
		if (type == typeof(SingleChunkAnalyzer))
		{
			return UnitOfChangeAnalyzerType.SingleChunk;
		}
		if (type == typeof(ZipIncrementalAnalyzer))
		{
			return UnitOfChangeAnalyzerType.Zip;
		}
		throw new ArgumentException();
	}

	public static UnitOfChangeAnalyzerType GetTypeId(UnitOfChangeAnalyzer obj)
	{
		if (obj is RootAnalyzer)
		{
			return UnitOfChangeAnalyzerType.Root;
		}
		if (obj is FilterMaxAnalyzer)
		{
			return UnitOfChangeAnalyzerType.FilterMax;
		}
		if (obj is FixedChunkAnalyzer)
		{
			return UnitOfChangeAnalyzerType.FixedChunk;
		}
		if (obj is SingleChunkAnalyzer)
		{
			return UnitOfChangeAnalyzerType.SingleChunk;
		}
		if (obj is ZipIncrementalAnalyzer)
		{
			return UnitOfChangeAnalyzerType.Zip;
		}
		throw new ArgumentException();
	}

	public static Type EnumToType(UnitOfChangeAnalyzerType value)
	{
		return value switch
		{
			UnitOfChangeAnalyzerType.Root => typeof(RootAnalyzer), 
			UnitOfChangeAnalyzerType.FilterMax => typeof(FilterMaxAnalyzer), 
			UnitOfChangeAnalyzerType.FixedChunk => typeof(FixedChunkAnalyzer), 
			UnitOfChangeAnalyzerType.SingleChunk => typeof(SingleChunkAnalyzer), 
			UnitOfChangeAnalyzerType.Zip => typeof(ZipIncrementalAnalyzer), 
			_ => throw new ArgumentException(), 
		};
	}
}
