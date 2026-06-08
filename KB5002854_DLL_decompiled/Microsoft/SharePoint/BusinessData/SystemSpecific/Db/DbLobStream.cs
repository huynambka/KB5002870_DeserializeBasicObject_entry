using System;
using System.Data;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Text;
using Microsoft.BusinessData;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.SystemSpecific.Db;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
internal sealed class DbLobStream : Stream
{
	public enum StreamType
	{
		Byte,
		Character
	}

	private IDataRecord dataRecord;

	private long position;

	private StreamType streamType;

	public override bool CanWrite => false;

	public override bool CanRead => true;

	public override bool CanSeek => true;

	public override long Position
	{
		get
		{
			return position;
		}
		set
		{
			if (value < position || value > Length)
			{
				throw new ArgumentOutOfRangeException("value", Resources.ResourceManager.GetString("ApplicationRegistry_DbLobStream_ReverseSeek"));
			}
			if (value % 2 != 0)
			{
				throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_DbLobStream_CharStreamMisalignedAccess"), "value");
			}
			position = value;
		}
	}

	public override long Length
	{
		get
		{
			if (streamType == StreamType.Byte)
			{
				return dataRecord.GetBytes(0, position, null, 0, 0);
			}
			if (streamType == StreamType.Character)
			{
				return dataRecord.GetChars(0, position / 2, null, 0, 0) * 2;
			}
			throw new InvalidProgramException();
		}
	}

	internal DbLobStream(IDataRecord dataRecord, StreamType streamType)
	{
		if ((dataRecord.GetFieldType(0).Equals(typeof(char[])) && streamType != StreamType.Character) || (dataRecord.GetFieldType(0).Equals(typeof(byte[])) && streamType != StreamType.Byte))
		{
			throw new InvalidCastException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_DbLobStream_StreamCastInvalid"), new object[2]
			{
				dataRecord.GetFieldType(0).Name,
				streamType.ToString()
			}));
		}
		this.dataRecord = dataRecord;
		position = 0L;
		this.streamType = streamType;
	}

	public override long Seek(long offset, SeekOrigin origin)
	{
		switch (origin)
		{
		case SeekOrigin.Begin:
			Position = offset;
			return Position;
		case SeekOrigin.Current:
			Position += offset;
			return Position;
		case SeekOrigin.End:
			Position = Length + offset;
			return Position;
		default:
			throw new InvalidProgramException();
		}
	}

	public override void SetLength(long value)
	{
		throw new NotSupportedException();
	}

	public override void Flush()
	{
		throw new NotSupportedException();
	}

	public override int Read(byte[] buffer, int offset, int count)
	{
		if (buffer == null)
		{
			throw new ArgumentNullException("buffer");
		}
		if (streamType == StreamType.Byte)
		{
			int num = Convert.ToInt32(dataRecord.GetBytes(0, position, buffer, offset, count));
			position += num;
			return num;
		}
		if (streamType == StreamType.Character)
		{
			if (buffer.Length % 2 != 0)
			{
				throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_DbLobStream_CharStreamMisalignedAccess"), "buffer");
			}
			if (offset % 2 != 0)
			{
				throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_DbLobStream_CharStreamMisalignedAccess"), "offset");
			}
			if (count % 2 != 0)
			{
				throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_DbLobStream_CharStreamMisalignedAccess"), "count");
			}
			char[] array = new char[buffer.Length / 2];
			int num2 = Convert.ToInt32(dataRecord.GetChars(0, position / 2, array, offset / 2, count / 2) * 2);
			position += num2;
			Encoding.Unicode.GetBytes(array, offset / 2, count / 2, buffer, offset);
			return num2;
		}
		throw new InvalidProgramException();
	}

	public override void Write(byte[] buffer, int offset, int count)
	{
		throw new NotSupportedException();
	}
}
