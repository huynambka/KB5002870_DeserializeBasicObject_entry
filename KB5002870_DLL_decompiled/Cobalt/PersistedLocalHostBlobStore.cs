using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using Cobalt.Base;
using Cobalt.Base.Collections;
using Cobalt.Base.IO;
using Cobalt.BlobStorage;

namespace Cobalt;

public class PersistedLocalHostBlobStore : LocalHostBlobStoreBase<PersistedLocalHostBlobStore.Config, PersistedLocalHostBlobStore.PersistedLocalStoreBlob>
{
	public new class Config : LocalHostBlobStoreBase<Config, PersistedLocalStoreBlob>.Config
	{
	}

	public class PersistedLocalStoreBlob : LocalStoreBlob
	{
		private FileAtom _fileAtom;

		public override BackingStoreKind BackingStoreKind => BackingStoreKind.Disk;

		public bool IsCommitted { get; private set; }

		public PersistedLocalStoreBlob(ulong hostBlobId, ulong bsn, FileAtom data, BlobChangeFrequency changeFrequency, BlobTag tag, BlobCommitType commitType, bool isCommitted)
			: base(hostBlobId, bsn, (Atom)data, changeFrequency, tag, commitType)
		{
			IsCommitted = isCommitted;
			_fileAtom = data;
		}

		public PersistedLocalStoreBlob CommittedFromMultiSession(PersistedLocalHostBlobStore store)
		{
			if (!IsCommitted)
			{
				throw new InvalidOperationException();
			}
			if (base.CommitType != BlobCommitType.MultiSessionUpdateBlob)
			{
				throw new InvalidOperationException();
			}
			_fileAtom.Move(store._backingFolder.GetChildFile(GetFilename(base.HostBlobId, base.Bsn, base.ChangeFrequency, base.Tag, BlobCommitType.CommittedBlob)));
			FileAtom fileAtom = _fileAtom;
			_fileAtom = null;
			return new PersistedLocalStoreBlob(base.HostBlobId, base.Bsn, fileAtom, base.ChangeFrequency, base.Tag, BlobCommitType.CommittedBlob, isCommitted: true);
		}

		protected override void Dispose(bool disposing)
		{
			base.Dispose(disposing);
			if (disposing && _fileAtom != null)
			{
				if (!IsCommitted)
				{
					Delete();
				}
				_fileAtom.Dispose();
				_fileAtom = null;
			}
		}

		public void Commit()
		{
			if (IsCommitted)
			{
				throw new InvalidOperationException();
			}
			IsCommitted = true;
		}

		public void Delete()
		{
			_fileAtom.SetRenamingDelete(FilePath.TempDirectory.GetChildFile($"{ArrayGuid.NewGuid()}.dat"));
			_fileAtom.Delete();
		}
	}

	private static readonly Regex RegExBlobFileName = new Regex("^BLOB-(\\d+),(\\d+),(Frequent|Infrequent|Unknown|Nil),(General|HashedData|LeafOrOdbData|HashedAndLeafOrOdbData)(,(CommittedBlob|MultiSessionUpdateBlob))?$");

	private readonly FilePath _backingFolder;

	private DisposalDictionary<ulong, PersistedLocalStoreBlob> _blobs;

	protected override IDictionary<ulong, PersistedLocalStoreBlob> Blobs => _blobs;

	public PersistedLocalHostBlobStore(FilePath backingFolder, Config config, bool synchronize, bool loadExisting)
		: base(config, synchronize, (HostBlobStoreIds)null)
	{
		if (!backingFolder.IsFolderPath)
		{
			throw new ArgumentException();
		}
		if (!Directory.Exists(backingFolder))
		{
			Directory.CreateDirectory(backingFolder);
		}
		_backingFolder = backingFolder;
		_blobs = new DisposalDictionary<ulong, PersistedLocalStoreBlob>();
		if (loadExisting)
		{
			Load();
		}
	}

	protected override PersistedLocalStoreBlob AllocateBlob(ulong hostBlobId, ulong bsn, Atom data, BlobChangeFrequency changeFrequency, BlobTag tag, BlobCommitType commitType)
	{
		FilePath childFile = _backingFolder.GetChildFile(GetFilename(hostBlobId, bsn, changeFrequency, tag, commitType));
		FileAtom data2 = FileAtom.CreateNew(childFile, data);
		return new PersistedLocalStoreBlob(hostBlobId, bsn, data2, changeFrequency, tag, commitType, isCommitted: false);
	}

	protected override void CommitBlobStoreCore(bool deleteAllExistingState, IEnumerable<ulong> deletes, IEnumerable<ulong> multiSessionUpdateCommits, DisposalDictionary<ulong, PersistedLocalStoreBlob> blobUpdates)
	{
		if (deleteAllExistingState)
		{
			deletes = _blobs.Keys.ToArray();
		}
		foreach (ulong delete in deletes)
		{
			if (_blobs.TryGetValue(delete, out var value))
			{
				value.Delete();
				_blobs.Remove(delete);
			}
		}
		foreach (ulong multiSessionUpdateCommit in multiSessionUpdateCommits)
		{
			if (!_blobs.TryGetValue(multiSessionUpdateCommit, out var value2))
			{
				throw new InvalidOperationException();
			}
			_blobs[multiSessionUpdateCommit] = value2.CommittedFromMultiSession(this);
		}
		foreach (KeyValuePair<ulong, PersistedLocalStoreBlob> blobUpdate in blobUpdates)
		{
			blobUpdate.Value.Commit();
		}
		DisposalDictionary<ulong, PersistedLocalStoreBlob> disposalDictionary = new DisposalDictionary<ulong, PersistedLocalStoreBlob>(enableDispose: false);
		_blobs.MoveFrom(blobUpdates, disposalDictionary);
		foreach (KeyValuePair<ulong, PersistedLocalStoreBlob> item in disposalDictionary)
		{
			item.Value.Delete();
			disposalDictionary.Dispose();
		}
	}

	protected override void Dispose(bool disposing)
	{
		if (!disposing || _blobs == null)
		{
			return;
		}
		try
		{
			if (Lock != null)
			{
				Lock.EnterReadLock();
			}
			_blobs.Dispose();
			_blobs = null;
		}
		finally
		{
			if (Lock != null)
			{
				Lock.ExitWriteLock();
			}
		}
	}

	private void Load()
	{
		IHostBlobStoreIdAllocator hostBlobStoreIdAllocator = CreateIdAllocator();
		DirectoryInfo directoryInfo = new DirectoryInfo(_backingFolder);
		foreach (FileInfo item in directoryInfo.EnumerateFiles("BLOB-*", SearchOption.TopDirectoryOnly))
		{
			PersistedLocalStoreBlob persistedLocalStoreBlob = LoadBlob(new FilePath(item.FullName));
			if (persistedLocalStoreBlob == null)
			{
				continue;
			}
			if (_blobs.TryGetValue(persistedLocalStoreBlob.HostBlobId, out var value))
			{
				if (value.Bsn < persistedLocalStoreBlob.Bsn)
				{
					_blobs[persistedLocalStoreBlob.HostBlobId] = persistedLocalStoreBlob;
				}
				else
				{
					persistedLocalStoreBlob.Delete();
				}
			}
			else
			{
				_blobs.Add(persistedLocalStoreBlob.HostBlobId, persistedLocalStoreBlob);
			}
			hostBlobStoreIdAllocator.EnsureUpToBsn(persistedLocalStoreBlob.Bsn);
			hostBlobStoreIdAllocator.EnsureUpToHostBlobId(persistedLocalStoreBlob.HostBlobId);
		}
		CommitIdAllocation(hostBlobStoreIdAllocator, TransactionContext.Normal);
	}

	private static string GetFilename(ulong hostBlobId, ulong bsn, BlobChangeFrequency changeFrequency, BlobTag tag, BlobCommitType commitType)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("BLOB-");
		stringBuilder.Append(hostBlobId);
		stringBuilder.Append(",");
		stringBuilder.Append(bsn);
		stringBuilder.Append(",");
		switch (changeFrequency)
		{
		case BlobChangeFrequency.Frequent:
			stringBuilder.Append("Frequent");
			break;
		case BlobChangeFrequency.Infrequent:
			stringBuilder.Append("Infrequent");
			break;
		case BlobChangeFrequency.Unknown:
			stringBuilder.Append("Unknown");
			break;
		default:
			throw new MissingCodeException();
		}
		stringBuilder.Append(",");
		switch (tag)
		{
		case BlobTag.General:
			stringBuilder.Append("General");
			break;
		case BlobTag.HashedData:
			stringBuilder.Append("HashedData");
			break;
		case BlobTag.LeafOrOdbData:
			stringBuilder.Append("LeafOrOdbData");
			break;
		default:
			throw new MissingCodeException();
		}
		stringBuilder.Append(",");
		switch (commitType)
		{
		case BlobCommitType.CommittedBlob:
			stringBuilder.Append("CommittedBlob");
			break;
		case BlobCommitType.MultiSessionUpdateBlob:
			stringBuilder.Append("MultiSessionUpdateBlob");
			break;
		default:
			throw new MissingCodeException();
		}
		return stringBuilder.ToString();
	}

	private static PersistedLocalStoreBlob LoadBlob(FilePath filePath)
	{
		Match match = RegExBlobFileName.Match(filePath.Filename);
		if (!match.Success || match.Groups[1].Captures.Count != 1)
		{
			return null;
		}
		if (!ulong.TryParse(match.Groups[1].Captures[0].Value, out var result))
		{
			return null;
		}
		if (!ulong.TryParse(match.Groups[2].Captures[0].Value, out var result2))
		{
			return null;
		}
		BlobChangeFrequency changeFrequency;
		if (match.Groups[3].Captures[0].Value == "Frequent")
		{
			changeFrequency = BlobChangeFrequency.Frequent;
		}
		else if (match.Groups[3].Captures[0].Value == "Infrequent")
		{
			changeFrequency = BlobChangeFrequency.Infrequent;
		}
		else
		{
			if (!(match.Groups[3].Captures[0].Value == "Unknown") && !(match.Groups[3].Captures[0].Value == "Nil"))
			{
				return null;
			}
			changeFrequency = BlobChangeFrequency.Unknown;
		}
		BlobTag tag;
		if (match.Groups[4].Captures[0].Value == "General")
		{
			tag = BlobTag.General;
		}
		else if (match.Groups[4].Captures[0].Value == "HashedData")
		{
			tag = BlobTag.HashedData;
		}
		else if (match.Groups[4].Captures[0].Value == "LeafOrOdbData")
		{
			tag = BlobTag.LeafOrOdbData;
		}
		else
		{
			if (!(match.Groups[4].Captures[0].Value == "HashedAndLeafOrOdbData"))
			{
				return null;
			}
			tag = BlobTag.HashedData | BlobTag.LeafOrOdbData;
		}
		BlobCommitType commitType;
		if (!match.Groups[6].Success)
		{
			commitType = BlobCommitType.CommittedBlob;
		}
		else if (match.Groups[6].Captures[0].Value == "CommittedBlob")
		{
			commitType = BlobCommitType.CommittedBlob;
		}
		else
		{
			if (!(match.Groups[6].Captures[0].Value == "MultiSessionUpdateBlob"))
			{
				return null;
			}
			commitType = BlobCommitType.MultiSessionUpdateBlob;
		}
		return new PersistedLocalStoreBlob(result, result2, FileAtom.FromExisting(filePath), changeFrequency, tag, commitType, isCommitted: true);
	}
}
