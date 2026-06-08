using System;
using System.IO;
using Cobalt.PerformanceTracing;

namespace Cobalt.Base.IO;

public class FileBytes : Bytes, IDisposable
{
	private const int FileStreamBufferSize = 16;

	private bool _disposed;

	private readonly object _lock = new object();

	private string _filePath;

	private readonly bool _readOnly;

	private Stream _stream;

	private bool _streamPermanentlyClosed;

	private bool _deleted;

	private bool _deleteOnDispose;

	private string _filePathToRenameOnDeleteAndThenDispose;

	private readonly ComponentId _componentId;

	private readonly CreateFileStream _createFileStreamDelegate;

	public bool DoesBackingFileExist => File.Exists(_filePath);

	public override bool CanRead => true;

	public override bool CanWrite => true;

	public override long Length
	{
		get
		{
			lock (_lock)
			{
				return TheStream.Length;
			}
		}
	}

	private Stream TheStream
	{
		get
		{
			EnsureOpen();
			return _stream;
		}
	}

	public static FileBytes FromExisting(string filePath, bool readOnly = false, ComponentId componentId = ComponentId.Nil, CreateFileStream createFileStreamDelegate = null)
	{
		return new FileBytes(filePath, null, initialStreamSetAsDeleteOnDisposeOrGc: false, readOnly, componentId, createFileStreamDelegate);
	}

	public static FileBytes CreateNew(string filePath, ulong initialCapacity = 0uL, bool setDeleteOnDisposeOrGc = false, ComponentId componentId = ComponentId.Nil, CreateFileStream createFileStreamDelegate = null)
	{
		createFileStreamDelegate = createFileStreamDelegate ?? new CreateFileStream(DefaultCreateFileStream);
		using (ComponentTracer.Create(componentId, "CreateNew", "d:\\dbs\\el\\zlt\\dev\\cobalt\\Base\\IO\\Bytes.cs", 1291))
		{
			Stream stream;
			try
			{
				stream = createFileStreamDelegate(filePath, FileMode.Create, FileAccess.ReadWrite, FileShare.Read | FileShare.Delete, 16, setDeleteOnDisposeOrGc ? FileOptions.DeleteOnClose : FileOptions.None);
				stream.SetLength(checked((long)initialCapacity));
			}
			catch (Exception ex)
			{
				Log.WriteTag(23602882u, ComponentId.LocalBackingStore, Log.Level.Error, "FileBytes.CreateNew: Failed to write {0} with exception {1}.", filePath, ex);
				throw;
			}
			return new FileBytes(filePath, stream, setDeleteOnDisposeOrGc, readOnly: false, componentId, createFileStreamDelegate);
		}
	}

	public static FileBytes CreateNew(string filePath, Stream source, bool setDeleteOnDisposeOrGc = false, bool readOnly = false, ComponentId componentId = ComponentId.Nil, CreateFileStream createFileStreamDelegate = null)
	{
		createFileStreamDelegate = createFileStreamDelegate ?? new CreateFileStream(DefaultCreateFileStream);
		using (ComponentTracer.Create(componentId, "CreateNew", "d:\\dbs\\el\\zlt\\dev\\cobalt\\Base\\IO\\Bytes.cs", 1345))
		{
			Stream stream;
			try
			{
				stream = createFileStreamDelegate(filePath, FileMode.Create, FileAccess.ReadWrite, FileShare.Read | FileShare.Delete, 16, setDeleteOnDisposeOrGc ? FileOptions.DeleteOnClose : FileOptions.None);
				if (source != null)
				{
					if (source.CanSeek)
					{
						stream.SetLength(source.Length);
					}
					source.OurCopyTo(stream);
				}
			}
			catch (Exception ex)
			{
				Log.WriteTag(23602883u, ComponentId.LocalBackingStore, Log.Level.Error, "FileBytes.CreateNew: Failed to write {0} with exception {1}.", filePath, ex);
				throw;
			}
			return new FileBytes(filePath, stream, setDeleteOnDisposeOrGc, readOnly, componentId, createFileStreamDelegate);
		}
	}

	public static FileBytes CreateNew(string filePath, Bytes source, bool setDeleteOnDisposeOrGc = false, bool readOnly = false, ComponentId componentId = ComponentId.Nil, CreateFileStream createFileStreamDelegate = null)
	{
		return CreateNew(filePath, new StreamFromBytes(source), setDeleteOnDisposeOrGc, readOnly, componentId, createFileStreamDelegate);
	}

	public void SetDeleteOnDisposeOrGc()
	{
		if (!string.IsNullOrEmpty(_filePathToRenameOnDeleteAndThenDispose))
		{
			throw new InvalidOperationException("Cannot combine DeleteOnDispose RenamingDelete");
		}
		using (ComponentTracer.Create(_componentId, "SetDeleteOnDisposeOrGc", "d:\\dbs\\el\\zlt\\dev\\cobalt\\Base\\IO\\Bytes.cs", 1420))
		{
			if (!_deleteOnDispose)
			{
				EnsureTemporarilyClosed();
				_deleteOnDispose = true;
				EnsureOpen();
			}
		}
	}

	public void SetRenamingDelete(string filePath)
	{
		if (_deleteOnDispose)
		{
			throw new InvalidOperationException("Cannot combine RenamingDelete with DeleteOnDispose");
		}
		_filePathToRenameOnDeleteAndThenDispose = filePath;
	}

	public void Delete()
	{
		using (ComponentTracer.Create(_componentId, "Delete", "d:\\dbs\\el\\zlt\\dev\\cobalt\\Base\\IO\\Bytes.cs", 1451))
		{
			lock (_lock)
			{
				if (_deleted)
				{
					return;
				}
				if (string.IsNullOrEmpty(_filePathToRenameOnDeleteAndThenDispose))
				{
					try
					{
						EnsurePermanentlyClosed();
						if (!string.IsNullOrEmpty(_filePath) && File.Exists(_filePath))
						{
							File.Delete(_filePath);
						}
						_filePath = null;
					}
					catch (Exception ex)
					{
						if (!(ex is FileNotFoundException))
						{
							if (HostServices.Current.IsInternalHostException(ex))
							{
								throw;
							}
							Log.WriteTag(23602884u, ComponentId.LocalBackingStore, Log.Level.Error, "FileBytes failed to delete {0} with exception {1}, ignoring", _filePath, ex);
						}
					}
				}
				else
				{
					EnsureTemporarilyClosed();
					File.Move(_filePath, _filePathToRenameOnDeleteAndThenDispose);
					_filePath = _filePathToRenameOnDeleteAndThenDispose;
					EnsureTemporarilyClosed();
					_deleteOnDispose = true;
					EnsureOpen();
				}
				_deleted = true;
			}
		}
	}

	public void HardDelete()
	{
		using (ComponentTracer.Create(_componentId, "HardDelete", "d:\\dbs\\el\\zlt\\dev\\cobalt\\Base\\IO\\Bytes.cs", 1505))
		{
			lock (_lock)
			{
				EnsurePermanentlyClosed();
				try
				{
					if (!string.IsNullOrEmpty(_filePath) && File.Exists(_filePath))
					{
						File.Delete(_filePath);
					}
					_filePath = null;
				}
				catch (Exception ex)
				{
					if (!(ex is FileNotFoundException))
					{
						if (HostServices.Current.IsInternalHostException(ex))
						{
							throw;
						}
						Log.WriteTag(23602885u, ComponentId.LocalBackingStore, Log.Level.Error, "FileBytes failed to delete {0} with exception {1}, ignoring", _filePath, ex);
					}
				}
				_deleted = true;
			}
		}
	}

	public override void Flush()
	{
		lock (_lock)
		{
			TheStream.Flush();
		}
	}

	public override void SetLength(long value)
	{
		lock (_lock)
		{
			TheStream.SetLength(value);
		}
	}

	public override int Read(Range rangeToRead, byte[] buffer, int offset)
	{
		checked
		{
			lock (_lock)
			{
				TheStream.Position = (long)rangeToRead.First;
				return TheStream.Read(buffer, offset, (int)rangeToRead.Length);
			}
		}
	}

	public override void Write(Range rangeToWrite, byte[] buffer, int offset)
	{
		checked
		{
			lock (_lock)
			{
				TheStream.Position = (long)rangeToWrite.First;
				TheStream.Write(buffer, offset, (int)rangeToWrite.Length);
			}
		}
	}

	public override void EnsureConnected()
	{
	}

	public void Dispose()
	{
		Dispose(disposing: true);
	}

	protected virtual void Dispose(bool disposing)
	{
		if (_disposed)
		{
			return;
		}
		if (disposing)
		{
			using (ComponentTracer.Create(_componentId, "Dispose", "d:\\dbs\\el\\zlt\\dev\\cobalt\\Base\\IO\\Bytes.cs", 1621))
			{
				if (_stream != null)
				{
					_stream.Dispose();
				}
			}
		}
		_stream = null;
		_disposed = true;
	}

	private FileBytes(string filePath, Stream initialStream, bool initialStreamSetAsDeleteOnDisposeOrGc, bool readOnly, ComponentId componentId, CreateFileStream createFileStreamDelegate)
	{
		_filePath = filePath;
		_stream = initialStream;
		_deleteOnDispose = initialStreamSetAsDeleteOnDisposeOrGc;
		_readOnly = readOnly;
		_componentId = componentId;
		_createFileStreamDelegate = createFileStreamDelegate ?? new CreateFileStream(DefaultCreateFileStream);
	}

	public void EnsureOpen()
	{
		if (_streamPermanentlyClosed || _filePath == null)
		{
			throw new ErrorExceptionTag(23602886u, ErrorValue.StoreBusyRetryLater);
		}
		if (_stream != null)
		{
			return;
		}
		using (ComponentTracer.Create(_componentId, "EnsureOpen", "d:\\dbs\\el\\zlt\\dev\\cobalt\\Base\\IO\\Bytes.cs", 1686))
		{
			_stream = new System.IO.BufferedStream(new PositionCachingStream(_createFileStreamDelegate(_filePath, FileMode.Open, _readOnly ? FileAccess.Read : FileAccess.ReadWrite, _readOnly ? (FileShare.ReadWrite | FileShare.Delete) : (FileShare.Read | FileShare.Delete), 16, _deleteOnDispose ? FileOptions.DeleteOnClose : FileOptions.None), takeOwnership: true, cacheLength: true, _componentId), 4096);
		}
	}

	public void EnsurePermanentlyClosed()
	{
		using (ComponentTracer.Create(_componentId, "EnsurePermanentlyClosed", "d:\\dbs\\el\\zlt\\dev\\cobalt\\Base\\IO\\Bytes.cs", 1712))
		{
			lock (_lock)
			{
				if (_stream != null)
				{
					_stream.Close();
					_stream.Dispose();
					_stream = null;
				}
				_streamPermanentlyClosed = true;
			}
		}
	}

	public void Move(string destFilename)
	{
		using (ComponentTracer.Create(_componentId, "Move", "d:\\dbs\\el\\zlt\\dev\\cobalt\\Base\\IO\\Bytes.cs", 1733))
		{
			if (_deleteOnDispose || _deleted)
			{
				throw new InvalidOperationException();
			}
			EnsureTemporarilyClosed();
			File.Move(_filePath, destFilename);
			_filePath = destFilename;
		}
	}

	private void EnsureTemporarilyClosed()
	{
		if (_deleteOnDispose)
		{
			throw new InvalidOperationException("Cannot temporarily close the file when scheduled for delete on close");
		}
		using (ComponentTracer.Create(_componentId, "EnsureTemporarilyClosed", "d:\\dbs\\el\\zlt\\dev\\cobalt\\Base\\IO\\Bytes.cs", 1751))
		{
			lock (_lock)
			{
				if (_stream != null)
				{
					_stream.Close();
					_stream.Dispose();
					_stream = null;
				}
			}
		}
	}

	private static FileStream DefaultCreateFileStream(string path, FileMode mode, FileAccess access, FileShare share, int bufferSize, FileOptions options)
	{
		return new FileStream(path, mode, access, share, bufferSize, options);
	}
}
