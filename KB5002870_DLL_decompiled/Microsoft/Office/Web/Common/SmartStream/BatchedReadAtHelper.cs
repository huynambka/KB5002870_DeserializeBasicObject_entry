using System;
using System.Collections.Generic;
using System.Linq;

namespace Microsoft.Office.Web.Common.SmartStream;

public sealed class BatchedReadAtHelper
{
	private readonly List<BatchedReadAtExternalStreamSource> _batchedSources = new List<BatchedReadAtExternalStreamSource>();

	private readonly Func<IEnumerable<ReadAtInput>, IEnumerable<ReadAtOutput>> _batchedReader;

	private readonly uint _maximumAmountToRead;

	public BatchedReadAtHelper(Func<IEnumerable<ReadAtInput>, IEnumerable<ReadAtOutput>> batchedReader, uint minimumAmountToRead, uint maximumAmountToRead)
	{
		if (batchedReader == null)
		{
			throw new ArgumentNullException("batchedReader");
		}
		if (maximumAmountToRead == 0)
		{
			throw new ArgumentException("maximumAmountToRead");
		}
		_batchedReader = batchedReader;
		_maximumAmountToRead = maximumAmountToRead;
	}

	public BatchedReadAtHelper(Func<IEnumerable<ReadAtInput>, IEnumerable<ReadAtOutput>> batchedReader, uint maximumAmountToRead)
	{
		if (batchedReader == null)
		{
			throw new ArgumentNullException("batchedReader");
		}
		if (maximumAmountToRead == 0)
		{
			throw new ArgumentException("maximumAmountToRead");
		}
		_batchedReader = batchedReader;
		_maximumAmountToRead = maximumAmountToRead;
	}

	public void AddSource(BatchedReadAtExternalStreamSource source)
	{
		if (source == null)
		{
			throw new ArgumentNullException("source");
		}
		_batchedSources.Add(source);
	}

	public void ReadFromAllSources()
	{
		IList<ReadAtInput> allReadAtInputs = GetAllReadAtInputs();
		if (allReadAtInputs == null || allReadAtInputs.Count == 0)
		{
			return;
		}
		List<ReadAtOutput> list = new List<ReadAtOutput>();
		while (allReadAtInputs.Count > 0)
		{
			IEnumerable<ReadAtInput> enumerable = BuildInputsToRead(allReadAtInputs);
			IEnumerable<ReadAtOutput> collection = _batchedReader(enumerable);
			list.AddRange(collection);
			foreach (ReadAtInput item in enumerable)
			{
				allReadAtInputs.Remove(item);
			}
		}
		foreach (BatchedReadAtExternalStreamSource batchedSource in _batchedSources)
		{
			batchedSource.BuildInternalStream(list);
		}
	}

	private IList<ReadAtInput> GetAllReadAtInputs()
	{
		if (_batchedSources.Count == 0)
		{
			return null;
		}
		List<ReadAtInput> list = new List<ReadAtInput>();
		foreach (BatchedReadAtExternalStreamSource batchedSource in _batchedSources)
		{
			if (batchedSource.Inputs != null && batchedSource.Inputs.Count() != 0)
			{
				list.AddRange(batchedSource.Inputs);
			}
		}
		return list;
	}

	private IEnumerable<ReadAtInput> BuildInputsToRead(IEnumerable<ReadAtInput> allReadInputs)
	{
		List<ReadAtInput> list = new List<ReadAtInput>();
		uint num = 0u;
		checked
		{
			foreach (ReadAtInput allReadInput in allReadInputs)
			{
				uint numberOfBytesToRead = allReadInput.NumberOfBytesToRead;
				if (list.Count == 0 || num + numberOfBytesToRead <= _maximumAmountToRead)
				{
					list.Add(allReadInput);
					num += numberOfBytesToRead;
				}
			}
			return list;
		}
	}
}
