using System;
using System.Collections.Generic;
using System.IO;
using Cobalt.Base.IO;
using Cobalt.Serialization;

namespace Cobalt;

public class LogStreamReader
{
	private readonly Stream _stream;

	private readonly byte[] _lengthBuffer = new byte[8];

	private int _countOfBytesReadIntoLengthBuffer;

	private int _lengthToReadIntoBuffer;

	private byte[] _dataBuffer;

	private int _countOfBytesReadIntoDataBuffer;

	private readonly Queue<LogRecord> _entries = new Queue<LogRecord>();

	public bool IsReading { get; private set; }

	public event EventHandler OnNewEntries;

	public event EventHandler OnFinished;

	public LogStreamReader(Stream stream)
	{
		_stream = stream;
		StartRead();
	}

	public LogStreamReader(Atom data)
	{
		CobaltBinaryReader cobaltBinaryReader = new CobaltBinaryReader(data);
		checked
		{
			while (cobaltBinaryReader.IsMoreDataAvailable())
			{
				ulong num = cobaltBinaryReader.ReadUInt64();
				Atom atom = data.MakeAtom(Range.CreateFromFirstAndSize((ulong)cobaltBinaryReader.LogicalPosition, num));
				cobaltBinaryReader.SeekForward((long)num);
				QueueEntry(atom);
			}
		}
	}

	public static IList<LogRecord> GetSerializedEntries(Atom data)
	{
		LogStreamReader logStreamReader = new LogStreamReader(data);
		List<LogRecord> list = new List<LogRecord>();
		LogRecord nextEntry;
		while ((nextEntry = logStreamReader.GetNextEntry()) != null)
		{
			list.Add(nextEntry);
		}
		return list;
	}

	public LogRecord GetNextEntry()
	{
		lock (_entries)
		{
			if (_entries.Count == 0)
			{
				return null;
			}
			return _entries.Dequeue();
		}
	}

	public void StartRead()
	{
		if (IsReading)
		{
			throw new InvalidOperationException("Already reading");
		}
		ReadLength(null);
	}

	private void ReadLength(IAsyncResult asyncResult)
	{
		checked
		{
			try
			{
				IsReading = true;
				int num = ((asyncResult != null) ? _stream.EndRead(asyncResult) : 0);
				_countOfBytesReadIntoLengthBuffer += num;
				if (num == 0 && asyncResult != null)
				{
					if (this.OnFinished != null)
					{
						this.OnFinished(this, EventArgs.Empty);
					}
					IsReading = false;
					return;
				}
				if (_countOfBytesReadIntoLengthBuffer < 8)
				{
					_stream.BeginRead(_lengthBuffer, _countOfBytesReadIntoLengthBuffer, 8 - _countOfBytesReadIntoLengthBuffer, ReadLength, null);
					return;
				}
				if (_countOfBytesReadIntoLengthBuffer > 8)
				{
					throw new CatastrophicBugException();
				}
				_lengthToReadIntoBuffer = (int)BitConverter.ToUInt64(_lengthBuffer, 0);
				_countOfBytesReadIntoLengthBuffer = 0;
				ReadData(null);
			}
			catch (Exception)
			{
				IsReading = false;
			}
		}
	}

	private void ReadData(IAsyncResult asyncResult)
	{
		checked
		{
			try
			{
				int num = ((asyncResult != null) ? _stream.EndRead(asyncResult) : 0);
				_countOfBytesReadIntoDataBuffer += num;
				if (num == 0 && asyncResult != null)
				{
					if (this.OnFinished != null)
					{
						this.OnFinished(this, EventArgs.Empty);
					}
					IsReading = false;
					return;
				}
				if (_dataBuffer == null)
				{
					_dataBuffer = new byte[_lengthToReadIntoBuffer];
				}
				if (_countOfBytesReadIntoDataBuffer < _lengthToReadIntoBuffer)
				{
					_stream.BeginRead(_dataBuffer, _countOfBytesReadIntoDataBuffer, _lengthToReadIntoBuffer - _countOfBytesReadIntoDataBuffer, ReadData, null);
					return;
				}
				Atom atom = Atom.CreateFromArray(_dataBuffer);
				_dataBuffer = null;
				_countOfBytesReadIntoDataBuffer = 0;
				try
				{
					QueueEntry(atom);
				}
				catch (Exception)
				{
				}
				ReadLength(null);
			}
			catch (Exception)
			{
				IsReading = false;
			}
		}
	}

	private void QueueEntry(Atom atom)
	{
		LogRecord logRecord = CobaltSerializable.Deserialize<LogRecord>(atom);
		if (logRecord != null)
		{
			lock (_entries)
			{
				_entries.Enqueue(logRecord);
			}
		}
		if (this.OnNewEntries != null)
		{
			this.OnNewEntries(this, EventArgs.Empty);
		}
	}
}
