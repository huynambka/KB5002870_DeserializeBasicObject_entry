using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Microsoft.Office.Web.Common.Util;

namespace Microsoft.Office.Web.Common.SmartStream;

public class SmartStreamRequestHandler : ISmartStreamContainer, ISmartStreamRequestHandler
{
	private ConcurrentDictionary<string, Stream> _smartStreams = new ConcurrentDictionary<string, Stream>();

	public void AddSmartStream(string name, Stream stream)
	{
		if (_smartStreams.ContainsKey(name))
		{
			throw new InvalidOperationException("Attempting to add two smart streams with the same name. The existing one must be cleaned up prior to adding a new one. Name: " + name);
		}
		_smartStreams[name] = stream;
	}

	public void RemoveSmartStream(string name)
	{
		Stream value = null;
		_smartStreams.TryRemove(name, out value);
	}

	public byte[] ReadAt(string streamName, ulong offset, uint amountToRead)
	{
		byte[] array = null;
		if (_smartStreams.TryGetValue(streamName, out var value))
		{
			ulong length = Math.Min(amountToRead, checked((ulong)value.Length - offset));
			return StreamUtils.StreamToBytes(value, offset, length);
		}
		throw new SmartStreamException(SmartStreamException.ErrorType.UnableToFindStream, "Name: " + streamName);
	}

	public ulong GetSize(string streamName)
	{
		ulong num = 0uL;
		if (_smartStreams.TryGetValue(streamName, out var value))
		{
			return checked((ulong)value.Length);
		}
		throw new SmartStreamException(SmartStreamException.ErrorType.UnableToFindStream, $"Name: {streamName}");
	}

	public IEnumerable<ReadAtOutput> BatchedReadAt(IEnumerable<ReadAtInput> readInputs)
	{
		return BatchedReadAt(readInputs, ReadAt);
	}

	public static IEnumerable<ReadAtOutput> BatchedReadAt(IEnumerable<ReadAtInput> readInputs, Func<string, ulong, uint, byte[]> readAtFunc)
	{
		if (readInputs == null || !readInputs.Any())
		{
			throw new BatchedReadAtSmartStreamException(BatchedReadAtSmartStreamException.ErrorType.InvalidReadAtInputs);
		}
		if (readAtFunc == null)
		{
			throw new BatchedReadAtSmartStreamException(BatchedReadAtSmartStreamException.ErrorType.InvalidReadAtFunction);
		}
		List<ReadAtOutput> list = new List<ReadAtOutput>();
		foreach (ReadAtInput readInput in readInputs)
		{
			byte[] array = readAtFunc(readInput.StreamName, readInput.OffsetInStream, readInput.NumberOfBytesToRead);
			if (array == null)
			{
				throw new BatchedReadAtSmartStreamException(BatchedReadAtSmartStreamException.ErrorType.InvalidReadAtOutputs);
			}
			list.Add(new ReadAtOutput
			{
				BytesRead = array,
				Input = readInput
			});
		}
		return list;
	}
}
