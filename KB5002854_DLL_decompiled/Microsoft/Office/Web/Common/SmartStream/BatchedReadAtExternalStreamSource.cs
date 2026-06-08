using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Microsoft.Office.Ofc.IO;
using Microsoft.Office.Web.Common.IO;
using Microsoft.Office.Web.Common.Util;

namespace Microsoft.Office.Web.Common.SmartStream;

public sealed class BatchedReadAtExternalStreamSource : IDisposable, IExternalStreamSource
{
	private class ReadAtInputComparer : Comparer<ReadAtOutput>
	{
		public override int Compare(ReadAtOutput x, ReadAtOutput y)
		{
			return x.Input.OffsetInStream.CompareTo(y.Input.OffsetInStream);
		}
	}

	private readonly List<ReadAtInput> _readAtInputs = new List<ReadAtInput>();

	private readonly ulong _amountToRead;

	private readonly ulong _offsetInSmartStream;

	private readonly string _smartStreamName;

	private readonly uint _maxReadAmountAtOnce;

	private Stream _internalStream;

	public IEnumerable<ReadAtInput> Inputs => _readAtInputs;

	public BatchedReadAtExternalStreamSource(string smartStreamName, ulong offsetInSmartStream, ulong amountToRead, uint maxReadAmountAtOnce)
	{
		if (string.IsNullOrWhiteSpace(smartStreamName))
		{
			throw new ArgumentException("smartStreamName");
		}
		if (maxReadAmountAtOnce == 0)
		{
			throw new ArgumentException("maxReadAmountAtOnce");
		}
		_offsetInSmartStream = offsetInSmartStream;
		_amountToRead = amountToRead;
		_smartStreamName = smartStreamName;
		_maxReadAmountAtOnce = maxReadAmountAtOnce;
		BuildInputs();
	}

	public void BuildInternalStream(IEnumerable<ReadAtOutput> readAtOutputs)
	{
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Expected O, but got Unknown
		SortedSet<ReadAtOutput> sortedSet = new SortedSet<ReadAtOutput>(new ReadAtInputComparer());
		foreach (ReadAtInput input in _readAtInputs)
		{
			ReadAtOutput item = readAtOutputs.Single((ReadAtOutput x) => x.Input.Equals(input));
			sortedSet.Add(item);
		}
		_internalStream = (Stream)new ConcatStreamsStream(CreateAndVerifyStreams(sortedSet));
		_readAtInputs.Clear();
	}

	private void BuildInputs()
	{
		ulong num = _amountToRead;
		ulong num2 = _offsetInSmartStream;
		checked
		{
			while (num != 0)
			{
				uint num3 = (uint)Math.Min(_maxReadAmountAtOnce, num);
				ReadAtInput item = new ReadAtInput
				{
					NumberOfBytesToRead = num3,
					OffsetInStream = num2,
					StreamName = _smartStreamName
				};
				_readAtInputs.Add(item);
				num -= num3;
				num2 += num3;
			}
		}
	}

	private IList<Stream> CreateAndVerifyStreams(IEnumerable<ReadAtOutput> readAtOutputs)
	{
		List<Stream> list = new List<Stream>(readAtOutputs.Count());
		ulong num = 0uL;
		checked
		{
			foreach (ReadAtOutput readAtOutput in readAtOutputs)
			{
				ulong num2 = (ulong)readAtOutput.BytesRead.LongLength;
				if (readAtOutput.Input.StreamName != _smartStreamName)
				{
					throw new BatchedReadAtSmartStreamException(BatchedReadAtSmartStreamException.ErrorType.ReadFromWrongStream, "Read from an incorrect stream");
				}
				if (readAtOutput.Input.NumberOfBytesToRead != num2)
				{
					throw new BatchedReadAtSmartStreamException(BatchedReadAtSmartStreamException.ErrorType.ReadWrongNumberOfBytes, "Read a different amount of bytes than requested");
				}
				if (readAtOutput.Input.OffsetInStream != _offsetInSmartStream + num)
				{
					throw new BatchedReadAtSmartStreamException(BatchedReadAtSmartStreamException.ErrorType.ReadWrongNumberOfBytes, "Read at the wrong offset or our responses are not in order");
				}
				num += num2;
				list.Add(new MemoryStream(readAtOutput.BytesRead, writable: false));
			}
			if (_amountToRead != num)
			{
				throw new BatchedReadAtSmartStreamException(BatchedReadAtSmartStreamException.ErrorType.ReadWrongNumberOfBytes, "Total read size does not match the entire size");
			}
			return list;
		}
	}

	public void Dispose()
	{
		if (_internalStream != null)
		{
			_internalStream.Dispose();
		}
		_internalStream = null;
	}

	public ulong GetSize()
	{
		return _amountToRead;
	}

	public byte[] ReadAt(ulong offset, uint amountToRead)
	{
		if (_internalStream == null)
		{
			throw new InvalidOperationException("We must create our stream from the pipe before attempting to read");
		}
		checked
		{
			ulong num = (ulong)_internalStream.Length;
			if (offset > num)
			{
				throw new InvalidOperationException("Attempting to read past the end of the stream");
			}
			amountToRead = (uint)Math.Min(amountToRead, num - offset);
			if (amountToRead == 0)
			{
				return null;
			}
			return StreamUtils.StreamToBytes(_internalStream, offset, amountToRead);
		}
	}
}
