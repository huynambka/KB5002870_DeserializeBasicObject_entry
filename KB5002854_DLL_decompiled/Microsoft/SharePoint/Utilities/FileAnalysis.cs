using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using Cobalt;
using Cobalt.ProgressReporting;

namespace Microsoft.SharePoint.Utilities;

internal static class FileAnalysis
{
	internal class HealthAnalysisResult
	{
		public DirectAccessFile.FileState FileState { get; private set; }

		public DumpAnalysis Dump { get; private set; }

		public bool? IsDbLengthyHealthy { get; private set; }

		public bool IsHealthy => Dump.IsHealthy;

		public HealthAnalysisResult(DirectAccessFile.FileState fileState, DumpAnalysis dump, bool? isDbLengthyHealthy)
		{
			if (fileState == null)
			{
				throw new ArgumentNullException("fileState");
			}
			if (dump == null)
			{
				throw new ArgumentNullException("dump");
			}
			FileState = fileState;
			Dump = dump;
			IsDbLengthyHealthy = isDbLengthyHealthy;
		}
	}

	internal class FileStateRecoveryResult
	{
		public enum RecoveryResult
		{
			Recovered,
			RecoveredNotCommitted,
			NoRecoveredState,
			GetAllAvailableBlobsFailed,
			StoreDoctorRecoverFailed,
			WriteBackFailed
		}

		public DirectAccessFile.FileState FileState { get; private set; }

		public bool? AlreadyHealthy { get; private set; }

		public bool RecoveryAttempted { get; private set; }

		public RecoveryResult? TheRecoveryResult { get; private set; }

		public StoreDoctor.RecoveredHow? RecoveredHow { get; private set; }

		public ulong? RecoveredFileLength { get; private set; }

		public int CountOfBlobsFromDb { get; private set; }

		public int CountOfBlobsFromDeleted { get; private set; }

		public Exception ExceptionInfo { get; private set; }

		public FileStateRecoveryResult(DirectAccessFile.FileState fileState, bool? alreadyHealthy, bool recoveryAttempted, RecoveryResult? recoveryResult, StoreDoctor.RecoveredHow? recoveredHow, ulong? recoveredFileLength, int countOfBlobsFromDb, int countOfBlobsFromDeleted, Exception exceptionInfo = null)
		{
			FileState = fileState;
			AlreadyHealthy = alreadyHealthy;
			RecoveryAttempted = recoveryAttempted;
			TheRecoveryResult = recoveryResult;
			RecoveredHow = recoveredHow;
			RecoveredFileLength = recoveredFileLength;
			CountOfBlobsFromDb = countOfBlobsFromDb;
			CountOfBlobsFromDeleted = countOfBlobsFromDeleted;
			ExceptionInfo = exceptionInfo;
		}
	}

	private class FilesCsv : IDisposable
	{
		private readonly bool _disposeStream;

		private Stream _stream;

		private StreamReader _reader;

		public FilesCsv(string filepath)
			: this(File.OpenRead(filepath), disposeStream: true)
		{
		}

		public FilesCsv(Stream stream, bool disposeStream)
		{
			_disposeStream = disposeStream;
			_stream = stream;
			_reader = new StreamReader(_stream, Encoding.UTF8);
			string text = _reader.ReadLine();
			if (string.IsNullOrEmpty(text))
			{
				throw new EndOfStreamException();
			}
			string[] first = text.Split(new char[1] { ',' }, StringSplitOptions.None);
			if (!first.SequenceEqual(new string[2] { "SiteId", "DocId" }, StringComparer.OrdinalIgnoreCase))
			{
				throw new IOException("Invalid input headers in CSV");
			}
		}

		public IEnumerable<Tuple<Guid, Guid>> GetSiteAndDocIds()
		{
			if (_reader == null)
			{
				throw new ObjectDisposedException("FilesCsv");
			}
			while (true)
			{
				string text;
				string nextLine = (text = _reader.ReadLine());
				if (text == null)
				{
					break;
				}
				if (!string.IsNullOrWhiteSpace(nextLine))
				{
					string[] values = nextLine.Split(new char[1] { ',' }, StringSplitOptions.None);
					if (values.Length != 2)
					{
						throw new IOException($"Invalid row: {nextLine}");
					}
					if (!Guid.TryParse(values[0], out var siteId))
					{
						throw new IOException($"Invalid SiteId in row: {nextLine}");
					}
					if (!Guid.TryParse(values[1], out var docId))
					{
						throw new IOException($"Invalid DocId in row: {nextLine}");
					}
					yield return new Tuple<Guid, Guid>(siteId, docId);
				}
			}
		}

		public void Dispose()
		{
			if (_stream != null)
			{
				if (_disposeStream)
				{
					_stream.Dispose();
				}
				_stream = null;
			}
			if (_reader != null)
			{
				_reader.Dispose();
				_reader = null;
			}
		}
	}

	private class CsvWriter : IDisposable
	{
		private readonly bool _disposeStream;

		private readonly int _countOfColumns;

		private Stream _stream;

		private StreamWriter _writer;

		public CsvWriter(string filepath, bool disposeStream, params string[] headers)
			: this(File.OpenWrite(filepath), disposeStream, headers)
		{
		}

		public CsvWriter(Stream stream, bool disposeStream, params string[] headers)
		{
			_disposeStream = disposeStream;
			_stream = stream;
			_writer = new StreamWriter(_stream, Encoding.UTF8);
			_writer.WriteLine(string.Join(",", headers));
			_countOfColumns = headers.Length;
		}

		public void Write(params object[] rowValues)
		{
			if (rowValues.Length != _countOfColumns)
			{
				throw new ArgumentOutOfRangeException("rowValues");
			}
			if (_writer == null)
			{
				throw new ObjectDisposedException("CsvWriter");
			}
			_writer.WriteLine(string.Join(",", rowValues));
		}

		public void Dispose()
		{
			if (_stream != null)
			{
				if (_disposeStream)
				{
					_stream.Dispose();
				}
				_stream = null;
			}
			if (_writer != null)
			{
				_writer.Dispose();
				_writer = null;
			}
		}
	}

	internal static void AnalyzeFileHealth(string filesCsv, string resultsCsv, string errorsCsv, Progress progress)
	{
		using FileStream filesCsv2 = File.OpenRead(filesCsv);
		using FileStream resultsCsv2 = File.Create(resultsCsv);
		using FileStream errorsCsv2 = File.Create(errorsCsv);
		AnalyzeFileHealth(filesCsv2, resultsCsv2, errorsCsv2, progress);
	}

	internal static void AnalyzeFileHealth(Stream filesCsv, Stream resultsCsv, Stream errorsCsv, Progress progress)
	{
		throw new NotSupportedException();
	}

	internal static IList<HealthAnalysisResult> GetHealthAnalysisReport(Guid siteId, Guid docId, SPFileLevel? levelOverride, Progress progress)
	{
		return GetHealthAnalysisReport(DirectAccessFile.Create(siteId, docId, SPUserToken.SystemAccount), levelOverride, progress);
	}

	internal static IList<HealthAnalysisResult> GetHealthAnalysisReport(SPFile spFile, SPFileLevel? levelOverride, Progress progress)
	{
		return GetHealthAnalysisReport(new DirectAccessFile(spFile), levelOverride, progress);
	}

	internal static IList<HealthAnalysisResult> GetHealthAnalysisReport(DirectAccessFile directAccessFile, SPFileLevel? levelOverride, Progress progress)
	{
		using (progress = Progress.Ensure(progress, $"Analyzing file health for SiteId:{directAccessFile.SiteId}, DocId:{directAccessFile.DocId}"))
		{
			List<HealthAnalysisResult> list = new List<HealthAnalysisResult>();
			foreach (DirectAccessFile.FileState fileState in directAccessFile.FileStates)
			{
				if (!levelOverride.HasValue || fileState.Level == levelOverride)
				{
					using (Progress progress2 = progress.CreateChildProgress("Analyzing health"))
					{
						list.Add(GetHealthAnalysisReport(fileState, progress2));
					}
					progress.AddWorkDone(new CustomWorkValue(directAccessFile.FileStates.Count, 1L));
				}
			}
			return list;
		}
	}

	internal static HealthAnalysisResult GetHealthAnalysisReport(DirectAccessFile.FileState fileState, Progress progress)
	{
		using (progress = Progress.Ensure(progress, $"Analyzing file health for SiteId:{fileState.DirectAccessFile.SiteId}, DocId:{fileState.DirectAccessFile.DocId}, Level: {fileState.Level}"))
		{
			using DisposalEscrow disposal = new DisposalEscrow();
			DumpAnalysis dump;
			using (Progress progress2 = progress.CreateChildProgress(new PercentageWorkValue(50), "Retrieving dump"))
			{
				dump = DumpAnalysis.Create(fileState.GetHostBlobStore(disposal), progress2);
			}
			return new HealthAnalysisResult(fileState, dump, true);
		}
	}

	internal static IList<FileStateRecoveryResult> RepairFile(Guid siteId, Guid docId, bool checkHealth, bool allowWrite, bool allowLengthChange, bool allowNearestVersions, Progress progress)
	{
		return RepairFile(siteId, docId, checkHealth, allowWrite, allowLengthChange, allowNearestVersions, allowDeferredDeletionData: true, progress);
	}

	internal static IList<FileStateRecoveryResult> RepairFile(Guid siteId, Guid docId, bool checkHealth, bool allowWrite, bool allowLengthChange, bool allowNearestVersions, bool allowDeferredDeletionData, Progress progress)
	{
		using (progress = Progress.Ensure(progress, $"Repairing document SiteId:{siteId}, DocId:{docId}"))
		{
			List<FileStateRecoveryResult> list = new List<FileStateRecoveryResult>();
			DirectAccessFile directAccessFile = DirectAccessFile.Create(siteId, docId, SPUserToken.SystemAccount);
			DirectAccessFile.FileState[] array = directAccessFile.ActiveTips.ToArray();
			progress.NormalOutput.WriteLineFormat("Analyzing and repairing: {0}", string.Join(", ", array.Select((DirectAccessFile.FileState x) => x.Level)));
			Dictionary<DirectAccessFile.FileState, HealthAnalysisResult> healthAnalysisResults = new Dictionary<DirectAccessFile.FileState, HealthAnalysisResult>();
			if (checkHealth)
			{
				using Progress progress2 = progress.CreateChildProgress();
				DirectAccessFile.FileState[] array2 = array;
				foreach (DirectAccessFile.FileState fileState in array2)
				{
					healthAnalysisResults[fileState] = GetHealthAnalysisReport(fileState, progress2);
				}
			}
			DirectAccessFile.FileState[] fileStatesToRecover = (checkHealth ? array.Where((DirectAccessFile.FileState x) => !healthAnalysisResults[x].IsHealthy).ToArray() : array);
			foreach (DirectAccessFile.FileState item in array.Where((DirectAccessFile.FileState x) => !fileStatesToRecover.Contains(x)))
			{
				list.Add(new FileStateRecoveryResult(item, checkHealth ? new bool?(healthAnalysisResults[item].IsHealthy) : ((bool?)null), recoveryAttempted: false, null, null, null, 0, 0));
			}
			if (fileStatesToRecover.Any())
			{
				IList<StoreDoctor.RawHostBlob> list2 = null;
				Exception exceptionInfo = null;
				int countOfBlobsFromDb = 0;
				int countOfBlobsFromAzure = 0;
				using (progress.CreateChildProgress("Getting all available blobs"))
				{
					try
					{
						list2 = directAccessFile.GetAllAvailableBlobs(allowDeferredDeletionData, out countOfBlobsFromDb, out countOfBlobsFromAzure);
					}
					catch (Exception ex)
					{
						exceptionInfo = ex;
					}
				}
				IList<StoreDoctor.RecoveredState> list3 = null;
				using (Progress progress3 = progress.CreateChildProgress("Performing recovery"))
				{
					try
					{
						if (list2 != null)
						{
							list3 = StoreDoctor.Recover(list2, new DoctorSettings(RepairStrategy.Repair, forceRepair: false, useVersionHistoryData: false, useZeroForMissingData: false, allowNearestVersions ? null : new HashSet<BsnVersionToken>(fileStatesToRecover.Select((DirectAccessFile.FileState x) => x.VersionToken))), progress3);
						}
					}
					catch (Exception ex2)
					{
						exceptionInfo = ex2;
					}
				}
				using Progress progress4 = progress.CreateChildProgress("Writing recovered states back to store");
				DirectAccessFile.FileState[] array3 = fileStatesToRecover;
				foreach (DirectAccessFile.FileState fileState2 in array3)
				{
					bool? flag = (checkHealth ? new bool?(healthAnalysisResults[fileState2].IsHealthy) : ((bool?)null));
					if (list2 == null)
					{
						list.Add(new FileStateRecoveryResult(fileState2, flag, recoveryAttempted: true, FileStateRecoveryResult.RecoveryResult.GetAllAvailableBlobsFailed, null, null, countOfBlobsFromDb, countOfBlobsFromAzure, exceptionInfo));
					}
					else if (list3 == null)
					{
						list.Add(new FileStateRecoveryResult(fileState2, flag, recoveryAttempted: true, FileStateRecoveryResult.RecoveryResult.StoreDoctorRecoverFailed, null, null, countOfBlobsFromDb, countOfBlobsFromAzure, exceptionInfo));
					}
					else
					{
						StoreDoctor.RecoveredState recoveredState = list3.FirstOrDefault((StoreDoctor.RecoveredState x) => x.VersionToken == fileState2.VersionToken);
						if (recoveredState == null && allowNearestVersions)
						{
							recoveredState = list3.OrderByDescending((StoreDoctor.RecoveredState x) => x.VersionToken.BlobSequenceNumber).FirstOrDefault((StoreDoctor.RecoveredState x) => fileState2.VersionToken.BlobSequenceNumber > x.VersionToken.BlobSequenceNumber);
						}
						if (recoveredState != null)
						{
							using Progress progress5 = progress4.CreateChildProgress("Writing recovered version back to store");
							try
							{
								using FileStateReplacement fileStateReplacement = new FileStateReplacement(fileState2);
								recoveredState.Dump.StoreAsDataElements.Upload(fileStateReplacement.Endpoint, progress5, 3145728uL);
								if (allowWrite)
								{
									fileStateReplacement.Commit(allowLengthChange);
								}
								list.Add(new FileStateRecoveryResult(fileState2, flag, recoveryAttempted: true, (!allowWrite) ? FileStateRecoveryResult.RecoveryResult.RecoveredNotCommitted : FileStateRecoveryResult.RecoveryResult.Recovered, recoveredFileLength: fileStateReplacement.CommittedLength, recoveredHow: recoveredState.RecoveredHow, countOfBlobsFromDb: countOfBlobsFromDb, countOfBlobsFromDeleted: countOfBlobsFromAzure));
							}
							catch (Exception exceptionInfo2)
							{
								list.Add(new FileStateRecoveryResult(fileState2, flag, recoveryAttempted: true, FileStateRecoveryResult.RecoveryResult.WriteBackFailed, recoveredState.RecoveredHow, null, countOfBlobsFromDb, countOfBlobsFromAzure, exceptionInfo2));
							}
						}
						else
						{
							list.Add(new FileStateRecoveryResult(fileState2, flag, recoveryAttempted: true, FileStateRecoveryResult.RecoveryResult.NoRecoveredState, null, null, countOfBlobsFromDb, countOfBlobsFromAzure));
						}
					}
					progress4.AddWorkDone(new CustomWorkValue(fileStatesToRecover.Length, 1L));
				}
			}
			return list;
		}
	}

	internal static void RepairFiles(string filesCsv, string resultsCsv, bool checkHealth, bool allowWrite, bool allowLengthChange, bool allowNearestVersions, Progress progress)
	{
		using FileStream filesCsv2 = File.OpenRead(filesCsv);
		using FileStream resultsCsv2 = File.Create(resultsCsv);
		RepairFiles(filesCsv2, resultsCsv2, checkHealth, allowWrite, allowLengthChange, allowNearestVersions, progress);
	}

	internal static void RepairFiles(Stream filesCsv, Stream resultsCsv, bool checkHealth, bool allowWrite, bool allowLengthChange, bool allowNearestVersions, Progress progress)
	{
		using (progress = Progress.Ensure(progress, "Repairing files (from CSV stream)"))
		{
			string[] headers = new string[12]
			{
				"SiteId", "DocId", "Level", "VersionBsn", "AlreadyHealthy", "RecoveryAttempted", "RecoveryResult", "RecoveredHow", "RecoveredFileLength", "CountOfBlobsFromDb",
				"CountOfBlobsFromDeleted", "ExceptionInfo"
			};
			List<Tuple<Guid, Guid>> list;
			using (FilesCsv filesCsv2 = new FilesCsv(filesCsv, disposeStream: false))
			{
				list = filesCsv2.GetSiteAndDocIds().ToList();
			}
			using CsvWriter csvWriter = new CsvWriter(resultsCsv, disposeStream: false, headers);
			foreach (Tuple<Guid, Guid> item3 in list)
			{
				Guid item = item3.Item1;
				Guid item2 = item3.Item2;
				IList<FileStateRecoveryResult> list2;
				using (Progress progress2 = progress.CreateChildProgress(new CustomWorkValue(list.Count, 1L), "Repairing"))
				{
					list2 = RepairFile(item, item2, checkHealth, allowWrite, allowLengthChange, allowNearestVersions, progress2);
				}
				foreach (FileStateRecoveryResult item4 in list2)
				{
					csvWriter.Write(item, item2, item4.FileState.Level, item4.FileState.VersionToken.BlobSequenceNumber, NullableToString(item4.AlreadyHealthy), item4.RecoveryAttempted, NullableToString(item4.TheRecoveryResult), NullableToString(item4.RecoveredHow), NullableToString(item4.RecoveredFileLength), item4.CountOfBlobsFromDb, item4.CountOfBlobsFromDeleted, (item4.ExceptionInfo != null) ? item4.ExceptionInfo.ToString() : "none");
				}
			}
		}
	}

	private static string NullableToString<T>(T? value) where T : struct
	{
		if (!value.HasValue)
		{
			return "n/a";
		}
		return value.Value.ToString();
	}
}
