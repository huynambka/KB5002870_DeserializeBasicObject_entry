using System.Collections.Generic;

namespace Microsoft.SharePoint.Deployment;

internal sealed class LoggerStatistics
{
	internal class FileStats
	{
		public long Count { get; private set; }

		public long TotalSize { get; private set; }

		public long TotalDownloadTime { get; private set; }

		public long TotalCreationTime { get; private set; }

		public void IncrementCount()
		{
			Count++;
		}

		public void IncrementTotalSize(long size)
		{
			TotalSize += size;
		}

		public void IncrementDownloadTime(long time)
		{
			TotalDownloadTime += time;
		}

		public void IncrementCreationTime(long time)
		{
			TotalCreationTime += time;
		}
	}

	internal class ObjectStats
	{
		public long Count { get; private set; }

		public long TotalTime { get; private set; }

		public long AccumulatedVersions { get; private set; }

		public long ObjectsWithVersions { get; private set; }

		public void IncrementCount()
		{
			Count++;
		}

		public void IncrementTotalTime(long time)
		{
			TotalTime += time;
		}

		public void IncrementAccumulatedVersions(long count)
		{
			AccumulatedVersions += count;
			ObjectsWithVersions++;
		}
	}

	private uint m_Errors;

	private uint m_Warnings;

	private uint m_Others;

	private long m_bytesProcessed;

	private Dictionary<string, FileStats> m_FileStatsBySize = new Dictionary<string, FileStats>();

	private Dictionary<string, ObjectStats> m_ObjectStatsByType = new Dictionary<string, ObjectStats>();

	private static Dictionary<int, string> FileSizeBucket = new Dictionary<int, string>
	{
		{ 0, "0-1K" },
		{ 1, "1-10K" },
		{ 2, "10-100K" },
		{ 3, "100K-1M" },
		{ 4, "1-10M" },
		{ 5, "10-100M" },
		{ 6, "100M-1G" },
		{ 7, ">=1G" }
	};

	public uint Errors => m_Errors;

	public uint Warnings => m_Warnings;

	public uint Others => m_Others;

	public uint Total
	{
		get
		{
			uint num = Errors + Warnings;
			if (num < Errors || num < Warnings)
			{
				num = uint.MaxValue;
			}
			uint num2 = num;
			num += Others;
			if (num < Others || num < num2)
			{
				num = uint.MaxValue;
			}
			return num;
		}
	}

	public long ByteProcessed => m_bytesProcessed;

	public long FilesCreated { get; private set; }

	public int ObjectsTotal { get; private set; }

	public int ObjectsProcessed { get; private set; }

	public Dictionary<string, ObjectStats> ObjectStatsByType => m_ObjectStatsByType;

	public Dictionary<string, FileStats> CreatedOrUpdatedFileStatsBySize => m_FileStatsBySize;

	public void IncrementErrors()
	{
		Increment(ref m_Errors);
	}

	public void IncrementWarnings()
	{
		Increment(ref m_Warnings);
	}

	public void IncrementOthers()
	{
		Increment(ref m_Others);
	}

	public void AddToByteProcessed(long bytes)
	{
		m_bytesProcessed += bytes;
	}

	public void IncrementFile()
	{
		FilesCreated++;
	}

	public void SetObjectsTotal(int value)
	{
		ObjectsTotal = value;
	}

	public void SetObjectsProcessed(int value)
	{
		ObjectsProcessed = value;
	}

	public void IncrementFileStats(long processedBytes, long downloadTime, long creationTime)
	{
		IncrementFile();
		AddToByteProcessed(processedBytes);
		string sizeBucket = GetSizeBucket(processedBytes);
		FileStats fileStats = (m_FileStatsBySize.ContainsKey(sizeBucket) ? m_FileStatsBySize[sizeBucket] : new FileStats());
		fileStats.IncrementCount();
		fileStats.IncrementTotalSize(processedBytes);
		fileStats.IncrementCreationTime(creationTime);
		fileStats.IncrementDownloadTime(downloadTime);
		m_FileStatsBySize[sizeBucket] = fileStats;
	}

	public void IncrementObjectStats(string type, long totalTime, bool incrementObjectCount = true)
	{
		ObjectStats objectStats = (m_ObjectStatsByType.ContainsKey(type) ? m_ObjectStatsByType[type] : new ObjectStats());
		if (incrementObjectCount)
		{
			objectStats.IncrementCount();
		}
		objectStats.IncrementTotalTime(totalTime);
		m_ObjectStatsByType[type] = objectStats;
	}

	public void IncrementObjectAccumulatedVersions(string type, long versionCount)
	{
		ObjectStats objectStats = (m_ObjectStatsByType.ContainsKey(type) ? m_ObjectStatsByType[type] : new ObjectStats());
		objectStats.IncrementAccumulatedVersions(versionCount);
		m_ObjectStatsByType[type] = objectStats;
	}

	internal void Reset()
	{
		m_Warnings = 0u;
		m_Errors = 0u;
		m_Others = 0u;
	}

	private static void Increment(ref uint value)
	{
		if (value < uint.MaxValue)
		{
			value++;
		}
	}

	private static string GetSizeBucket(long sizeBytes)
	{
		if (sizeBytes >= 1024)
		{
			return FileSizeBucket[GetSizeBucketKB(sizeBytes / 1024, 1)];
		}
		return FileSizeBucket[0];
	}

	private static int GetSizeBucketKB(long sizeKB, int bucket)
	{
		if (sizeKB >= 10 && bucket != 7)
		{
			return GetSizeBucketKB(sizeKB / 10, ++bucket);
		}
		return bucket;
	}
}
