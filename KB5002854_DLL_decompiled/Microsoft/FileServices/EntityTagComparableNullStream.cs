using System;
using System.IO;
using Microsoft.SharePoint.Client;

namespace Microsoft.FileServices;

internal class EntityTagComparableNullStream : Stream, IEntityTagComparer
{
	private readonly FileSystemItem m_item;

	public override bool CanRead => Stream.Null.CanRead;

	public override bool CanSeek => Stream.Null.CanSeek;

	public override bool CanWrite => Stream.Null.CanWrite;

	public override long Length => Stream.Null.Length;

	public override long Position
	{
		get
		{
			return Stream.Null.Position;
		}
		set
		{
			Stream.Null.Position = value;
		}
	}

	public EntityTagComparableNullStream(FileSystemItem item)
	{
		if (item == null)
		{
			throw new ArgumentNullException("item");
		}
		m_item = item;
	}

	public override void Close()
	{
		m_item.Dispose();
		base.Close();
	}

	bool IEntityTagComparer.Matches(string currentETag)
	{
		string expectedETag;
		return ((IEntityTagComparer)this).Matches(currentETag, out expectedETag);
	}

	bool IEntityTagComparer.Matches(string currentETag, out string expectedETag)
	{
		return ((IEntityTagComparer)m_item).Matches(currentETag, out expectedETag);
	}

	public override void Flush()
	{
		Stream.Null.Flush();
	}

	public override int Read(byte[] buffer, int offset, int count)
	{
		return Stream.Null.Read(buffer, offset, count);
	}

	public override long Seek(long offset, SeekOrigin origin)
	{
		return Stream.Null.Seek(offset, origin);
	}

	public override void SetLength(long value)
	{
		Stream.Null.SetLength(value);
	}

	public override void Write(byte[] buffer, int offset, int count)
	{
		Stream.Null.Write(buffer, offset, count);
	}
}
