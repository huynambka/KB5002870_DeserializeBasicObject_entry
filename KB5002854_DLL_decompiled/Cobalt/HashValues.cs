using System;
using Cobalt.Base.IO;
using Cobalt.PerformanceTracing;
using Cobalt.Serialization;
using Cobalt.SerializationElements.FilterMax;

namespace Cobalt;

public class HashValues : ICobaltSerializable
{
	private enum SlideWindowState
	{
		Ready,
		MoveCurrentToPrevious,
		GetNext
	}

	private SlideWindowState _slideWindowState;

	private bool _havePerformedFirstSlide;

	private ulong? _inputLength;

	private long _currentSignatureLimit;

	private long _prevHorizonStartOffset;

	private long _windowEnd;

	private uint[] _prevHorizonHashes;

	private uint[] _currentHorizonHashes;

	private uint[] _nextHorizonHashes;

	private byte[] _prevHorizonData;

	private byte[] _currentHorizonData;

	private byte[] _nextHorizonData;

	private readonly byte[] _lastWindow = new byte[48];

	private SignatureGenerator _signatureGenerator = new SignatureGenerator();

	private static readonly uint[] H3Lookup = new uint[256]
	{
		1581218888u, 2036993323u, 3201125938u, 1863718300u, 1752371900u, 312931082u, 2412389986u, 2042117396u, 1068187440u, 2555210914u,
		1307967084u, 1254961558u, 1648733473u, 974513594u, 2430297241u, 95079275u, 2031941412u, 1347213584u, 2550740336u, 151229151u,
		4053001656u, 1107442779u, 2158582890u, 300316350u, 3339657495u, 4006893695u, 1685711293u, 453788284u, 1090815674u, 821409847u,
		4183282439u, 355856673u, 2883870352u, 2048571632u, 476612580u, 1097906106u, 2336824301u, 1553075827u, 455006097u, 2047792258u,
		3437782553u, 1172075152u, 1474761570u, 774172700u, 168179699u, 244077925u, 362037266u, 888663786u, 3160572225u, 505415796u,
		3911467897u, 1046720202u, 2050702542u, 1945674309u, 3610567189u, 2203034676u, 4184475908u, 4214858788u, 200971834u, 2602790626u,
		2719158277u, 1052183247u, 688372952u, 1063804730u, 929430839u, 471610578u, 61428089u, 38528707u, 101878112u, 2219734160u,
		3803410851u, 864194716u, 1028758135u, 2425822921u, 1856456165u, 1225472604u, 2134447863u, 3155493713u, 605715360u, 3969106619u,
		1819313066u, 4086527825u, 3869908465u, 312459265u, 3104246201u, 2119804156u, 1158276490u, 2324950339u, 1765068386u, 2395385626u,
		4083515817u, 1406147987u, 3008294761u, 139020932u, 258866996u, 1953667747u, 1219839839u, 3112623236u, 3494005901u, 3073036425u,
		182173112u, 2186271720u, 2578255960u, 2566581304u, 3880133675u, 729737212u, 773136295u, 1678976783u, 1760391737u, 1999233747u,
		1452782501u, 194029251u, 3749507023u, 3738462792u, 1184196744u, 3015404996u, 3917961103u, 4163794103u, 3371101092u, 3717599225u,
		1211028109u, 1328820344u, 1446688932u, 1053272589u, 612488264u, 1609139972u, 1521468800u, 2216526316u, 2927618301u, 1798425782u,
		2434710996u, 1978953789u, 3867499023u, 1636086830u, 343558805u, 961711688u, 3916805142u, 1018827731u, 505668932u, 4153758342u,
		2784586623u, 2863044522u, 703042787u, 2271382537u, 4276876785u, 4172312781u, 3814831655u, 2356840066u, 1774891825u, 3397810897u,
		3491043990u, 4229539513u, 1836333543u, 1691181740u, 1248134983u, 2648439336u, 863800301u, 4046088288u, 929562579u, 324377837u,
		1907105809u, 3239954055u, 638284037u, 3241921036u, 3440048275u, 2033931494u, 2312273859u, 3334282376u, 3811799827u, 947635825u,
		1630014948u, 1989417526u, 2857542329u, 1836889388u, 419384688u, 2307379000u, 812533741u, 4158619957u, 413720612u, 3387623519u,
		3248998249u, 3580262930u, 2626414906u, 42434993u, 1645468378u, 134149365u, 1584134429u, 1184802712u, 3110423095u, 481683278u,
		1381847085u, 3892702312u, 3716956960u, 2022737039u, 1642437774u, 496630255u, 632687392u, 790200456u, 3759892774u, 4288975231u,
		3002732322u, 4002072868u, 413255079u, 3077410175u, 2293063181u, 2067771691u, 3366525661u, 1982492494u, 91204913u, 3958176440u,
		3931426071u, 1911926687u, 4209831073u, 145043277u, 3143564990u, 1540031682u, 3408212144u, 29066795u, 3143455984u, 1078848331u,
		59136189u, 154767365u, 3721945800u, 2307225455u, 3486504727u, 3200734923u, 1387187290u, 162283362u, 1656866555u, 1993093665u,
		3454455848u, 2219676305u, 3242454700u, 245753714u, 2287289710u, 3942884390u, 865617757u, 1943830791u, 1746273744u, 3515572836u,
		2471379947u, 1508338977u, 3553504119u, 1288695324u, 793442157u, 2333254409u, 2224796693u, 4099594249u, 3351038695u, 2894666805u,
		1507533428u, 3168211859u, 748361477u, 3411241577u, 2994736896u, 286462972u
	};

	public Range NextHorizonRange => Range.CreateFromFirstAndSize(checked((ulong)(_prevHorizonStartOffset + 32768)), 16384);

	public Range CurrentWindowLocation => checked(Range.CreateFromMinMax((ulong)Math.Max(0L, _prevHorizonStartOffset), (ulong)_windowEnd));

	public Range PreviousHorizonLocation
	{
		get
		{
			if (_prevHorizonStartOffset < 0)
			{
				return Range.Nil;
			}
			if (_prevHorizonStartOffset >= _windowEnd)
			{
				return Range.Nil;
			}
			return checked(Range.CreateFromMinMax((ulong)_prevHorizonStartOffset, (ulong)Math.Min(_prevHorizonStartOffset + 16384, _windowEnd)));
		}
	}

	public Range CurrentHorizonLocation
	{
		get
		{
			checked
			{
				if (_prevHorizonStartOffset + 16384 >= _windowEnd)
				{
					return Range.Nil;
				}
				return Range.CreateFromMinMax((ulong)(_prevHorizonStartOffset + 16384), (ulong)Math.Min(_prevHorizonStartOffset + 32768, _windowEnd));
			}
		}
	}

	public Range NextHorizonLocation
	{
		get
		{
			checked
			{
				if (_prevHorizonStartOffset + 32768 >= _windowEnd)
				{
					return Range.Nil;
				}
				return Range.CreateFromMinMax((ulong)(_prevHorizonStartOffset + 32768), (ulong)Math.Min(_prevHorizonStartOffset + 49152, _windowEnd));
			}
		}
	}

	public uint this[long inputOffset]
	{
		get
		{
			checked
			{
				long num = inputOffset - _prevHorizonStartOffset;
				if (num < 16384)
				{
					return _prevHorizonHashes[num];
				}
				num -= 16384;
				if (num < 16384)
				{
					return _currentHorizonHashes[num];
				}
				return _nextHorizonHashes[num - 16384];
			}
		}
	}

	public bool ReachedEndOfInput { get; private set; }

	public ulong InputLength
	{
		get
		{
			if (!ReachedEndOfInput || !_inputLength.HasValue)
			{
				throw new InvalidOperationException("Only available once ReachedEndOfInput");
			}
			return _inputLength.Value;
		}
	}

	public HashValues()
	{
		_prevHorizonStartOffset = -32768L;
	}

	public bool SlideWindow(CobaltRandomAccessBinaryReader reader, bool endOfReaderIsEndOfStream)
	{
		checked
		{
			using (ComponentTracer.Create(ComponentId.FilterMaxUnitOfChangeAnalysis, Log.Level.Verbose, "SlideWindow", "d:\\dbs\\el\\zlt\\dev\\cobalt\\CobaltCore\\Fda\\RdcUnitOfChange.cs", 730))
			{
				if (ReachedEndOfInput)
				{
					throw new InvalidOperationException();
				}
				switch (_slideWindowState)
				{
				case SlideWindowState.Ready:
					_slideWindowState = SlideWindowState.MoveCurrentToPrevious;
					goto case SlideWindowState.MoveCurrentToPrevious;
				case SlideWindowState.MoveCurrentToPrevious:
					if (!_havePerformedFirstSlide)
					{
						Log.WriteTag(23660427u, ComponentId.FilterMax, Log.Level.VerboseEx, "SlideWindow: Performing first slide");
						_currentHorizonData = _currentHorizonData ?? new byte[16384];
						long logicalPosition = reader.LogicalPosition;
						int num = reader.ReadBytes(_currentHorizonData);
						if (!endOfReaderIsEndOfStream && num < 16384)
						{
							Log.WriteTag(23660428u, ComponentId.FilterMax, Log.Level.VerboseEx, "SlideWindow: Not enough data for first slide ({0} bytes provided)", logicalPosition);
							reader.Position = logicalPosition;
							return false;
						}
						ReachedEndOfInput = endOfReaderIsEndOfStream && !reader.IsMoreDataAvailable();
						_havePerformedFirstSlide = true;
						_prevHorizonStartOffset = -16384L;
						_windowEnd = num;
						_currentHorizonHashes = _currentHorizonHashes ?? new uint[16384];
						Log.WriteTag(23660429u, ComponentId.FilterMax, Log.Level.VerboseEx, "SlideWindow: Generating horizon hashes for first window");
						GenerateHorizonHashes(_currentHorizonData, 0L, _currentHorizonHashes, num);
					}
					else
					{
						uint[] prevHorizonHashes = _prevHorizonHashes;
						byte[] prevHorizonData = _prevHorizonData;
						_prevHorizonHashes = _currentHorizonHashes;
						_prevHorizonData = _currentHorizonData;
						_currentHorizonHashes = _nextHorizonHashes;
						_currentHorizonData = _nextHorizonData;
						_nextHorizonHashes = prevHorizonHashes;
						_nextHorizonData = prevHorizonData;
						_prevHorizonStartOffset += 16384L;
					}
					_slideWindowState = SlideWindowState.GetNext;
					goto case SlideWindowState.GetNext;
				case SlideWindowState.GetNext:
					if (!ReachedEndOfInput)
					{
						_nextHorizonData = _nextHorizonData ?? new byte[16384];
						long logicalPosition2 = reader.LogicalPosition;
						int num = reader.ReadBytes(_nextHorizonData);
						if (!endOfReaderIsEndOfStream && num < 16384)
						{
							Log.WriteTag(23660430u, ComponentId.FilterMax, Log.Level.VerboseEx, "SlideWindow: Not enough data for slide");
							reader.Position = logicalPosition2;
							return false;
						}
						ReachedEndOfInput = endOfReaderIsEndOfStream && !reader.IsMoreDataAvailable();
						_windowEnd += num;
						long inputOffset = _prevHorizonStartOffset + 32768;
						_nextHorizonHashes = _nextHorizonHashes ?? new uint[16384];
						GenerateHorizonHashes(_nextHorizonData, inputOffset, _nextHorizonHashes, num);
					}
					if (ReachedEndOfInput)
					{
						_inputLength = (ulong)_windowEnd;
						Log.WriteTag(23660431u, ComponentId.FilterMax, Log.Level.VerboseEx, "SlideWindow: Reached end of input and determined size {0}", _inputLength);
					}
					Log.WriteTag(23660432u, ComponentId.FilterMax, Log.Level.VerboseEx, "SlideWindow: Success");
					_slideWindowState = SlideWindowState.Ready;
					return true;
				default:
					throw new NotSupportedException();
				}
			}
		}
	}

	internal bool SlideWindow(CobaltStream cobaltStream, bool noMoreDataExpected)
	{
		checked
		{
			using (ComponentTracer.Create(ComponentId.FilterMaxUnitOfChangeAnalysis, Log.Level.Verbose, "SlideWindow", "d:\\dbs\\el\\zlt\\dev\\cobalt\\CobaltCore\\Fda\\RdcUnitOfChange.cs", 852))
			{
				CobaltBinaryReader cobaltBinaryReader = new CobaltBinaryReader(cobaltStream);
				if (ReachedEndOfInput)
				{
					throw new InvalidOperationException();
				}
				int num;
				switch (_slideWindowState)
				{
				case SlideWindowState.Ready:
					_slideWindowState = SlideWindowState.MoveCurrentToPrevious;
					goto case SlideWindowState.MoveCurrentToPrevious;
				case SlideWindowState.MoveCurrentToPrevious:
					if (!_havePerformedFirstSlide)
					{
						Log.WriteTag(36975314u, ComponentId.FilterMax, Log.Level.VerboseEx, "SlideWindow: Performing first slide");
						_currentHorizonData = _currentHorizonData ?? new byte[16384];
						using (StreamPin streamPin = new StreamPin(cobaltStream))
						{
							_ = cobaltStream.LogicalPosition;
							num = cobaltBinaryReader.ReadBytes(_currentHorizonData);
							if (!noMoreDataExpected && num < 16384)
							{
								Log.WriteTag(36975315u, ComponentId.FilterMax, Log.Level.VerboseEx, "SlideWindow: Not enough data for first slide ({0} bytes provided)", streamPin.LogicialPositionOfPin);
								cobaltStream.PinnedSeek(streamPin.LogicialPositionOfPin);
								return false;
							}
						}
						ReachedEndOfInput = noMoreDataExpected && !cobaltBinaryReader.IsMoreDataAvailable();
						_havePerformedFirstSlide = true;
						_prevHorizonStartOffset = -16384L;
						_windowEnd = num;
						_currentHorizonHashes = _currentHorizonHashes ?? new uint[16384];
						Log.WriteTag(36975316u, ComponentId.FilterMax, Log.Level.VerboseEx, "SlideWindow: Generating horizon hashes for first window");
						GenerateHorizonHashes(_currentHorizonData, 0L, _currentHorizonHashes, num);
					}
					else
					{
						uint[] prevHorizonHashes = _prevHorizonHashes;
						byte[] prevHorizonData = _prevHorizonData;
						_prevHorizonHashes = _currentHorizonHashes;
						_prevHorizonData = _currentHorizonData;
						_currentHorizonHashes = _nextHorizonHashes;
						_currentHorizonData = _nextHorizonData;
						_nextHorizonHashes = prevHorizonHashes;
						_nextHorizonData = prevHorizonData;
						_prevHorizonStartOffset += 16384L;
					}
					_slideWindowState = SlideWindowState.GetNext;
					goto case SlideWindowState.GetNext;
				case SlideWindowState.GetNext:
					if (!ReachedEndOfInput)
					{
						_nextHorizonData = _nextHorizonData ?? new byte[16384];
						using (StreamPin streamPin2 = new StreamPin(cobaltStream))
						{
							num = cobaltBinaryReader.ReadBytes(_nextHorizonData);
							if (!noMoreDataExpected && num < 16384)
							{
								Log.WriteTag(36975317u, ComponentId.FilterMax, Log.Level.VerboseEx, "SlideWindow: Not enough data for slide");
								cobaltStream.PinnedSeek(streamPin2.LogicialPositionOfPin);
								return false;
							}
						}
						ReachedEndOfInput = noMoreDataExpected && !cobaltBinaryReader.IsMoreDataAvailable();
						_windowEnd += num;
						long inputOffset = _prevHorizonStartOffset + 32768;
						_nextHorizonHashes = _nextHorizonHashes ?? new uint[16384];
						GenerateHorizonHashes(_nextHorizonData, inputOffset, _nextHorizonHashes, num);
					}
					if (ReachedEndOfInput)
					{
						_inputLength = (ulong)_windowEnd;
						Log.WriteTag(36975318u, ComponentId.FilterMax, Log.Level.VerboseEx, "SlideWindow: Reached end of input and determined size {0}", _inputLength);
					}
					Log.WriteTag(36975319u, ComponentId.FilterMax, Log.Level.VerboseEx, "SlideWindow: Success");
					_slideWindowState = SlideWindowState.Ready;
					return true;
				default:
					throw new NotSupportedException();
				}
			}
		}
	}

	private void GenerateHorizonHashes(byte[] inputData, long inputOffset, uint[] horizon, int count)
	{
		checked
		{
			using (ComponentTracer.Create(ComponentId.FilterMaxUnitOfChangeAnalysis, Log.Level.Verbose, "GenerateHorizonHashes", "d:\\dbs\\el\\zlt\\dev\\cobalt\\CobaltCore\\Fda\\RdcUnitOfChange.cs", 996))
			{
				for (int i = 0; i < count; i++)
				{
					byte b = inputData[i];
					byte b2 = ((i < 48) ? _lastWindow[i] : inputData[i - 48]);
					uint num = ((inputOffset + i != 0) ? this[inputOffset + i - 1] : 0) ^ H3Lookup[b2] ^ H3Lookup[b];
					num = (num << 2) | (num >> 30);
					horizon[i] = num;
				}
				Buffer.BlockCopy(inputData, Math.Max(0, count - 48), _lastWindow, 0, Math.Min(count, 48));
			}
		}
	}

	public bool IsOffsetValid(long inputOffset)
	{
		if (inputOffset >= _prevHorizonStartOffset)
		{
			return inputOffset < _windowEnd;
		}
		return false;
	}

	public void AddToSignatureGeneration(long signatureLimit)
	{
		checked
		{
			using (ComponentTracer.Create(ComponentId.FilterMaxUnitOfChangeAnalysis, Log.Level.Verbose, "AddToSignatureGeneration", "d:\\dbs\\el\\zlt\\dev\\cobalt\\CobaltCore\\Fda\\RdcUnitOfChange.cs", 1113))
			{
				if (signatureLimit < _currentSignatureLimit)
				{
					throw new ArgumentOutOfRangeException();
				}
				if (!CurrentWindowLocation.Contains((ulong)signatureLimit) && CurrentWindowLocation.Max != (ulong)signatureLimit)
				{
					throw new ArgumentOutOfRangeException();
				}
				Range range = Range.CreateFromMinMax((ulong)_currentSignatureLimit, (ulong)signatureLimit);
				Range range2 = Range.Intersection(range, PreviousHorizonLocation);
				Range range3 = Range.Intersection(range, CurrentHorizonLocation);
				Range range4 = Range.Intersection(range, NextHorizonLocation);
				if (!range2.IsNil)
				{
					_signatureGenerator.Add(_prevHorizonData, (int)(range2.Min - PreviousHorizonLocation.Min), (int)range2.Length);
				}
				if (!range3.IsNil)
				{
					_signatureGenerator.Add(_currentHorizonData, (int)(range3.Min - CurrentHorizonLocation.Min), (int)range3.Length);
				}
				if (!range4.IsNil)
				{
					_signatureGenerator.Add(_nextHorizonData, (int)(range4.Min - NextHorizonLocation.Min), (int)range4.Length);
				}
				_currentSignatureLimit = signatureLimit;
			}
		}
	}

	public byte[] GetSignature(long signatureLimit)
	{
		AddToSignatureGeneration(signatureLimit);
		return _signatureGenerator.GetSignature();
	}

	public static HashValues Deserialize(SerializationReader reader)
	{
		Cobalt.SerializationElements.FilterMax.HashValues element = Cobalt.SerializationElements.FilterMax.HashValues.Deserialize(reader);
		return new HashValues(element);
	}

	private HashValues(Cobalt.SerializationElements.FilterMax.HashValues element)
	{
		ReachedEndOfInput = element.HaveReachedEndOfInput;
		_havePerformedFirstSlide = element.HavePerformedFirstSlide;
		_inputLength = (element.InputLengthKnown ? new ulong?(element.InputLength) : ((ulong?)null));
		checked
		{
			_currentSignatureLimit = (long)element.SignatureLimit;
			_prevHorizonStartOffset = element.PrevHorizonStartOffset;
			_windowEnd = (long)element.WindowEnd;
		}
		_slideWindowState = (SlideWindowState)checked((int)element.SlideWindowState);
		_prevHorizonHashes = element.PreviousHorizonHashes;
		if (_prevHorizonHashes != null && _prevHorizonHashes.Length == 0)
		{
			_prevHorizonHashes = null;
		}
		_prevHorizonData = element.PreviousHorizonData;
		if (_prevHorizonData != null && _prevHorizonData.Length == 0)
		{
			_prevHorizonData = null;
		}
		_currentHorizonHashes = element.CurrentHorizonHashes;
		if (_currentHorizonHashes != null && _currentHorizonHashes.Length == 0)
		{
			_currentHorizonHashes = null;
		}
		_currentHorizonData = element.CurrentHorizonData;
		if (_currentHorizonData != null && _currentHorizonData.Length == 0)
		{
			_currentHorizonData = null;
		}
		_nextHorizonHashes = element.NextHorizonHashes;
		if (_nextHorizonHashes != null && _nextHorizonHashes.Length == 0)
		{
			_nextHorizonHashes = null;
		}
		_nextHorizonData = element.NextHorizonData;
		if (_nextHorizonData != null && _nextHorizonData.Length == 0)
		{
			_nextHorizonData = null;
		}
		_lastWindow = element.LastWindow;
		_signatureGenerator = element.SignatureGenerator;
	}

	public virtual void Serialize(SerializationWriter writer, int idOfRootElement, int scope = 0)
	{
		writer.Write(checked(new Cobalt.SerializationElements.FilterMax.HashValues
		{
			HaveReachedEndOfInput = ReachedEndOfInput,
			HavePerformedFirstSlide = _havePerformedFirstSlide,
			InputLengthKnown = _inputLength.HasValue,
			InputLength = (_inputLength.HasValue ? _inputLength.Value : 0),
			SignatureLimit = (ulong)_currentSignatureLimit,
			PrevHorizonStartOffset = _prevHorizonStartOffset,
			WindowEnd = (ulong)_windowEnd,
			SlideWindowState = (ulong)_slideWindowState,
			PreviousHorizonHashes = _prevHorizonHashes,
			PreviousHorizonData = _prevHorizonData,
			CurrentHorizonHashes = _currentHorizonHashes,
			CurrentHorizonData = _currentHorizonData,
			NextHorizonHashes = _nextHorizonHashes,
			NextHorizonData = _nextHorizonData,
			LastWindow = _lastWindow,
			SignatureGenerator = _signatureGenerator
		}), idOfRootElement);
	}
}
