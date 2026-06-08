using System;
using System.IO;
using System.Linq;
using System.Threading;
using Microsoft.Ceres.Common.Utils;
using Microsoft.Ceres.Common.Utils.LogFront.ClientApi;
using Microsoft.Ceres.CoreServices.Services.Storage;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Ceres.SearchCore.IndexStorage.Import;
using Microsoft.Ceres.SearchCore.Services.IndexStorage;
using Microsoft.Ceres.SearchCore.Utils;

namespace Microsoft.Ceres.SearchCore.IndexStorage;

internal class IndexStorageService : IIndexStorageServiceInternal, IIndexStorageService
{
	private enum PrepareResult
	{
		Success,
		Progress,
		Failed
	}

	internal const string TestFileName = "testfile";

	internal const int ProbeByteCount = 128;

	internal const int LogIntervalInMinutes = 5;

	internal static readonly TimeSpan SleepTime = TimeSpan.FromSeconds(10.0);

	private readonly ILogFront log;

	private readonly IIndexStorageConfig config;

	private readonly IIndexImportService importService;

	private readonly IStorage storage;

	private readonly ISleeper sleeper;

	public IndexStorageService(IIndexStorageConfig config, IIndexImportService importService, IStorage storage, ISleeper sleeper)
	{
		log = LoggingUtils.GetLoggerFront((LogCategory)0, config.IndexSystem, config.IndexCell);
		this.config = config;
		this.importService = importService;
		this.storage = storage;
		this.sleeper = sleeper;
	}

	public void PrepareStorage()
	{
		PrepareResult prepareResult = PrepareResult.Failed;
		DateTime utcNow = DateTime.UtcNow;
		DateTime utcNow2 = DateTime.UtcNow;
		log.TraceTag(6956097u, "PrepareStorage", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\IndexStorage\\IndexStorageService.cs", 55).Edge().Medium("Start prepare storage", new object[0]);
		while (prepareResult != PrepareResult.Success)
		{
			prepareResult = TryPrepareStorage();
			if (prepareResult != PrepareResult.Success)
			{
				TimeSpan timeSpan = ((prepareResult != PrepareResult.Progress) ? SleepTime : TimeSpan.Zero);
				if ((DateTime.UtcNow - utcNow2).Minutes > 5)
				{
					utcNow2 = DateTime.UtcNow;
					string text = $"Storage is not ready yet, has been waiting for {(DateTime.UtcNow - utcNow).TotalSeconds} seconds.";
					log.TraceTag(6956098u, "PrepareStorage", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\IndexStorage\\IndexStorageService.cs", 68).Edge().Monitorable(text, new object[0]);
					ULS.SendMappedEventTag(6956099u, (ULSEventBase)(object)ULSEvent.eventSearch_IndexStorageNotAvailable, new object[4]
					{
						ULS.LogSourceName,
						config.IndexSystem,
						config.IndexCell,
						text
					});
				}
				log.TraceTag(6903686u, "PrepareStorage", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\IndexStorage\\IndexStorageService.cs", 78).Edge().High("Storage was not ready, sleeping for {0} seconds more.", new object[1] { timeSpan });
				sleeper.Sleep(timeSpan);
			}
		}
		log.TraceTag(6956100u, "PrepareStorage", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\IndexStorage\\IndexStorageService.cs", 84).Edge().Medium("Success prepare storage. Time taken {0} seconds.", new object[1] { (DateTime.UtcNow - utcNow).TotalSeconds });
	}

	private PrepareResult TryPrepareStorage()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Expected O, but got Unknown
		StoragePath val = new StoragePath(config.StoragePath);
		val.ReFSEnabled = config.ReFsEnabled;
		StoragePath val2 = val;
		try
		{
			if (config.HandlesIndexImport)
			{
				importService.MaybeImportIndex(val2);
			}
			if (!storage.ExistsDirectory(val2))
			{
				storage.CreateDirectory(val2);
				log.TraceTag(6956101u, "TryPrepareStorage", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\IndexStorage\\IndexStorageService.cs", 107).Edge().Medium("Created test directory {0}", new object[1] { val2 });
				return PrepareResult.Progress;
			}
			return TryToWriteFileInDirectory(val2);
		}
		catch (ThreadAbortException)
		{
		}
		catch (OutOfMemoryException)
		{
			throw;
		}
		catch (ThreadInterruptedException ex3)
		{
			throw Extensions.PreserveStackTrace((Exception)ex3);
		}
		catch (Exception ex4)
		{
			log.TraceTag(6903687u, "TryPrepareStorage", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\IndexStorage\\IndexStorageService.cs", 127).Edge().High("Storage is not yet ready for index, probe operation failed for path: {0}. Exception: {1}.", new object[2] { config.StoragePath, ex4 });
		}
		return PrepareResult.Failed;
	}

	private PrepareResult TryToWriteFileInDirectory(StoragePath path)
	{
		IStorageInfo[] source = storage.Scan(path, true).ToArray();
		string name = "testfile";
		int num = 0;
		while (source.Any((IStorageInfo fileInfo) => fileInfo.Path.Equals(path.Append(name))))
		{
			name = "testfile" + num++;
		}
		byte[] array = new byte[128];
		for (int num2 = 0; num2 < array.Length; num2++)
		{
			array[num2] = (byte)num2;
		}
		try
		{
			using (Stream stream = storage.OpenWriteStream(path.Append(name)))
			{
				stream.Write(array, 0, array.Length);
			}
			log.TraceTag(6956102u, "TryToWriteFileInDirectory", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\IndexStorage\\IndexStorageService.cs", 159).Edge().Medium("Finish write {0} bytes to {1}.", new object[2]
			{
				128,
				path.Append(name)
			});
			return TryToReadFileInDirectrory(path, name, array);
		}
		catch (IOException ex)
		{
			log.TraceTag(6956103u, "TryToWriteFileInDirectory", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\IndexStorage\\IndexStorageService.cs", 166).Edge().High("IOException while reading file: {0}. Exception: {1}", new object[2]
			{
				path.Append(name),
				ex
			});
			throw Extensions.PreserveStackTrace((Exception)ex);
		}
		finally
		{
			storage.DeleteFile(path.Append(name));
		}
	}

	private PrepareResult TryToReadFileInDirectrory(StoragePath path, string fileName, byte[] expectedContent)
	{
		byte[] array = new byte[expectedContent.Length];
		using (Stream stream = storage.OpenReadStream(path.Append(fileName)))
		{
			if (stream.Length != expectedContent.Length)
			{
				log.TraceTag(6903688u, "TryToReadFileInDirectrory", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\IndexStorage\\IndexStorageService.cs", 185).Edge().High("Expected to find a file of length: {0} at {1}, but length was: {2}.", new object[3] { expectedContent.Length, config.StoragePath, stream.Length });
				return PrepareResult.Failed;
			}
			int num;
			for (int i = 0; i < array.Length; i += num)
			{
				num = stream.Read(array, i, array.Length - i);
				if (num == 0)
				{
					break;
				}
			}
		}
		if (!array.SequenceEqual(expectedContent))
		{
			log.TraceTag(6903689u, "TryToReadFileInDirectrory", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\IndexStorage\\IndexStorageService.cs", 207).Edge().High("Could not read the expected bytes from {0}.", new object[1] { path.Append(fileName) });
			return PrepareResult.Failed;
		}
		log.TraceTag(6956104u, "TryToReadFileInDirectrory", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\IndexStorage\\IndexStorageService.cs", 212).Edge().Medium("Read ok {0} bytes from {1}.", new object[2]
		{
			expectedContent.Length,
			path.Append(fileName)
		});
		return PrepareResult.Success;
	}
}
