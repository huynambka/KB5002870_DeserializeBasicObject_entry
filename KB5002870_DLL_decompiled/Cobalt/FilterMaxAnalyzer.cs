using System;
using Cobalt.Base.IO;
using Cobalt.PerformanceTracing;
using Cobalt.Serialization;
using Cobalt.SerializationElements;
using Cobalt.SerializationElements.FilterMax;

namespace Cobalt;

public class FilterMaxAnalyzer : UnitOfChangeAnalyzer
{
	private static readonly IdNamespace IdNamespace = new IdNamespace { 
	{
		typeof(FilterMaxAnalyzerElement),
		1
	} };

	private long _cursor;

	private long _lastChunkStart;

	private bool _noMoreChunks;

	private long _iLastMax;

	private bool _incompleteLeftWindow;

	private readonly HashValues _hashValues;

	private bool _performingSlide;

	public uint LastMax => _hashValues[_iLastMax];

	private long? LengthOfInput
	{
		get
		{
			if (_hashValues.ReachedEndOfInput)
			{
				return checked((long)_hashValues.InputLength);
			}
			return null;
		}
	}

	public FilterMaxAnalyzer()
	{
		_hashValues = new HashValues();
	}

	public FilterMaxAnalyzer(UnitOfChangeAnalyzerElement element)
		: base(element)
	{
		checked
		{
			using (new PushIdNamespace(IdNamespace))
			{
				FilterMaxAnalyzerElement filterMaxAnalyzerElement = element.FindChild<FilterMaxAnalyzerElement>();
				_cursor = (long)filterMaxAnalyzerElement.Cursor;
				_lastChunkStart = (long)filterMaxAnalyzerElement.LastChunkStart;
				_noMoreChunks = filterMaxAnalyzerElement.NoMoreChunks;
				_iLastMax = (long)filterMaxAnalyzerElement.LastMax;
				_incompleteLeftWindow = filterMaxAnalyzerElement.IncompleteLeftWindow;
				_hashValues = filterMaxAnalyzerElement.HashValues;
				_performingSlide = filterMaxAnalyzerElement.PerformingSlide;
			}
		}
	}

	public override FindNextChunkResult FindNextChunk(CobaltRandomAccessBinaryReader input, bool endOfReaderIsEndOfStream)
	{
		checked
		{
			using (ComponentTracer.Create(ComponentId.FilterMaxUnitOfChangeAnalysis, Log.Level.Verbose, "FindNextChunk", "d:\\dbs\\el\\zlt\\dev\\cobalt\\CobaltCore\\Fda\\RdcUnitOfChange.cs", 128))
			{
				if (_noMoreChunks)
				{
					return new NoMoreChunksResult();
				}
				long lastChunkStart = _lastChunkStart;
				long num = lastChunkStart + 65535;
				for (long num2 = _cursor + 1; num2 < num && (!_hashValues.ReachedEndOfInput || _hashValues.IsOffsetValid(num2)); num2++)
				{
					if (_performingSlide || (num2 >= (long)_hashValues.NextHorizonRange.Min && !_hashValues.ReachedEndOfInput))
					{
						if (!_hashValues.SlideWindow(input, endOfReaderIsEndOfStream))
						{
							_performingSlide = true;
							_cursor = num2 - 1;
							NeedMoreDataResult needMoreDataResult = new NeedMoreDataResult();
							needMoreDataResult.MinimumNextUnitOfChange = Range.CreateFromMinMax((ulong)lastChunkStart, (ulong)_cursor);
							needMoreDataResult.CreateAnalyzer = () => new FixedChunkAnalyzer(new UnitOfChangeAnalysis.Config());
							return needMoreDataResult;
						}
						_performingSlide = false;
						_hashValues.AddToSignatureGeneration(num2);
					}
					if (!_hashValues.IsOffsetValid(num2))
					{
						break;
					}
					if (_iLastMax <= num2 - 16384)
					{
						_iLastMax = num2 - 16384 + 1;
						_incompleteLeftWindow = false;
						for (long num3 = _iLastMax + 1; num3 < num2 - 1; num3++)
						{
							if (_hashValues[num3] >= LastMax)
							{
								_iLastMax = num3;
								if (_hashValues[num2] <= LastMax)
								{
									_incompleteLeftWindow = true;
									break;
								}
							}
						}
						if (_incompleteLeftWindow)
						{
							continue;
						}
					}
					if (_incompleteLeftWindow && (_hashValues[num2] > LastMax || _hashValues[num2 - 1] >= LastMax))
					{
						_incompleteLeftWindow = false;
						for (long num4 = _iLastMax + 1; num4 < num2 - 1; num4++)
						{
							if (LastMax <= _hashValues[num4])
							{
								_iLastMax = num4;
								if (LastMax >= _hashValues[num2])
								{
									_incompleteLeftWindow = true;
									break;
								}
							}
						}
						if (_incompleteLeftWindow)
						{
							continue;
						}
					}
					if (_hashValues[num2 - 1] >= LastMax)
					{
						_iLastMax = num2 - 1;
						_incompleteLeftWindow = false;
					}
					if (num2 < 16384 || _hashValues[num2] <= LastMax)
					{
						continue;
					}
					if (!_hashValues.IsOffsetValid(num2 + 16384))
					{
						break;
					}
					bool flag = false;
					for (long num5 = num2 + 1; num5 < num2 + 16384; num5++)
					{
						if (_hashValues[num2] <= _hashValues[num5])
						{
							num2 = num5 - 1;
							_incompleteLeftWindow = true;
							flag = true;
							break;
						}
					}
					if (!flag)
					{
						long? lengthOfInput = LengthOfInput;
						if (!lengthOfInput.HasValue || (num2 - unchecked(num2 % 16384) + 32768 <= lengthOfInput.Value && (unchecked(lengthOfInput.Value % 16384) != 0 || (int)lastChunkStart - unchecked(checked((int)lastChunkStart) % 16384) + 32768 != lengthOfInput.Value)))
						{
							num = num2;
							break;
						}
					}
				}
				if (_hashValues.ReachedEndOfInput)
				{
					num = Math.Min(num, (long)_hashValues.InputLength);
					if (num >= (long)_hashValues.InputLength)
					{
						_noMoreChunks = true;
					}
				}
				_cursor = num;
				_lastChunkStart = num;
				FoundChunkResult foundChunkResult = new FoundChunkResult();
				foundChunkResult.Location = Range.CreateFromMinMax((ulong)lastChunkStart, (ulong)num);
				foundChunkResult.Signature = _hashValues.GetSignature(num);
				foundChunkResult.IsLastChunk = _noMoreChunks;
				foundChunkResult.CreateAnalyzer = () => new FixedChunkAnalyzer(new UnitOfChangeAnalysis.Config());
				return foundChunkResult;
			}
		}
	}

	public override FindNextChunkResult FindNextChunk(CobaltStream cobaltStream, bool noMoreDataExpected)
	{
		checked
		{
			using (ComponentTracer.Create(ComponentId.FilterMaxUnitOfChangeAnalysis, Log.Level.Verbose, "FindNextChunk", "d:\\dbs\\el\\zlt\\dev\\cobalt\\CobaltCore\\Fda\\RdcUnitOfChange.cs", 324))
			{
				if (_noMoreChunks)
				{
					return new NoMoreChunksResult();
				}
				long lastChunkStart = _lastChunkStart;
				long num = lastChunkStart + 65535;
				for (long num2 = _cursor + 1; num2 < num && (!_hashValues.ReachedEndOfInput || _hashValues.IsOffsetValid(num2)); num2++)
				{
					if (_performingSlide || (num2 >= (long)_hashValues.NextHorizonRange.Min && !_hashValues.ReachedEndOfInput))
					{
						if (!_hashValues.SlideWindow(cobaltStream, noMoreDataExpected))
						{
							_performingSlide = true;
							_cursor = num2 - 1;
							NeedMoreDataResult needMoreDataResult = new NeedMoreDataResult();
							needMoreDataResult.MinimumNextUnitOfChange = Range.CreateFromMinMax((ulong)lastChunkStart, (ulong)_cursor);
							needMoreDataResult.CreateAnalyzer = () => new FixedChunkAnalyzer(new UnitOfChangeAnalysis.Config());
							return needMoreDataResult;
						}
						_performingSlide = false;
						_hashValues.AddToSignatureGeneration(num2);
					}
					if (!_hashValues.IsOffsetValid(num2))
					{
						break;
					}
					if (_iLastMax <= num2 - 16384)
					{
						_iLastMax = num2 - 16384 + 1;
						_incompleteLeftWindow = false;
						for (long num3 = _iLastMax + 1; num3 < num2 - 1; num3++)
						{
							if (_hashValues[num3] >= LastMax)
							{
								_iLastMax = num3;
								if (_hashValues[num2] <= LastMax)
								{
									_incompleteLeftWindow = true;
									break;
								}
							}
						}
						if (_incompleteLeftWindow)
						{
							continue;
						}
					}
					if (_incompleteLeftWindow && (_hashValues[num2] > LastMax || _hashValues[num2 - 1] >= LastMax))
					{
						_incompleteLeftWindow = false;
						for (long num4 = _iLastMax + 1; num4 < num2 - 1; num4++)
						{
							if (LastMax <= _hashValues[num4])
							{
								_iLastMax = num4;
								if (LastMax >= _hashValues[num2])
								{
									_incompleteLeftWindow = true;
									break;
								}
							}
						}
						if (_incompleteLeftWindow)
						{
							continue;
						}
					}
					if (_hashValues[num2 - 1] >= LastMax)
					{
						_iLastMax = num2 - 1;
						_incompleteLeftWindow = false;
					}
					if (num2 < 16384 || _hashValues[num2] <= LastMax)
					{
						continue;
					}
					if (!_hashValues.IsOffsetValid(num2 + 16384))
					{
						break;
					}
					bool flag = false;
					for (long num5 = num2 + 1; num5 < num2 + 16384; num5++)
					{
						if (_hashValues[num2] <= _hashValues[num5])
						{
							num2 = num5 - 1;
							_incompleteLeftWindow = true;
							flag = true;
							break;
						}
					}
					if (!flag)
					{
						long? lengthOfInput = LengthOfInput;
						if (!lengthOfInput.HasValue || (num2 - unchecked(num2 % 16384) + 32768 <= lengthOfInput.Value && (unchecked(lengthOfInput.Value % 16384) != 0 || (int)lastChunkStart - unchecked(checked((int)lastChunkStart) % 16384) + 32768 != lengthOfInput.Value)))
						{
							num = num2;
							break;
						}
					}
				}
				if (_hashValues.ReachedEndOfInput)
				{
					num = Math.Min(num, (long)_hashValues.InputLength);
					if (num >= (long)_hashValues.InputLength)
					{
						_noMoreChunks = true;
					}
				}
				_cursor = num;
				_lastChunkStart = num;
				FoundChunkResult foundChunkResult = new FoundChunkResult();
				foundChunkResult.Location = Range.CreateFromMinMax((ulong)lastChunkStart, (ulong)num);
				foundChunkResult.Signature = _hashValues.GetSignature(num);
				foundChunkResult.IsLastChunk = _noMoreChunks;
				foundChunkResult.CreateAnalyzer = () => new FixedChunkAnalyzer(new UnitOfChangeAnalysis.Config());
				return foundChunkResult;
			}
		}
	}

	protected override void OnSerializeDerived(SerializationWriter writer)
	{
		writer.Write(checked(new FilterMaxAnalyzerElement
		{
			Cursor = (ulong)_cursor,
			LastChunkStart = (ulong)_lastChunkStart,
			NoMoreChunks = _noMoreChunks,
			LastMax = (ulong)_iLastMax,
			IncompleteLeftWindow = _incompleteLeftWindow,
			HashValues = _hashValues,
			PerformingSlide = _performingSlide
		}), 1);
	}
}
