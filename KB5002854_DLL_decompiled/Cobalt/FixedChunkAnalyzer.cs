using System;
using System.Collections.Generic;
using Cobalt.Base;
using Cobalt.Base.IO;
using Cobalt.Serialization;
using Cobalt.SerializationElements;

namespace Cobalt;

public class FixedChunkAnalyzer : UnitOfChangeAnalyzer
{
	private static readonly IdNamespace IdNamespace = new IdNamespace { 
	{
		typeof(FixedChunkAnalyzerElement),
		1
	} };

	private readonly ulong _chunkSize;

	private long _nextChunkStart;

	private long _currentInputLimit;

	private bool _reachedEndOfInput;

	private readonly SignatureGenerator _signatureGenerator;

	private readonly byte[] _signaturePreallocBuffer;

	internal static readonly Guid FixedAnalyzerProperSignatureGenerationKillSwitchId = new Guid("{f3be4585-8b8b-4dfd-b534-dcab68480230}");

	public FixedChunkAnalyzer(UnitOfChangeAnalysis.Config config)
	{
		_chunkSize = config.SimpleChunkSize;
		if (config.GenerateHashSignaturesForSimpleChunking)
		{
			_signatureGenerator = new SignatureGenerator();
			_signaturePreallocBuffer = new byte[4096];
		}
	}

	public FixedChunkAnalyzer(ulong chunkSize)
	{
		_chunkSize = chunkSize;
	}

	public FixedChunkAnalyzer(UnitOfChangeAnalyzerElement element)
		: base(element)
	{
		checked
		{
			using (new PushIdNamespace(IdNamespace))
			{
				FixedChunkAnalyzerElement fixedChunkAnalyzerElement = element.FindChild<FixedChunkAnalyzerElement>();
				_chunkSize = fixedChunkAnalyzerElement.ChunkSize;
				_nextChunkStart = (long)fixedChunkAnalyzerElement.NextChunkStart;
				_currentInputLimit = (long)fixedChunkAnalyzerElement.CurrentInputLimit;
				_reachedEndOfInput = fixedChunkAnalyzerElement.ReachedEndOfInput;
				_signatureGenerator = fixedChunkAnalyzerElement.SignatureGenerator;
			}
		}
	}

	internal FixedChunkAnalyzer(UnitOfChangeAnalysis.Config config, long nextChunkStart)
		: this(config)
	{
		_nextChunkStart = nextChunkStart;
		_currentInputLimit = nextChunkStart;
	}

	public override FindNextChunkResult FindNextChunk(CobaltRandomAccessBinaryReader reader, bool endOfReaderIsEndOfStream)
	{
		checked
		{
			if (!KillSwitch.IsActive(FixedAnalyzerProperSignatureGenerationKillSwitchId, "03/26/2018", "FixedChunkAnalyzer signature generation"))
			{
				if (_reachedEndOfInput && !endOfReaderIsEndOfStream)
				{
					throw new InvalidOperationException("Already reached end of stream, but endOfReaderIsEndOfStream is now false");
				}
				long num = Math.Min((long)_chunkSize - (_currentInputLimit - _nextChunkStart), 1048576 - (_currentInputLimit - _nextChunkStart));
				if (_signatureGenerator == null)
				{
					long num2 = reader.SeekForward(num);
					_currentInputLimit += num2;
				}
				else
				{
					long num3 = num;
					int readCount;
					do
					{
						reader.ReadBytes(_signaturePreallocBuffer, (int)Math.Min(_signaturePreallocBuffer.Length, num3), out var readBytes, out readCount);
						_signatureGenerator.Add(readBytes, 0, readCount);
						num3 -= readCount;
						_currentInputLimit += readCount;
					}
					while (readCount > 0);
				}
			}
			else
			{
				if (_reachedEndOfInput && !endOfReaderIsEndOfStream)
				{
					throw new InvalidOperationException("Already reached end of stream, but endOfReaderIsEndOfStream is now false");
				}
				if (_signatureGenerator == null)
				{
					long num4 = reader.SeekForward(long.MaxValue);
					_currentInputLimit += num4;
				}
				else
				{
					int readCount2;
					do
					{
						reader.ReadBytes(_signaturePreallocBuffer, _signaturePreallocBuffer.Length, out var readBytes2, out readCount2);
						_signatureGenerator.Add(readBytes2, 0, readCount2);
						_currentInputLimit += readCount2;
					}
					while (readCount2 > 0);
				}
			}
			_reachedEndOfInput |= endOfReaderIsEndOfStream;
			if (_nextChunkStart + (long)_chunkSize <= _currentInputLimit || _currentInputLimit - _nextChunkStart >= 1048576 || _reachedEndOfInput)
			{
				Range location = Range.CreateFromFirstAndSize((ulong)_nextChunkStart, Math.Min(_chunkSize, (ulong)(_currentInputLimit - _nextChunkStart)));
				if (location.Length == 0)
				{
					return new NoMoreChunksResult();
				}
				_nextChunkStart = (long)location.Max;
				FoundChunkResult foundChunkResult = new FoundChunkResult();
				foundChunkResult.Location = location;
				foundChunkResult.Signature = ((_signatureGenerator != null) ? _signatureGenerator.GetSignature() : Utils.CryptoRandom(8));
				foundChunkResult.IsLastChunk = location.Max == (ulong)_currentInputLimit && _reachedEndOfInput;
				return foundChunkResult;
			}
			return new NeedMoreDataResult();
		}
	}

	public override FindNextChunkResult FindNextChunk(CobaltStream cobaltStream, bool noMoreDataExpected)
	{
		CobaltBinaryReader cobaltBinaryReader = new CobaltBinaryReader(cobaltStream);
		if (_reachedEndOfInput && !noMoreDataExpected)
		{
			throw new InvalidOperationException("Already reached end of stream, but endOfReaderIsEndOfStream is now false");
		}
		checked
		{
			if (_signatureGenerator == null)
			{
				long num = cobaltBinaryReader.SeekForward(long.MaxValue);
				_currentInputLimit += num;
			}
			else
			{
				int readCount;
				do
				{
					cobaltBinaryReader.ReadBytes(_signaturePreallocBuffer, _signaturePreallocBuffer.Length, out var readBytes, out readCount);
					_signatureGenerator.Add(readBytes, 0, readCount);
					_currentInputLimit += readCount;
				}
				while (readCount > 0);
			}
			_reachedEndOfInput |= noMoreDataExpected;
			if (_nextChunkStart + (long)_chunkSize <= _currentInputLimit || _currentInputLimit - _nextChunkStart >= 1048576 || _reachedEndOfInput)
			{
				Range location = Range.CreateFromFirstAndSize((ulong)_nextChunkStart, Math.Min(_chunkSize, (ulong)(_currentInputLimit - _nextChunkStart)));
				if (location.Length == 0)
				{
					return new NoMoreChunksResult();
				}
				_nextChunkStart = (long)location.Max;
				FoundChunkResult foundChunkResult = new FoundChunkResult();
				foundChunkResult.Location = location;
				foundChunkResult.Signature = ((_signatureGenerator != null) ? _signatureGenerator.GetSignature() : Utils.CryptoRandom(8));
				foundChunkResult.IsLastChunk = location.Max == (ulong)_currentInputLimit && _reachedEndOfInput;
				return foundChunkResult;
			}
			return new NeedMoreDataResult();
		}
	}

	protected override void OnSerializeDerived(SerializationWriter writer)
	{
		writer.Write(checked(new FixedChunkAnalyzerElement
		{
			ChunkSize = _chunkSize,
			NextChunkStart = (ulong)_nextChunkStart,
			CurrentInputLimit = (ulong)_currentInputLimit,
			ReachedEndOfInput = _reachedEndOfInput,
			SignatureGenerator = _signatureGenerator
		}), 1);
	}

	public static IList<UnitOfChange> FixedChunkAnalyze(Bytes input, UnitOfChangeAnalysis.Config config)
	{
		List<UnitOfChange> list = new List<UnitOfChange>();
		FixedChunkAnalyzer fixedChunkAnalyzer = new FixedChunkAnalyzer(config);
		CobaltRandomAccessBinaryReader reader = new CobaltRandomAccessBinaryReader(input, 0L);
		FindNextChunkResult findNextChunkResult;
		while (true)
		{
			findNextChunkResult = fixedChunkAnalyzer.FindNextChunk(reader, endOfReaderIsEndOfStream: true);
			if (!(findNextChunkResult is FoundChunkResult foundChunkResult))
			{
				break;
			}
			list.Add(new UnitOfChange(foundChunkResult.Location, foundChunkResult.Signature, foundChunkResult.DiagnosticId));
		}
		if (!(findNextChunkResult is NoMoreChunksResult))
		{
			throw new CatastrophicBugException("Unexpected result");
		}
		return list;
	}
}
