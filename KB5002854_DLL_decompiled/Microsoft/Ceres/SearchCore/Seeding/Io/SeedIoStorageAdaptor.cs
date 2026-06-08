using System;
using System.Globalization;
using System.IO;
using Microsoft.Ceres.Common.Utils;
using Microsoft.Ceres.Common.Utils.LogFront.ClientApi;
using Microsoft.Ceres.Common.Utils.LogFront.Uls;
using Microsoft.Ceres.CoreServices.Services.Storage;
using Microsoft.Ceres.Flighting;
using Microsoft.Ceres.SearchCore.FileTransfer;
using Microsoft.Ceres.SearchCore.Services.FileTransfer;
using Microsoft.Ceres.SearchCore.Services.Seeding.Io;

namespace Microsoft.Ceres.SearchCore.Seeding.Io;

public sealed class SeedIoStorageAdaptor : ISeedIo
{
	private readonly ILogFront log = new UlsLogFactory((IClock)null).CreateLogger((LogCategory)0, string.Empty);

	internal readonly IStorage storage;

	private readonly IStreamCopy streamCopy;

	private readonly IPath netPath;

	private readonly IPath memoryPath;

	private StorageFlags ReadFlags => new StorageFlags(FileShare.Read, FileAccess.Read, AddDirectIo(1073741824));

	private StorageFlags SharedReadFlags => new StorageFlags(FileShare.ReadWrite, FileAccess.Read, AddDirectIo(1073741824));

	private StorageFlags WriteFlags => new StorageFlags(FileShare.Read, FileAccess.ReadWrite, AddDirectIo(-1073741824));

	public SeedIoStorageAdaptor(IStorage storage)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		this.storage = storage;
		streamCopy = new StreamCopy();
		netPath = (IPath)(object)new SeedIoPath(this, "tcp");
		memoryPath = (IPath)(object)new SeedIoPath(this, "memory");
	}

	private int AddDirectIo(int storageOptions)
	{
		if (VariantConfiguration.IsFeatureEnabled((ExpFeatureId)88))
		{
			return storageOptions | 0x20000000;
		}
		return storageOptions;
	}

	public IInputStream OpenInputStream(IPath ipath, long position, long size, OpenFlag flags = (OpenFlag)0)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		bool isLocal = ipath.IsLocal;
		try
		{
			StorageFlags val = (((Enum)flags).HasFlag((Enum)(object)(OpenFlag)1) ? SharedReadFlags : ReadFlags);
			IInputStream result = OpenInputStreamInternal(ipath, isLocal, position, size, val);
			((ILevelMessageLogger)log.TraceTag(8198103u, "OpenInputStream", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\Seeding\\Io\\SeedIoStorageAdaptor.cs", 83)).Medium("Opened {0} file {1} for reading, with openFlags {2} and storageFlags: {3}.", new object[4]
			{
				isLocal ? "local" : "remote",
				ipath,
				flags,
				val
			});
			return result;
		}
		catch (IOException ex)
		{
			((ILevelMessageLogger)log.TraceTag(8198105u, "OpenInputStream", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\Seeding\\Io\\SeedIoStorageAdaptor.cs", 90)).Medium("Failed to open {0} input stream {1} with flags {2}: {3}", new object[4]
			{
				isLocal ? "local" : "remote",
				ipath,
				flags,
				ex
			});
			throw Extensions.PreserveStackTrace((Exception)ex);
		}
	}

	private IInputStream OpenInputStreamInternal(IPath ipath, bool local, long position, long size, StorageFlags flags)
	{
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		SeedIoPath path = Verify.NotNullAndOfType<SeedIoPath>((object)ipath);
		VerifyStorageImplementationSet();
		if (local)
		{
			return (IInputStream)(object)DisposeOnException<IStorageContent, SeedIoStorageInputStream>(storage.Open(path.StoragePath, (FileFormat?)null, (IStaticMetadata)null, (IDynamicMetadata)null, flags), (Func<IStorageContent, SeedIoStorageInputStream>)delegate(IStorageContent stream)
			{
				size = VerifySize(position, size, stream.Length, ipath);
				stream.Position = position;
				return new SeedIoStorageInputStream(this, (IPath)(object)path, stream, size);
			});
		}
		return (IInputStream)(object)DisposeOnException(storage.OpenSharedReadStream(path.StoragePath), delegate(Stream stream)
		{
			size = VerifySize(position, size, stream.Length, ipath);
			stream.Position = position;
			return new SeedIoStreamInputStream(this, (IPath)(object)path, stream, size);
		});
	}

	private static T DisposeOnException<TDisposable, T>(TDisposable disposable, Func<TDisposable, T> function) where TDisposable : IDisposable
	{
		try
		{
			return function(disposable);
		}
		catch (Exception)
		{
			disposable.Dispose();
			throw;
		}
	}

	private static long VerifySize(long pos, long requestedSize, long actualSize, IPath path)
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		if (requestedSize < 0)
		{
			requestedSize = Math.Max(0L, actualSize - pos);
		}
		if (pos + requestedSize > actualSize)
		{
			throw new SeedIoException("Requested to open input stream representing {0} bytes from position {1} of file {2}. However, the file is only {3} bytes long. File shorter than expected.", new object[4] { requestedSize, pos, path, actualSize });
		}
		return requestedSize;
	}

	public IOutputStream OpenOutputStream(IPath ipath, long position, long size, OpenFlag flags = (OpenFlag)0)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			SeedIoPath path = Verify.NotNullAndOfType<SeedIoPath>((object)ipath);
			if (path.IsLocal)
			{
				return (IOutputStream)(object)DisposeOnException<IStorageContent, SeedIoStorageOutputStream>(path.Exists ? storage.Open(path.StoragePath, (FileFormat?)null, (IStaticMetadata)null, (IDynamicMetadata)null, WriteFlags) : storage.Create(path.StoragePath, (IStaticMetadata)null, (IDynamicMetadata)null, WriteFlags), (Func<IStorageContent, SeedIoStorageOutputStream>)delegate(IStorageContent stream)
				{
					//IL_004e: Unknown result type (might be due to invalid IL or missing references)
					VerifyCorrectAppendPosition((IPath)(object)path, () => stream.Length, position, flags);
					stream.Position = position;
					return new SeedIoStorageOutputStream((IPath)(object)path, stream, size);
				});
			}
			return (IOutputStream)(object)DisposeOnException(storage.OpenWriteStream(path.StoragePath), delegate(Stream stream)
			{
				stream.Position = position;
				return new SeedIoStreamOutputStream((IPath)(object)path, stream, size);
			});
		}
		catch (IOException ex)
		{
			((ILevelMessageLogger)log.TraceTag(8198107u, "OpenOutputStream", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\Seeding\\Io\\SeedIoStorageAdaptor.cs", 173)).Medium("Failed to open append output stream {0}: {1}", new object[2] { ipath, ex });
			throw Extensions.PreserveStackTrace((Exception)ex);
		}
	}

	private void VerifyCorrectAppendPosition(IPath path, Func<long> size, long appendPosition, OpenFlag flags)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		long num;
		if (((Enum)flags).HasFlag((Enum)(object)(OpenFlag)2) && (num = size()) != appendPosition)
		{
			throw new SeedIoException("Attempted to open {0} for appending at position {1} but file is {2} bytes long.", new object[3] { path, appendPosition, num });
		}
	}

	public IInputStream OpenTcpInputStream(ITcpChannel channel, long virtualChannelSize)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected O, but got Unknown
		return (IInputStream)(object)new SeedIoStreamInputStream(this, netPath, (Stream)new TcpChannelStream(channel, virtualChannelSize), virtualChannelSize);
	}

	public IOutputStream OpenTcpOutputStream(ITcpChannel channel, long virtualChannelSize)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Expected O, but got Unknown
		return (IOutputStream)(object)new SeedIoStreamOutputStream(netPath, (Stream)new TcpChannelStream(channel, virtualChannelSize), virtualChannelSize);
	}

	public IOutputStream CreateMemoryOutputStream(MemoryStream stream, long size = -1L)
	{
		return (IOutputStream)(object)new SeedIoStreamOutputStream(memoryPath, stream, size);
	}

	public IInputStream CreateMemoryInputStream(byte[] data)
	{
		return (IInputStream)(object)new SeedIoStreamInputStream(this, memoryPath, new MemoryStream(data), data.Length);
	}

	public IPath CreateStoragePath(string path)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected O, but got Unknown
		return (IPath)(object)new SeedIoPath(this, new StoragePath(path));
	}

	public IPath CreateWindowsPath(string path)
	{
		return (IPath)(object)new SeedIoPath(this, path);
	}

	internal HashCopyResult Copy(IInputStream input, IOutputStream output, Action<long> progress, bool calculateHash)
	{
		//IL_0114: Expected O, but got Unknown
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Expected O, but got Unknown
		SeedIoInputStream seedIoInputStream = Verify.NotNullAndOfType<SeedIoInputStream>((object)input);
		SeedIoOutputStream seedIoOutputStream = Verify.NotNullAndOfType<SeedIoOutputStream>((object)output);
		long size = seedIoInputStream.Size;
		try
		{
			if (seedIoOutputStream.Size >= 0 && seedIoOutputStream.Size != size)
			{
				throw new SeedIoException("Tried to copy input stream {0} with {1} bytes of data to output stream {2} wanting {3} bytes of data.", new object[4] { input, size, output, seedIoOutputStream.Size });
			}
			if (seedIoInputStream.Copied || seedIoOutputStream.Copied)
			{
				throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "Either input or output streams have already been copied to/from. Input: Copied({0}): {1}. Output: Copied({2}): {3}.", seedIoInputStream.Copied, input, seedIoOutputStream.Copied, output));
			}
			bool copied = (seedIoOutputStream.Copied = true);
			seedIoInputStream.Copied = copied;
			streamCopy.Copy(StreamAdaptors.Wrap(seedIoInputStream).MarkExceptions(SeedIdentifier.Source), StreamAdaptors.Wrap(seedIoOutputStream).MarkExceptions(SeedIdentifier.Target).Hash(out var hashStream, calculateHash)
				.TrackProgress(progress), size);
			return new HashCopyResult(size, hashStream?.GetHash());
		}
		catch (SeedIoException ex)
		{
			SeedIoException ex2 = ex;
			((ILevelMessageLogger)log.TraceTag(8198109u, "Copy", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\Seeding\\Io\\SeedIoStorageAdaptor.cs", 268)).Medium("Failed to copy {0} bytes between streams {1} and {2}: {3}", new object[4] { size, input, output, ex2 });
			throw;
		}
		finally
		{
			seedIoInputStream.Close();
			seedIoOutputStream.Close();
		}
	}

	internal byte[] Hash(IInputStream input, long length)
	{
		SeedIoInputStream seedIoInputStream = Verify.NotNullAndOfType<SeedIoInputStream>((object)input);
		try
		{
			if (seedIoInputStream.Copied)
			{
				throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "Input stream {0} have already been copied from.", new object[1] { input }));
			}
			seedIoInputStream.Copied = true;
			streamCopy.Copy(StreamAdaptors.Wrap(seedIoInputStream), StreamAdaptors.GetVoidStream().Hash(out var hashStream), length);
			return hashStream.GetHash();
		}
		catch (IOException ex)
		{
			((ILevelMessageLogger)log.TraceTag(8198111u, "Hash", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\Seeding\\Io\\SeedIoStorageAdaptor.cs", 300)).Medium("Failed to hash {0} bytes from stream {1}: {2}", new object[3] { length, input, ex });
			throw Extensions.PreserveStackTrace((Exception)ex);
		}
		finally
		{
			seedIoInputStream.Close();
		}
	}

	private void VerifyStorageImplementationSet()
	{
		if (storage == null)
		{
			throw new InvalidOperationException("Attempted to open storage path through adaptor that have not gotten an IStorage to forward request to.");
		}
	}
}
