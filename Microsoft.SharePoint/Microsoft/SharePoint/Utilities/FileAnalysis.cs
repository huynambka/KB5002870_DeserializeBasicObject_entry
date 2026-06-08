using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using Cobalt;
using Cobalt.ProgressReporting;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x0200110D RID: 4365
	internal static class FileAnalysis
	{
		// Token: 0x0600AFAF RID: 44975 RVA: 0x0046B6D0 File Offset: 0x004698D0
		internal static void AnalyzeFileHealth(string filesCsv, string resultsCsv, string errorsCsv, Progress progress)
		{
			using (FileStream fileStream = File.OpenRead(filesCsv))
			{
				using (FileStream fileStream2 = File.Create(resultsCsv))
				{
					using (FileStream fileStream3 = File.Create(errorsCsv))
					{
						FileAnalysis.AnalyzeFileHealth(fileStream, fileStream2, fileStream3, progress);
					}
				}
			}
		}

		// Token: 0x0600AFB0 RID: 44976 RVA: 0x0046B748 File Offset: 0x00469948
		internal static void AnalyzeFileHealth(Stream filesCsv, Stream resultsCsv, Stream errorsCsv, Progress progress)
		{
			throw new NotSupportedException();
		}

		// Token: 0x0600AFB1 RID: 44977 RVA: 0x0046B74F File Offset: 0x0046994F
		internal static IList<FileAnalysis.HealthAnalysisResult> GetHealthAnalysisReport(Guid siteId, Guid docId, SPFileLevel? levelOverride, Progress progress)
		{
			return FileAnalysis.GetHealthAnalysisReport(DirectAccessFile.Create(siteId, docId, SPUserToken.SystemAccount), levelOverride, progress);
		}

		// Token: 0x0600AFB2 RID: 44978 RVA: 0x0046B764 File Offset: 0x00469964
		internal static IList<FileAnalysis.HealthAnalysisResult> GetHealthAnalysisReport(SPFile spFile, SPFileLevel? levelOverride, Progress progress)
		{
			return FileAnalysis.GetHealthAnalysisReport(new DirectAccessFile(spFile), levelOverride, progress);
		}

		// Token: 0x0600AFB3 RID: 44979 RVA: 0x0046B774 File Offset: 0x00469974
		internal static IList<FileAnalysis.HealthAnalysisResult> GetHealthAnalysisReport(DirectAccessFile directAccessFile, SPFileLevel? levelOverride, Progress progress)
		{
			Progress progress2;
			progress = (progress2 = Progress.Ensure(progress, string.Format("Analyzing file health for SiteId:{0}, DocId:{1}", directAccessFile.SiteId, directAccessFile.DocId)));
			IList<FileAnalysis.HealthAnalysisResult> list2;
			try
			{
				List<FileAnalysis.HealthAnalysisResult> list = new List<FileAnalysis.HealthAnalysisResult>();
				foreach (DirectAccessFile.FileState fileState in directAccessFile.FileStates)
				{
					if (levelOverride == null || !(fileState.Level != levelOverride))
					{
						using (Progress progress3 = progress.CreateChildProgress("Analyzing health"))
						{
							list.Add(FileAnalysis.GetHealthAnalysisReport(fileState, progress3));
						}
						progress.AddWorkDone(new CustomWorkValue((long)directAccessFile.FileStates.Count, 1L));
					}
				}
				list2 = list;
			}
			finally
			{
				if (progress2 != null)
				{
					((IDisposable)progress2).Dispose();
				}
			}
			return list2;
		}

		// Token: 0x0600AFB4 RID: 44980 RVA: 0x0046B890 File Offset: 0x00469A90
		internal static FileAnalysis.HealthAnalysisResult GetHealthAnalysisReport(DirectAccessFile.FileState fileState, Progress progress)
		{
			Progress progress2;
			progress = (progress2 = Progress.Ensure(progress, string.Format("Analyzing file health for SiteId:{0}, DocId:{1}, Level: {2}", fileState.DirectAccessFile.SiteId, fileState.DirectAccessFile.DocId, fileState.Level)));
			FileAnalysis.HealthAnalysisResult healthAnalysisResult;
			try
			{
				using (DisposalEscrow disposalEscrow = new DisposalEscrow())
				{
					DumpAnalysis dumpAnalysis;
					using (Progress progress3 = progress.CreateChildProgress(new PercentageWorkValue(50), "Retrieving dump"))
					{
						dumpAnalysis = DumpAnalysis.Create(fileState.GetHostBlobStore(disposalEscrow), progress3, DumpAnalysisConfig.AnalyzeZip);
					}
					healthAnalysisResult = new FileAnalysis.HealthAnalysisResult(fileState, dumpAnalysis, new bool?(true));
				}
			}
			finally
			{
				if (progress2 != null)
				{
					((IDisposable)progress2).Dispose();
				}
			}
			return healthAnalysisResult;
		}

		// Token: 0x0600AFB5 RID: 44981 RVA: 0x0046B968 File Offset: 0x00469B68
		internal static IList<FileAnalysis.FileStateRecoveryResult> RepairFile(Guid siteId, Guid docId, bool checkHealth, bool allowWrite, bool allowLengthChange, bool allowNearestVersions, Progress progress)
		{
			return FileAnalysis.RepairFile(siteId, docId, checkHealth, allowWrite, allowLengthChange, allowNearestVersions, true, progress);
		}

		// Token: 0x0600AFB6 RID: 44982 RVA: 0x0046BA08 File Offset: 0x00469C08
		internal static IList<FileAnalysis.FileStateRecoveryResult> RepairFile(Guid siteId, Guid docId, bool checkHealth, bool allowWrite, bool allowLengthChange, bool allowNearestVersions, bool allowDeferredDeletionData, Progress progress)
		{
			Progress progress2;
			progress = (progress2 = Progress.Ensure(progress, string.Format("Repairing document SiteId:{0}, DocId:{1}", siteId, docId)));
			IList<FileAnalysis.FileStateRecoveryResult> list8;
			try
			{
				List<FileAnalysis.FileStateRecoveryResult> list = new List<FileAnalysis.FileStateRecoveryResult>();
				DirectAccessFile directAccessFile = DirectAccessFile.Create(siteId, docId, SPUserToken.SystemAccount);
				DirectAccessFile.FileState[] array = directAccessFile.ActiveTips.ToArray<DirectAccessFile.FileState>();
				LineWriter normalOutput = progress.NormalOutput;
				string text = "Analyzing and repairing: {0}";
				object[] array2 = new object[1];
				array2[0] = string.Join<SPFileLevel>(", ", array.Select<DirectAccessFile.FileState, SPFileLevel>((DirectAccessFile.FileState x) => x.Level));
				normalOutput.WriteLineFormat(text, array2);
				Dictionary<DirectAccessFile.FileState, FileAnalysis.HealthAnalysisResult> healthAnalysisResults = new Dictionary<DirectAccessFile.FileState, FileAnalysis.HealthAnalysisResult>();
				if (checkHealth)
				{
					using (Progress progress3 = progress.CreateChildProgress(null))
					{
						foreach (DirectAccessFile.FileState fileState6 in array)
						{
							healthAnalysisResults[fileState6] = FileAnalysis.GetHealthAnalysisReport(fileState6, progress3);
						}
					}
				}
				DirectAccessFile.FileState[] fileStatesToRecover = (checkHealth ? array.Where<DirectAccessFile.FileState>((DirectAccessFile.FileState x) => !healthAnalysisResults[x].IsHealthy).ToArray<DirectAccessFile.FileState>() : array);
				foreach (DirectAccessFile.FileState fileState2 in array.Where<DirectAccessFile.FileState>((DirectAccessFile.FileState x) => !fileStatesToRecover.Contains(x)))
				{
					List<FileAnalysis.FileStateRecoveryResult> list2 = list;
					DirectAccessFile.FileState fileState3 = fileState2;
					bool? flag = (checkHealth ? new bool?(healthAnalysisResults[fileState2].IsHealthy) : null);
					bool flag2 = false;
					FileAnalysis.FileStateRecoveryResult.RecoveryResult? recoveryResult = null;
					ulong? num = null;
					list2.Add(new FileAnalysis.FileStateRecoveryResult(fileState3, flag, flag2, recoveryResult, null, num, 0, 0, null));
				}
				if (fileStatesToRecover.Any<DirectAccessFile.FileState>())
				{
					IList<StoreDoctor.RawHostBlob> list3 = null;
					Exception ex = null;
					int num2 = 0;
					int num3 = 0;
					using (progress.CreateChildProgress("Getting all available blobs"))
					{
						try
						{
							list3 = directAccessFile.GetAllAvailableBlobs(allowDeferredDeletionData, out num2, out num3);
						}
						catch (Exception ex2)
						{
							ex = ex2;
						}
					}
					IList<StoreDoctor.RecoveredState> list4 = null;
					using (Progress progress5 = progress.CreateChildProgress("Performing recovery"))
					{
						try
						{
							if (list3 != null)
							{
								IList<StoreDoctor.RawHostBlob> list5 = list3;
								RepairStrategy repairStrategy = RepairStrategy.Repair;
								bool flag3 = false;
								bool flag4 = false;
								bool flag5 = false;
								ISet<BsnVersionToken> set;
								if (!allowNearestVersions)
								{
									set = new HashSet<BsnVersionToken>(fileStatesToRecover.Select<DirectAccessFile.FileState, BsnVersionToken>((DirectAccessFile.FileState x) => x.VersionToken));
								}
								else
								{
									set = null;
								}
								list4 = StoreDoctor.Recover(list5, new DoctorSettings(repairStrategy, flag3, flag4, flag5, set), progress5);
							}
						}
						catch (Exception ex3)
						{
							ex = ex3;
						}
					}
					using (Progress progress6 = progress.CreateChildProgress("Writing recovered states back to store"))
					{
						DirectAccessFile.FileState[] fileStatesToRecover2 = fileStatesToRecover;
						for (int j = 0; j < fileStatesToRecover2.Length; j++)
						{
							Func<StoreDoctor.RecoveredState, bool> func = null;
							DirectAccessFile.FileState fileState = fileStatesToRecover2[j];
							bool? flag6 = (checkHealth ? new bool?(healthAnalysisResults[fileState].IsHealthy) : null);
							if (list3 == null)
							{
								list.Add(new FileAnalysis.FileStateRecoveryResult(fileState, flag6, true, new FileAnalysis.FileStateRecoveryResult.RecoveryResult?(FileAnalysis.FileStateRecoveryResult.RecoveryResult.GetAllAvailableBlobsFailed), null, null, num2, num3, ex));
							}
							else if (list4 == null)
							{
								list.Add(new FileAnalysis.FileStateRecoveryResult(fileState, flag6, true, new FileAnalysis.FileStateRecoveryResult.RecoveryResult?(FileAnalysis.FileStateRecoveryResult.RecoveryResult.StoreDoctorRecoverFailed), null, null, num2, num3, ex));
							}
							else
							{
								StoreDoctor.RecoveredState recoveredState = list4.FirstOrDefault<StoreDoctor.RecoveredState>((StoreDoctor.RecoveredState x) => x.VersionToken == fileState.VersionToken);
								if (recoveredState == null && allowNearestVersions)
								{
									IEnumerable<StoreDoctor.RecoveredState> enumerable = list4;
									if (FileAnalysis.CS$<>9__CachedAnonymousMethodDelegate9 == null)
									{
										FileAnalysis.CS$<>9__CachedAnonymousMethodDelegate9 = (StoreDoctor.RecoveredState x) => x.VersionToken.BlobSequenceNumber;
									}
									IEnumerable<StoreDoctor.RecoveredState> enumerable2 = enumerable.OrderByDescending<StoreDoctor.RecoveredState, ulong>(FileAnalysis.CS$<>9__CachedAnonymousMethodDelegate9);
									if (func == null)
									{
										func = (StoreDoctor.RecoveredState x) => fileState.VersionToken.BlobSequenceNumber > x.VersionToken.BlobSequenceNumber;
									}
									recoveredState = enumerable2.FirstOrDefault<StoreDoctor.RecoveredState>(func);
								}
								if (recoveredState != null)
								{
									using (Progress progress7 = progress6.CreateChildProgress("Writing recovered version back to store"))
									{
										try
										{
											using (FileStateReplacement fileStateReplacement = new FileStateReplacement(fileState))
											{
												recoveredState.Dump.StoreAsDataElements.Upload(fileStateReplacement.Endpoint, progress7, 3145728UL);
												if (allowWrite)
												{
													fileStateReplacement.Commit(allowLengthChange);
												}
												List<FileAnalysis.FileStateRecoveryResult> list6 = list;
												DirectAccessFile.FileState fileState4 = fileState;
												bool? flag7 = flag6;
												bool flag8 = true;
												FileAnalysis.FileStateRecoveryResult.RecoveryResult? recoveryResult2 = new FileAnalysis.FileStateRecoveryResult.RecoveryResult?(allowWrite ? FileAnalysis.FileStateRecoveryResult.RecoveryResult.Recovered : FileAnalysis.FileStateRecoveryResult.RecoveryResult.RecoveredNotCommitted);
												ulong? num4 = new ulong?(fileStateReplacement.CommittedLength);
												list6.Add(new FileAnalysis.FileStateRecoveryResult(fileState4, flag7, flag8, recoveryResult2, new StoreDoctor.RecoveredHow?(recoveredState.RecoveredHow), num4, num2, num3, null));
											}
										}
										catch (Exception ex4)
										{
											list.Add(new FileAnalysis.FileStateRecoveryResult(fileState, flag6, true, new FileAnalysis.FileStateRecoveryResult.RecoveryResult?(FileAnalysis.FileStateRecoveryResult.RecoveryResult.WriteBackFailed), new StoreDoctor.RecoveredHow?(recoveredState.RecoveredHow), null, num2, num3, ex4));
										}
										goto IL_04E0;
									}
								}
								List<FileAnalysis.FileStateRecoveryResult> list7 = list;
								DirectAccessFile.FileState fileState5 = fileState;
								bool? flag9 = flag6;
								bool flag10 = true;
								FileAnalysis.FileStateRecoveryResult.RecoveryResult? recoveryResult3 = new FileAnalysis.FileStateRecoveryResult.RecoveryResult?(FileAnalysis.FileStateRecoveryResult.RecoveryResult.NoRecoveredState);
								ulong? num5 = null;
								list7.Add(new FileAnalysis.FileStateRecoveryResult(fileState5, flag9, flag10, recoveryResult3, null, num5, num2, num3, null));
							}
							IL_04E0:
							progress6.AddWorkDone(new CustomWorkValue((long)fileStatesToRecover.Length, 1L));
						}
					}
				}
				list8 = list;
			}
			finally
			{
				if (progress2 != null)
				{
					((IDisposable)progress2).Dispose();
				}
			}
			return list8;
		}

		// Token: 0x0600AFB7 RID: 44983 RVA: 0x0046C050 File Offset: 0x0046A250
		internal static void RepairFiles(string filesCsv, string resultsCsv, bool checkHealth, bool allowWrite, bool allowLengthChange, bool allowNearestVersions, Progress progress)
		{
			using (FileStream fileStream = File.OpenRead(filesCsv))
			{
				using (FileStream fileStream2 = File.Create(resultsCsv))
				{
					FileAnalysis.RepairFiles(fileStream, fileStream2, checkHealth, allowWrite, allowLengthChange, allowNearestVersions, progress);
				}
			}
		}

		// Token: 0x0600AFB8 RID: 44984 RVA: 0x0046C0B0 File Offset: 0x0046A2B0
		internal static void RepairFiles(Stream filesCsv, Stream resultsCsv, bool checkHealth, bool allowWrite, bool allowLengthChange, bool allowNearestVersions, Progress progress)
		{
			Progress progress2;
			progress = (progress2 = Progress.Ensure(progress, "Repairing files (from CSV stream)"));
			try
			{
				string[] array = new string[]
				{
					"SiteId", "DocId", "Level", "VersionBsn", "AlreadyHealthy", "RecoveryAttempted", "RecoveryResult", "RecoveredHow", "RecoveredFileLength", "CountOfBlobsFromDb",
					"CountOfBlobsFromDeleted", "ExceptionInfo"
				};
				List<Tuple<Guid, Guid>> list;
				using (FileAnalysis.FilesCsv filesCsv2 = new FileAnalysis.FilesCsv(filesCsv, false))
				{
					list = filesCsv2.GetSiteAndDocIds().ToList<Tuple<Guid, Guid>>();
				}
				using (FileAnalysis.CsvWriter csvWriter = new FileAnalysis.CsvWriter(resultsCsv, false, array))
				{
					foreach (Tuple<Guid, Guid> tuple in list)
					{
						Guid item = tuple.Item1;
						Guid item2 = tuple.Item2;
						IList<FileAnalysis.FileStateRecoveryResult> list2;
						using (Progress progress3 = progress.CreateChildProgress(new CustomWorkValue((long)list.Count, 1L), "Repairing"))
						{
							list2 = FileAnalysis.RepairFile(item, item2, checkHealth, allowWrite, allowLengthChange, allowNearestVersions, progress3);
						}
						foreach (FileAnalysis.FileStateRecoveryResult fileStateRecoveryResult in list2)
						{
							csvWriter.Write(new object[]
							{
								item,
								item2,
								fileStateRecoveryResult.FileState.Level,
								fileStateRecoveryResult.FileState.VersionToken.BlobSequenceNumber,
								FileAnalysis.NullableToString<bool>(fileStateRecoveryResult.AlreadyHealthy),
								fileStateRecoveryResult.RecoveryAttempted,
								FileAnalysis.NullableToString<FileAnalysis.FileStateRecoveryResult.RecoveryResult>(fileStateRecoveryResult.TheRecoveryResult),
								FileAnalysis.NullableToString<StoreDoctor.RecoveredHow>(fileStateRecoveryResult.RecoveredHow),
								FileAnalysis.NullableToString<ulong>(fileStateRecoveryResult.RecoveredFileLength),
								fileStateRecoveryResult.CountOfBlobsFromDb,
								fileStateRecoveryResult.CountOfBlobsFromDeleted,
								(fileStateRecoveryResult.ExceptionInfo != null) ? fileStateRecoveryResult.ExceptionInfo.ToString() : "none"
							});
						}
					}
				}
			}
			finally
			{
				if (progress2 != null)
				{
					((IDisposable)progress2).Dispose();
				}
			}
		}

		// Token: 0x0600AFB9 RID: 44985 RVA: 0x0046C3C0 File Offset: 0x0046A5C0
		private static string NullableToString<T>(T? value) where T : struct
		{
			if (value == null)
			{
				return "n/a";
			}
			T value2 = value.Value;
			return value2.ToString();
		}

		// Token: 0x0200110E RID: 4366
		internal class HealthAnalysisResult
		{
			// Token: 0x0600AFBD RID: 44989 RVA: 0x0046C3F1 File Offset: 0x0046A5F1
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
				this.FileState = fileState;
				this.Dump = dump;
				this.IsDbLengthyHealthy = isDbLengthyHealthy;
			}

			// Token: 0x170034FE RID: 13566
			// (get) Token: 0x0600AFBE RID: 44990 RVA: 0x0046C42A File Offset: 0x0046A62A
			// (set) Token: 0x0600AFBF RID: 44991 RVA: 0x0046C432 File Offset: 0x0046A632
			public DirectAccessFile.FileState FileState { get; private set; }

			// Token: 0x170034FF RID: 13567
			// (get) Token: 0x0600AFC0 RID: 44992 RVA: 0x0046C43B File Offset: 0x0046A63B
			// (set) Token: 0x0600AFC1 RID: 44993 RVA: 0x0046C443 File Offset: 0x0046A643
			public DumpAnalysis Dump { get; private set; }

			// Token: 0x17003500 RID: 13568
			// (get) Token: 0x0600AFC2 RID: 44994 RVA: 0x0046C44C File Offset: 0x0046A64C
			// (set) Token: 0x0600AFC3 RID: 44995 RVA: 0x0046C454 File Offset: 0x0046A654
			public bool? IsDbLengthyHealthy { get; private set; }

			// Token: 0x17003501 RID: 13569
			// (get) Token: 0x0600AFC4 RID: 44996 RVA: 0x0046C45D File Offset: 0x0046A65D
			public bool IsHealthy
			{
				get
				{
					return this.Dump.IsHealthy;
				}
			}
		}

		// Token: 0x0200110F RID: 4367
		internal class FileStateRecoveryResult
		{
			// Token: 0x0600AFC5 RID: 44997 RVA: 0x0046C46C File Offset: 0x0046A66C
			public FileStateRecoveryResult(DirectAccessFile.FileState fileState, bool? alreadyHealthy, bool recoveryAttempted, FileAnalysis.FileStateRecoveryResult.RecoveryResult? recoveryResult, StoreDoctor.RecoveredHow? recoveredHow, ulong? recoveredFileLength, int countOfBlobsFromDb, int countOfBlobsFromDeleted, Exception exceptionInfo = null)
			{
				this.FileState = fileState;
				this.AlreadyHealthy = alreadyHealthy;
				this.RecoveryAttempted = recoveryAttempted;
				this.TheRecoveryResult = recoveryResult;
				this.RecoveredHow = recoveredHow;
				this.RecoveredFileLength = recoveredFileLength;
				this.CountOfBlobsFromDb = countOfBlobsFromDb;
				this.CountOfBlobsFromDeleted = countOfBlobsFromDeleted;
				this.ExceptionInfo = exceptionInfo;
			}

			// Token: 0x17003502 RID: 13570
			// (get) Token: 0x0600AFC6 RID: 44998 RVA: 0x0046C4C4 File Offset: 0x0046A6C4
			// (set) Token: 0x0600AFC7 RID: 44999 RVA: 0x0046C4CC File Offset: 0x0046A6CC
			public DirectAccessFile.FileState FileState { get; private set; }

			// Token: 0x17003503 RID: 13571
			// (get) Token: 0x0600AFC8 RID: 45000 RVA: 0x0046C4D5 File Offset: 0x0046A6D5
			// (set) Token: 0x0600AFC9 RID: 45001 RVA: 0x0046C4DD File Offset: 0x0046A6DD
			public bool? AlreadyHealthy { get; private set; }

			// Token: 0x17003504 RID: 13572
			// (get) Token: 0x0600AFCA RID: 45002 RVA: 0x0046C4E6 File Offset: 0x0046A6E6
			// (set) Token: 0x0600AFCB RID: 45003 RVA: 0x0046C4EE File Offset: 0x0046A6EE
			public bool RecoveryAttempted { get; private set; }

			// Token: 0x17003505 RID: 13573
			// (get) Token: 0x0600AFCC RID: 45004 RVA: 0x0046C4F7 File Offset: 0x0046A6F7
			// (set) Token: 0x0600AFCD RID: 45005 RVA: 0x0046C4FF File Offset: 0x0046A6FF
			public FileAnalysis.FileStateRecoveryResult.RecoveryResult? TheRecoveryResult { get; private set; }

			// Token: 0x17003506 RID: 13574
			// (get) Token: 0x0600AFCE RID: 45006 RVA: 0x0046C508 File Offset: 0x0046A708
			// (set) Token: 0x0600AFCF RID: 45007 RVA: 0x0046C510 File Offset: 0x0046A710
			public StoreDoctor.RecoveredHow? RecoveredHow { get; private set; }

			// Token: 0x17003507 RID: 13575
			// (get) Token: 0x0600AFD0 RID: 45008 RVA: 0x0046C519 File Offset: 0x0046A719
			// (set) Token: 0x0600AFD1 RID: 45009 RVA: 0x0046C521 File Offset: 0x0046A721
			public ulong? RecoveredFileLength { get; private set; }

			// Token: 0x17003508 RID: 13576
			// (get) Token: 0x0600AFD2 RID: 45010 RVA: 0x0046C52A File Offset: 0x0046A72A
			// (set) Token: 0x0600AFD3 RID: 45011 RVA: 0x0046C532 File Offset: 0x0046A732
			public int CountOfBlobsFromDb { get; private set; }

			// Token: 0x17003509 RID: 13577
			// (get) Token: 0x0600AFD4 RID: 45012 RVA: 0x0046C53B File Offset: 0x0046A73B
			// (set) Token: 0x0600AFD5 RID: 45013 RVA: 0x0046C543 File Offset: 0x0046A743
			public int CountOfBlobsFromDeleted { get; private set; }

			// Token: 0x1700350A RID: 13578
			// (get) Token: 0x0600AFD6 RID: 45014 RVA: 0x0046C54C File Offset: 0x0046A74C
			// (set) Token: 0x0600AFD7 RID: 45015 RVA: 0x0046C554 File Offset: 0x0046A754
			public Exception ExceptionInfo { get; private set; }

			// Token: 0x02001110 RID: 4368
			public enum RecoveryResult
			{
				// Token: 0x040064A9 RID: 25769
				Recovered,
				// Token: 0x040064AA RID: 25770
				RecoveredNotCommitted,
				// Token: 0x040064AB RID: 25771
				NoRecoveredState,
				// Token: 0x040064AC RID: 25772
				GetAllAvailableBlobsFailed,
				// Token: 0x040064AD RID: 25773
				StoreDoctorRecoverFailed,
				// Token: 0x040064AE RID: 25774
				WriteBackFailed
			}
		}

		// Token: 0x02001111 RID: 4369
		private class FilesCsv : IDisposable
		{
			// Token: 0x0600AFD8 RID: 45016 RVA: 0x0046C55D File Offset: 0x0046A75D
			public FilesCsv(string filepath)
				: this(File.OpenRead(filepath), true)
			{
			}

			// Token: 0x0600AFD9 RID: 45017 RVA: 0x0046C56C File Offset: 0x0046A76C
			public FilesCsv(Stream stream, bool disposeStream)
			{
				this._disposeStream = disposeStream;
				this._stream = stream;
				this._reader = new StreamReader(this._stream, Encoding.UTF8);
				string text = this._reader.ReadLine();
				if (string.IsNullOrEmpty(text))
				{
					throw new EndOfStreamException();
				}
				string[] array = text.Split(new char[] { ',' }, StringSplitOptions.None);
				if (!array.SequenceEqual<string>(new string[] { "SiteId", "DocId" }, StringComparer.OrdinalIgnoreCase))
				{
					throw new IOException("Invalid input headers in CSV");
				}
			}

			// Token: 0x0600AFDA RID: 45018 RVA: 0x0046C7B8 File Offset: 0x0046A9B8
			public IEnumerable<Tuple<Guid, Guid>> GetSiteAndDocIds()
			{
				if (this._reader == null)
				{
					throw new ObjectDisposedException("FilesCsv");
				}
				string nextLine;
				while ((nextLine = this._reader.ReadLine()) != null)
				{
					if (!string.IsNullOrWhiteSpace(nextLine))
					{
						string[] values = nextLine.Split(new char[] { ',' }, StringSplitOptions.None);
						if (values.Length != 2)
						{
							throw new IOException(string.Format("Invalid row: {0}", nextLine));
						}
						Guid siteId;
						if (!Guid.TryParse(values[0], out siteId))
						{
							throw new IOException(string.Format("Invalid SiteId in row: {0}", nextLine));
						}
						Guid docId;
						if (!Guid.TryParse(values[1], out docId))
						{
							throw new IOException(string.Format("Invalid DocId in row: {0}", nextLine));
						}
						yield return new Tuple<Guid, Guid>(siteId, docId);
					}
				}
				yield break;
			}

			// Token: 0x0600AFDB RID: 45019 RVA: 0x0046C7D5 File Offset: 0x0046A9D5
			public void Dispose()
			{
				if (this._stream != null)
				{
					if (this._disposeStream)
					{
						this._stream.Dispose();
					}
					this._stream = null;
				}
				if (this._reader != null)
				{
					this._reader.Dispose();
					this._reader = null;
				}
			}

			// Token: 0x040064AF RID: 25775
			private readonly bool _disposeStream;

			// Token: 0x040064B0 RID: 25776
			private Stream _stream;

			// Token: 0x040064B1 RID: 25777
			private StreamReader _reader;
		}

		// Token: 0x02001112 RID: 4370
		private class CsvWriter : IDisposable
		{
			// Token: 0x0600AFDC RID: 45020 RVA: 0x0046C813 File Offset: 0x0046AA13
			public CsvWriter(string filepath, bool disposeStream, params string[] headers)
				: this(File.OpenWrite(filepath), disposeStream, headers)
			{
			}

			// Token: 0x0600AFDD RID: 45021 RVA: 0x0046C824 File Offset: 0x0046AA24
			public CsvWriter(Stream stream, bool disposeStream, params string[] headers)
			{
				this._disposeStream = disposeStream;
				this._stream = stream;
				this._writer = new StreamWriter(this._stream, Encoding.UTF8);
				this._writer.WriteLine(string.Join(",", headers));
				this._countOfColumns = headers.Length;
			}

			// Token: 0x0600AFDE RID: 45022 RVA: 0x0046C87C File Offset: 0x0046AA7C
			public void Write(params object[] rowValues)
			{
				if (rowValues.Length != this._countOfColumns)
				{
					throw new ArgumentOutOfRangeException("rowValues");
				}
				if (this._writer == null)
				{
					throw new ObjectDisposedException("CsvWriter");
				}
				this._writer.WriteLine(string.Join(",", rowValues));
			}

			// Token: 0x0600AFDF RID: 45023 RVA: 0x0046C8C8 File Offset: 0x0046AAC8
			public void Dispose()
			{
				if (this._stream != null)
				{
					if (this._disposeStream)
					{
						this._stream.Dispose();
					}
					this._stream = null;
				}
				if (this._writer != null)
				{
					this._writer.Dispose();
					this._writer = null;
				}
			}

			// Token: 0x040064B2 RID: 25778
			private readonly bool _disposeStream;

			// Token: 0x040064B3 RID: 25779
			private readonly int _countOfColumns;

			// Token: 0x040064B4 RID: 25780
			private Stream _stream;

			// Token: 0x040064B5 RID: 25781
			private StreamWriter _writer;
		}
	}
}
