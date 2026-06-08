using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Microsoft.Ceres.Common.Utils;
using Microsoft.Ceres.CoreServices.Services.Logging;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Ceres.SearchCore.Services;
using Microsoft.Ceres.SearchCore.Services.Seeding;
using Microsoft.Ceres.SearchCore.Services.Seeding.Io;
using Microsoft.Ceres.SearchCore.Utils;

namespace Microsoft.Ceres.SearchCore.Seeding;

public sealed class BackupDirectorySource : ISeedSource
{
	private sealed class BackupSnapshot : ISnapshot
	{
		public long SnapshotId { get; private set; }

		public DateTime SnapshotTime { get; internal set; }

		public long ApproximateSize { get; internal set; }

		public IEnumerable<SeedChunkInfo> Chunks { get; internal set; }

		public UniqueGeneration Generation { get; private set; }

		public BackupSnapshot(UniqueGeneration generation)
		{
			Generation = generation;
		}

		public void Release()
		{
			SnapshotId = -1L;
		}

		public void CouldNotReadAllChunks(Exception exception)
		{
		}
	}

	private readonly LogContext log;

	private readonly IPath directory;

	private readonly bool allowMove;

	private readonly IPath listingFilePath;

	private readonly ISeedIo seedIo;

	public BackupDirectorySource(IPath directory, bool allowMove, bool validateTransfer, string indexSystemName, ISeedIo seedIo)
	{
		log = LoggingUtils.GetLogger(GetType(), indexSystemName, (string)null);
		this.seedIo = seedIo;
		this.directory = directory;
		this.allowMove = allowMove && directory.IsLocal;
		if (this.allowMove != allowMove)
		{
			ULS.SendTraceTag(2401413u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, log.Format("Ignoring that allowMove was true because the path to restore from is not local.", new object[0]));
		}
		listingFilePath = directory.Combine("backup.list");
		ULS.SendTraceTag(2401414u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, log.Format("Checking file path {0}", new object[1] { listingFilePath.WindowsPath }));
		if (!listingFilePath.Exists)
		{
			throw new FileNotFoundException("Backup listing file not found. This directory does not appear to contain a real backup.", listingFilePath.WindowsPath);
		}
	}

	public ISnapshot PrepareSnapshot()
	{
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Expected O, but got Unknown
		ULS.SendTraceTag(2401415u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, log.Format("Preparing snapshot from backup", new object[0]));
		BackupListing backupListing;
		try
		{
			ULS.SendTraceTag(2401416u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)100, log.Format("Reading listing file from path {0}", new object[1] { listingFilePath }));
			backupListing = BackupListing.Deserialize(seedIo, listingFilePath);
		}
		catch (IOException ex)
		{
			ULS.SendTraceTag(2401417u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)10, log.FormatE("Error while reading backup listing file.", (Exception)ex));
			return null;
		}
		IEnumerable<SeedChunkInfo> chunks;
		if (allowMove)
		{
			chunks = CollapseFilesToFolders(backupListing.Files);
		}
		else
		{
			List<SeedChunkInfo> list = new List<SeedChunkInfo>();
			foreach (BackupListing.BackupFileInfo file in backupListing.Files)
			{
				SeedChunkInfo val = new SeedChunkInfo();
				val.FileName = file.FileName;
				val.Size = file.Size;
				list.Add(val);
			}
			chunks = list;
		}
		BackupSnapshot backupSnapshot = new BackupSnapshot(backupListing.Generation);
		backupSnapshot.ApproximateSize = backupListing.Size;
		backupSnapshot.Chunks = chunks;
		backupSnapshot.SnapshotTime = backupListing.SnapshotTime;
		return (ISnapshot)(object)backupSnapshot;
	}

	public ISnapshot PrepareFirstPhaseBackupSnapshot()
	{
		return PrepareSnapshot();
	}

	public ISnapshot PrepareSecondPhaseBackupSnapshot(ISnapshot firstPhaseSnapshot)
	{
		Verify.NotNull<ISnapshot>(firstPhaseSnapshot);
		BackupSnapshot backupSnapshot = new BackupSnapshot(firstPhaseSnapshot.Generation);
		backupSnapshot.ApproximateSize = 0L;
		backupSnapshot.Chunks = new List<SeedChunkInfo>();
		backupSnapshot.SnapshotTime = firstPhaseSnapshot.SnapshotTime;
		return (ISnapshot)(object)backupSnapshot;
	}

	public ISnapshot PrepareRepartitionedSnapshot(int sourceFragmentIndex, int targetFragmentIndex)
	{
		throw new NotImplementedException();
	}

	public IInputStream ReadChunk(ISnapshot snapshot, SeedChunkInfo chunk)
	{
		Verify.NotNull<SeedChunkInfo>(chunk);
		try
		{
			return seedIo.OpenInputStream(directory.Combine(chunk.FileName), 0L, chunk.Size, (OpenFlag)0);
		}
		catch (IOException ex)
		{
			ULS.SendTraceTag(2401418u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)10, log.FormatE("Error while reading chunk " + chunk, (Exception)ex));
			snapshot.CouldNotReadAllChunks((Exception)ex);
			return null;
		}
	}

	public IInputStream ReadChunk(ISnapshot snapshot, SeedChunkInfo chunk, int targetFragIndex)
	{
		throw new NotImplementedException();
	}

	public Version IndexVersion()
	{
		try
		{
			BackupListing backupListing = BackupListing.Deserialize(seedIo, listingFilePath);
			return backupListing.IndexVersion;
		}
		catch (IOException ex)
		{
			ULS.SendTraceTag(3457164u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)15, log.FormatE("Error while reading backup listing file.", (Exception)ex));
			return null;
		}
	}

	public string[] DiskLocations()
	{
		return new string[1] { directory.WindowsPath };
	}

	public long GetSizeEstimate()
	{
		try
		{
			ULS.SendTraceTag(2401419u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)100, log.Format("reading listing file from path {0}", new object[1] { listingFilePath }));
			BackupListing backupListing = BackupListing.Deserialize(seedIo, listingFilePath);
			return backupListing.Size;
		}
		catch (IOException ex)
		{
			ULS.SendTraceTag(2401420u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)15, log.FormatE("Error while reading backup listing file.", (Exception)ex));
			return 0L;
		}
	}

	private IEnumerable<SeedChunkInfo> CollapseFilesToFolders(IEnumerable<BackupListing.BackupFileInfo> files)
	{
		return (from x in files
			group x by x.FileName.Substring(0, (x.FileName + Path.DirectorySeparatorChar).IndexOf(Path.DirectorySeparatorChar))).Select(delegate(IGrouping<string, BackupListing.BackupFileInfo> rootFolder)
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Expected O, but got Unknown
			SeedChunkInfo val = new SeedChunkInfo();
			val.FileName = rootFolder.Key;
			val.Size = rootFolder.Sum((BackupListing.BackupFileInfo x) => x.Size);
			val.LocalFilePath = directory.Combine(rootFolder.Key).WindowsPath;
			return val;
		});
	}
}
