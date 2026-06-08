using System;
using System.IO;

namespace Cobalt.Base.IO;

[Serializable]
public sealed class FileAtom : DisposableAtom
{
	private readonly FileBytes _fileBytes;

	public override long Length => _fileBytes.Length;

	public bool DoesBackingFileExist => _fileBytes.DoesBackingFileExist;

	public static FileAtom FromExisting(string filePath)
	{
		return new FileAtom(FileBytes.FromExisting(filePath, readOnly: true));
	}

	public static FileAtom CreateNew(string filePath, Stream source, bool setDeleteOnDisposeOrGc = false, CreateFileStream createFileStreamDelegate = null)
	{
		return new FileAtom(FileBytes.CreateNew(filePath, source, setDeleteOnDisposeOrGc, readOnly: true, ComponentId.Nil, createFileStreamDelegate));
	}

	public static FileAtom CreateNew(string filePath, Bytes source, bool setDeleteOnDisposeOrGc = false, CreateFileStream createFileStreamDelegate = null)
	{
		return new FileAtom(FileBytes.CreateNew(filePath, source, setDeleteOnDisposeOrGc, readOnly: true, ComponentId.Nil, createFileStreamDelegate));
	}

	public void SetDeleteOnDisposeOrGc()
	{
		_fileBytes.SetDeleteOnDisposeOrGc();
	}

	public void SetRenamingDelete(string filePath)
	{
		_fileBytes.SetRenamingDelete(filePath);
	}

	public void Delete()
	{
		_fileBytes.Delete();
	}

	public void HardDelete()
	{
		_fileBytes.HardDelete();
	}

	public override int Read(Range rangeToRead, byte[] buffer, int offset)
	{
		return _fileBytes.Read(rangeToRead, buffer, offset);
	}

	public override void EnsureConnected()
	{
		_fileBytes.EnsureConnected();
	}

	public override void Dispose()
	{
		_fileBytes.Dispose();
	}

	public void EnsureOpen()
	{
		_fileBytes.EnsureOpen();
	}

	public void EnsurePermanentlyClosed()
	{
		_fileBytes.EnsurePermanentlyClosed();
	}

	public void Move(string destFilename)
	{
		_fileBytes.Move(destFilename);
	}

	private FileAtom(FileBytes fileBytes)
	{
		_fileBytes = fileBytes;
	}
}
