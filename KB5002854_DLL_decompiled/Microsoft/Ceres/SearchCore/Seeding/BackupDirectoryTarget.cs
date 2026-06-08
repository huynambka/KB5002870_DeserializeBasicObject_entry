using System;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading;
using Microsoft.Ceres.Common.Utils;
using Microsoft.Ceres.CoreServices.Services.Logging;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Ceres.SearchCore.Services;
using Microsoft.Ceres.SearchCore.Services.Seeding;
using Microsoft.Ceres.SearchCore.Services.Seeding.Io;
using Microsoft.Ceres.SearchCore.Utils;

namespace Microsoft.Ceres.SearchCore.Seeding;

public sealed class BackupDirectoryTarget : ISeedTarget
{
	private readonly IPath directory;

	private readonly bool validateTransfers;

	private readonly BackupListing listing = new BackupListing();

	private readonly LogContext log;

	private readonly ISeedIo seedIo;

	private bool isSeeding;

	internal string BackupDirectory => directory.WindowsPath;

	public BackupDirectoryTarget(IPath directory, string indexSystemName, bool validateTransfers, ISeedIo seedIo)
	{
		log = LoggingUtils.GetLogger(GetType(), indexSystemName, (string)null);
		this.validateTransfers = validateTransfers;
		this.seedIo = seedIo;
		this.directory = directory;
		ULS.SendTraceTag(2401421u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, log.Format("Creating backupdirectorytarget with directory {0} and validateTransfers {1}", new object[2] { this.directory, this.validateTransfers }));
	}

	public bool InitiateSeeding(ISeedHeader header)
	{
		if (header.Repartitioning)
		{
			throw new NotSupportedException("Repartitioning is not supported by BackupDirectoryTarget.");
		}
		isSeeding = true;
		listing.SnapshotTime = DateTime.UtcNow;
		listing.IndexVersion = header.IndexVersion;
		return true;
	}

	public bool WriteChunk(SeedChunkInfo chunk, IInputStream contents, Action<long> progress)
	{
		//IL_01b1: Expected O, but got Unknown
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		Verify.NotNull<SeedChunkInfo>(chunk);
		Verify.NotNull<IInputStream>(contents);
		try
		{
			ULS.SendTraceTag(2401422u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, log.Format("Sending chunk {0}", new object[1] { chunk.FileName }));
			IPath val = directory.Combine(chunk.FileName);
			bool flag = false;
			if (val.Exists)
			{
				if (chunk.Offset == 0)
				{
					ULS.SendTraceTag(2401423u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, log.Format("File already exists: {0}. Overwriting.", new object[1] { val }));
				}
				else
				{
					flag = true;
					ULS.SendTraceTag(3962821u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, log.Format("File already exists: {0}. Continuing at offset {1}", new object[2] { val, chunk.Offset }));
				}
			}
			else
			{
				val.Parent.CreateDirectory();
			}
			DateTime utcNow = DateTime.UtcNow;
			ULS.SendTraceTag(2401425u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, log.Format("Started copying", new object[0]));
			OpenFlag val2 = (OpenFlag)((chunk.Offset != 0) ? 2 : 0);
			IOutputStream val3 = seedIo.OpenOutputStream(val, chunk.Offset, chunk.Size, val2);
			byte[] hash;
			try
			{
				HashCopyResult val4 = contents.WithProgress(progress).CopyTo(val3, validateTransfers);
				if (val4.BytesRead != chunk.Size)
				{
					throw new IOException(string.Format(CultureInfo.InvariantCulture, "Chunk specification indicates {0} bytes should have been copied, but copied {1} bytes from the inputstream. The input stream is not sized correctly, or the chunk specification is wrong.", new object[2] { chunk.Size, val4.BytesRead }));
				}
				hash = val4.Hash;
			}
			catch (SeedIoException ex)
			{
				SeedIoException ex2 = ex;
				ULS.SendTraceTag(4543945u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, log.Format("Writing to file did not succeed for chunk {0}: {1}", new object[2]
				{
					chunk,
					((Exception)(object)ex2).Message
				}));
				return false;
			}
			finally
			{
				((IDisposable)val3)?.Dispose();
			}
			if (!VerifyFileSizeAfterCopy(chunk, val))
			{
				return false;
			}
			double totalSeconds = (DateTime.UtcNow - utcNow).TotalSeconds;
			double num = ((totalSeconds != 0.0) ? ((double)chunk.Size / totalSeconds) : double.NaN);
			ULS.SendTraceTag(2401426u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, log.Format("Done copying {0} bytes in {1} seconds, {2} bytes per second.", new object[3] { chunk.Size, totalSeconds, num }));
			if (validateTransfers)
			{
				ULS.SendTraceTag(2401427u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, log.Format("Starting validation", new object[0]));
				IInputStream val5 = seedIo.OpenInputStream(val, 0L, chunk.Size, (OpenFlag)0);
				try
				{
					byte[] array = val5.Hash();
					if (array == null)
					{
						return false;
					}
					if (!array.SequenceEqual(hash))
					{
						ULS.SendTraceTag(2401429u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)10, log.Format("Error during file copying, SHA512 hashes differ.", new object[0]));
						return false;
					}
				}
				finally
				{
					((IDisposable)val5)?.Dispose();
				}
				ULS.SendTraceTag(2401430u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, log.Format("Successful validation!", new object[0]));
			}
			if (flag)
			{
				bool flag2 = false;
				foreach (BackupListing.BackupFileInfo file in listing.Files)
				{
					if (chunk.FileName.Equals(file.FileName))
					{
						file.Size += chunk.Size;
						ULS.SendTraceTag(3962823u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)200, log.Format("Updating size for BackupFileInfo {0} to {1}", new object[2] { file.FileName, file.Size }));
						flag2 = true;
						break;
					}
				}
				if (!flag2)
				{
					ULS.SendTraceTag(3962824u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, log.Format("Unable to find BackupFileInfo for file {0}", new object[1] { chunk.FileName }));
					return false;
				}
			}
			else
			{
				listing.Files.Add(new BackupListing.BackupFileInfo
				{
					FileName = chunk.FileName,
					Size = chunk.Size
				});
				listing.Size += chunk.Size;
			}
			return true;
		}
		catch (ThreadAbortException)
		{
		}
		catch (OutOfMemoryException)
		{
			throw;
		}
		catch (Exception ex5)
		{
			ULS.SendTraceTag(2401431u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)10, log.FormatE("Could not write chunk: " + chunk, ex5));
		}
		return false;
	}

	private bool VerifyFileSizeAfterCopy(SeedChunkInfo chunk, IPath destination)
	{
		long fileSize = destination.FileSize;
		if (fileSize != chunk.Offset + chunk.Size)
		{
			ULS.SendTraceTag(4543946u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)10, log.Format("Unexpected file size after writing chunk. Expected {0}, but was {1}. Chunk: {2}", new object[3]
			{
				chunk.Size + chunk.Offset,
				fileSize,
				chunk
			}));
			return false;
		}
		return true;
	}

	public bool IsSeeding()
	{
		return isSeeding;
	}

	public void AbortSeeding()
	{
		isSeeding = false;
	}

	public bool SeedingComplete(UniqueGeneration generation)
	{
		listing.Generation = generation;
		try
		{
			IPath val = directory.Combine("backup.list");
			val.Parent.CreateDirectory();
			listing.Serialize(seedIo, val);
		}
		catch (ThreadAbortException)
		{
		}
		catch (OutOfMemoryException)
		{
			throw;
		}
		catch (Exception ex3)
		{
			ULS.SendTraceTag(7077973u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, log.FormatE("Unable to serialize listing file to path {0}", ex3, new object[1] { directory }));
			return false;
		}
		isSeeding = false;
		return true;
	}

	public bool IsRepartitioning()
	{
		return false;
	}

	public void Dispose()
	{
	}

	public override string ToString()
	{
		return string.Format(CultureInfo.InvariantCulture, "BackupDirectoryTarget[directory={0},validateTransfers={1}]", new object[2] { directory.WindowsPath, validateTransfers });
	}
}
