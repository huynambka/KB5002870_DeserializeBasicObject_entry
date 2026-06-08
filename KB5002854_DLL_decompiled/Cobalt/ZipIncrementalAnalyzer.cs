using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using Cobalt.Base.IO;
using Cobalt.Serialization;
using Cobalt.SerializationElements;
using Cobalt.SerializationElements.Zip;

namespace Cobalt;

public class ZipIncrementalAnalyzer : UnitOfChangeAnalyzer
{
	public enum AnalysisState
	{
		ZipHeaderExpected,
		ZipDataExpected,
		ZipHeaderNotFound,
		ZipHeaderNotFoundPhase2,
		ZipCentralDirectoryNotFound
	}

	private static readonly IdNamespace IdNamespace = new IdNamespace { 
	{
		typeof(ZipIncrementalAnalyzerElement),
		1
	} };

	private Atom _buffer = Atom.Empty;

	private AnalysisState _state;

	private UnitOfChange _pendingUOCHeader;

	private UnitOfChange _pendingUOCData;

	private ulong _pendingDataByteCount;

	private readonly Queue<FindNextChunkResult> _results = new Queue<FindNextChunkResult>();

	private bool _fComplexFile;

	private bool _fFoundAnyZipHeaders;

	private bool _fFoundZipCentralDirectory;

	private readonly ZipLocalFileHeader _zipFileHeader = new ZipLocalFileHeader();

	private readonly ZipExtendedInformationHeader _zipExtendedInformationHeader = new ZipExtendedInformationHeader();

	private readonly Zip64ExtendedInformation _zip64ExtendedInformation = new Zip64ExtendedInformation();

	private readonly SHA1 _sha = new SHA1CryptoServiceProvider();

	private ulong _graphNodeCountRunningTotal;

	private int _countOfZipItems;

	private readonly UnitOfChangeAnalysis.Config _config;

	private long _chunkLocationStartAdjusting;

	public ZipIncrementalAnalyzer(UnitOfChangeAnalysis.Config config)
	{
		_config = config;
	}

	public ZipIncrementalAnalyzer(UnitOfChangeAnalyzerElement element)
	{
		using (new PushIdNamespace(IdNamespace))
		{
			ZipIncrementalAnalyzerElement zipIncrementalAnalyzerElement = element.FindChild<ZipIncrementalAnalyzerElement>();
			_state = zipIncrementalAnalyzerElement.State;
			_fComplexFile = zipIncrementalAnalyzerElement.ComplexFile;
			_fFoundAnyZipHeaders = zipIncrementalAnalyzerElement.FoundAnyZipHeaders;
			_fFoundZipCentralDirectory = zipIncrementalAnalyzerElement.FoundZipCentralDirectory;
			_buffer = zipIncrementalAnalyzerElement.BufferedData;
			_config = zipIncrementalAnalyzerElement.Config;
			_pendingUOCHeader = zipIncrementalAnalyzerElement.PendingUnitOfChangeHeader;
			_pendingUOCData = zipIncrementalAnalyzerElement.PendingUnitOfChangeData;
			_chunkLocationStartAdjusting = zipIncrementalAnalyzerElement.ChunkLocationAdjust;
			_pendingDataByteCount = zipIncrementalAnalyzerElement.PendingDataByteCount;
		}
	}

	protected override void OnSerializeDerived(SerializationWriter writer)
	{
		writer.Write(new ZipIncrementalAnalyzerElement
		{
			State = _state,
			ComplexFile = _fComplexFile,
			FoundAnyZipHeaders = _fFoundAnyZipHeaders,
			FoundZipCentralDirectory = _fFoundZipCentralDirectory,
			Config = _config,
			BufferedData = Atom.CreateFromReadOnlyBytes(_buffer),
			PendingUnitOfChangeHeader = _pendingUOCHeader,
			PendingUnitOfChangeData = _pendingUOCData,
			ChunkLocationAdjust = _chunkLocationStartAdjusting,
			PendingDataByteCount = _pendingDataByteCount
		}, 1);
	}

	public override FindNextChunkResult FindNextChunk(CobaltStream cobaltStream, bool noMoreData)
	{
		if (_results.Count > 0)
		{
			return _results.Dequeue();
		}
		CobaltStream cobaltStream2 = ((_buffer.Length > 0) ? CobaltStream.Concat(CobaltStream.Get(_buffer), cobaltStream) : cobaltStream);
		cobaltStream2.Pin();
		long pinnedLogicalPosition = cobaltStream2.PinnedLogicalPosition;
		checked
		{
			_chunkLocationStartAdjusting -= pinnedLogicalPosition;
			bool zipCorruptionDetected;
			using (CobaltBinaryReader reader = new CobaltBinaryReader(cobaltStream2))
			{
				ProcessData(reader, noMoreData, out zipCorruptionDetected);
			}
			_chunkLocationStartAdjusting += pinnedLogicalPosition;
			long num = cobaltStream2.PinnedLogicalPosition - pinnedLogicalPosition;
			if (num != 0 && num < _buffer.Length)
			{
				string message = string.Format(CultureInfo.InvariantCulture, "InternalImplementationFailure bytesToDiscard {0} < _buffer.Length {1}", new object[2] { num, _buffer.Length });
				Log.WriteTag(36975320u, ComponentId.ZipUnitOfChangeAnalysis, Log.Level.Critical, message);
				throw new ErrorExceptionTag(36975321u, ErrorValue.InternalImplementationFailure49, message);
			}
			if (num != 0)
			{
				_buffer = Atom.Empty;
			}
			cobaltStream2.PinnedSeek(cobaltStream2.PinnedLogicalPosition);
			if (!zipCorruptionDetected)
			{
				AtomBuilder atomBuilder = new AtomBuilder();
				atomBuilder.AppendAtom(_buffer);
				atomBuilder.AppendStream(cobaltStream);
				_buffer = atomBuilder.FinishBuild();
				_chunkLocationStartAdjusting += num;
			}
			if (_results.Count > 0)
			{
				return _results.Dequeue();
			}
			if (noMoreData)
			{
				return new NoMoreChunksResult();
			}
			return new NeedMoreDataResult();
		}
	}

	private void ProcessData(CobaltBinaryReader reader, bool isLast, out bool zipCorruptionDetected)
	{
		zipCorruptionDetected = false;
		bool needMoreData = false;
		bool flag = false;
		checked
		{
			do
			{
				switch (_state)
				{
				case AnalysisState.ZipHeaderExpected:
					ProcessZipHeader(reader, isLast, out needMoreData);
					if (needMoreData)
					{
						if (isLast)
						{
							_results.Enqueue(new NotSupportedFormatResult());
							zipCorruptionDetected = true;
						}
						else
						{
							_results.Enqueue(new NeedMoreDataResult());
						}
					}
					break;
				case AnalysisState.ZipDataExpected:
					ProcessZipData(reader, isLast, out needMoreData);
					break;
				case AnalysisState.ZipHeaderNotFound:
					_pendingUOCData = new UnitOfChange(Range.CreateFromFirstAndSize(reader.LogicalPosition, 0), null);
					if (!_fFoundAnyZipHeaders || (!_fComplexFile && !_fFoundZipCentralDirectory))
					{
						if (!_fFoundZipCentralDirectory)
						{
							Log.WriteTag(36975322u, ComponentId.GenericFda, Log.Level.Info, "No zip central directory found");
						}
						_state = AnalysisState.ZipCentralDirectoryNotFound;
					}
					else
					{
						_state = AnalysisState.ZipHeaderNotFoundPhase2;
					}
					break;
				case AnalysisState.ZipHeaderNotFoundPhase2:
				{
					long logicalPosition = reader.LogicalPosition;
					long num = reader.SeekForward(long.MaxValue);
					reader.PinnedSeek(logicalPosition);
					if (num > (long)_config.MaxChunkSizeToCheckSum)
					{
						_state = AnalysisState.ZipCentralDirectoryNotFound;
					}
					else if (!isLast)
					{
						needMoreData = true;
					}
					else if (num == 0)
					{
						flag = true;
					}
					else
					{
						AdjustPositionForLastBlockAfterPrematureEof(reader, (ulong)num);
					}
					break;
				}
				case AnalysisState.ZipCentralDirectoryNotFound:
					_results.Enqueue(new NotSupportedFormatResult());
					zipCorruptionDetected = true;
					break;
				}
			}
			while (!needMoreData && !zipCorruptionDetected && !flag);
		}
	}

	private void ProcessZipHeader(CobaltBinaryReader reader, bool isLast, out bool needMoreData)
	{
		needMoreData = false;
		long logicalPosition = reader.LogicalPosition;
		checked
		{
			try
			{
				if (_graphNodeCountRunningTotal > _config.MaxZipAnalysisGraphNodes)
				{
					Log.WriteTag(36975323u, ComponentId.GenericFda, Log.Level.Warning, "ZipUnitOfChangeAnalyzer: File too complex, changing to SimpleChunker after finding {0} Zip Items.", _countOfZipItems);
					_fComplexFile = true;
					_state = AnalysisState.ZipHeaderNotFound;
					return;
				}
				Range range = Range.CreateFromFirstAndSize(reader.LogicalPosition, 30u);
				_zipFileHeader.Load(reader);
				if (_zipFileHeader.LocalFileHeaderSignature != 67324752 || (_zipFileHeader.GeneralPurposeBitFlag & 8) != 0)
				{
					if (_zipFileHeader.LocalFileHeaderSignature == 33639248)
					{
						_fFoundZipCentralDirectory = true;
					}
					_state = AnalysisState.ZipHeaderNotFound;
					reader.PinnedSeek(logicalPosition);
					return;
				}
				_fFoundAnyZipHeaders = true;
				_countOfZipItems++;
				ulong num = unchecked((ulong)_zipFileHeader.FileNameLength) + unchecked((ulong)_zipFileHeader.ExtraFieldLength);
				range = Range.CreateFromMinMax(range.Min, range.Max + num);
				ulong num2 = 0uL;
				ulong num3 = 0uL;
				num2 = _zipFileHeader.UncompressedSize;
				num3 = _zipFileHeader.CompressedSize;
				int num4 = 128;
				string text = string.Empty;
				if (_zipFileHeader.FileNameLength < num4)
				{
					num4 = _zipFileHeader.FileNameLength;
				}
				byte[] bytes = reader.ReadBytes(num4);
				if (num4 > 0)
				{
					ASCIIEncoding aSCIIEncoding = new ASCIIEncoding();
					text = aSCIIEncoding.GetString(bytes);
				}
				if (Log.IsEnabled(ComponentId.GenericFda, Log.Level.VerboseEx))
				{
					Log.WriteTag(36975324u, ComponentId.GenericFda, Log.Level.VerboseEx, "ZipUnitOfChangeAnalyzer: Found {0} with cbC={1}, cbUC = {2}, CRC={3}", text, _zipFileHeader.CompressedSize.ToString(CultureInfo.InvariantCulture), _zipFileHeader.UncompressedSize.ToString(CultureInfo.InvariantCulture), _zipFileHeader.Crc32.ToString(CultureInfo.InvariantCulture));
				}
				reader.SeekForward(_zipFileHeader.FileNameLength - num4);
				while ((ulong)reader.LogicalPosition < range.Max)
				{
					_zipExtendedInformationHeader.Load(reader);
					if (_zipExtendedInformationHeader.HeaderID == 1)
					{
						if (!_zip64ExtendedInformation.FLoad(reader, fLocalHeader: true, _zipExtendedInformationHeader.DataSize, (uint)num2, (uint)num3, 0u, 0, delegate(BinaryReader r, long amount)
						{
							reader.SeekForward((int)amount);
						}))
						{
							_state = AnalysisState.ZipHeaderNotFound;
							reader.PinnedSeek(logicalPosition);
							return;
						}
						num2 = _zip64ExtendedInformation.SizeOriginal;
						num3 = _zip64ExtendedInformation.SizeCompressed;
					}
					else
					{
						reader.SeekForward(_zipExtendedInformationHeader.DataSize);
					}
				}
				if ((ulong)reader.LogicalPosition != range.Max)
				{
					Log.WriteTag(36975325u, ComponentId.GenericFda, Log.Level.Warning, "Generic FDA Zip Analysis: File is corrupt: ZipExtendedInformationHeader indicates more data is present than zip header");
					_state = AnalysisState.ZipHeaderNotFound;
					reader.PinnedSeek(logicalPosition);
					return;
				}
				Range range2 = Range.CreateFromFirstAndSize(range.Max, num3);
				_ = reader.LogicalPosition;
				reader.PinnedSeek(logicalPosition);
				byte[] array = new byte[range.Length];
				reader.Read(array, 0, (int)range.Length);
				byte[] signature = CalculateSignature(_sha, array, range.Length, _config);
				byte[] array2 = new byte[20];
				CobaltBinaryWriter cobaltBinaryWriter = new CobaltBinaryWriter(new MemoryStream(array2));
				cobaltBinaryWriter.Write(_zipFileHeader.Crc32);
				cobaltBinaryWriter.Write(num3);
				cobaltBinaryWriter.Write(num2);
				reader.Pin();
				_state = AnalysisState.ZipDataExpected;
				_pendingUOCHeader = new UnitOfChange(Range.CreateFromFirstAndSize(_chunkLocationStartAdjusting + (long)range.First, range.Length), signature, text);
				_pendingUOCData = new UnitOfChange(Range.CreateFromFirstAndSize(_chunkLocationStartAdjusting + (long)range2.First, range2.Length), array2, text);
				_pendingDataByteCount = range2.Length;
			}
			catch (EndOfStreamException)
			{
				if (isLast && reader.LogicalPosition != logicalPosition)
				{
					_state = AnalysisState.ZipHeaderNotFound;
					reader.PinnedSeek(logicalPosition);
				}
				else
				{
					needMoreData = true;
				}
			}
			catch (Exception ex2)
			{
				Log.WriteTag(36975326u, ComponentId.GenericFda, Log.Level.Error, "ZipUnitOfChangeAnalyzer: Failed with exception {0}.", ex2);
				throw;
			}
		}
	}

	private void ProcessZipData(CobaltBinaryReader reader, bool isLast, out bool needMoreData)
	{
		checked
		{
			if (_pendingDataByteCount != 0)
			{
				_pendingDataByteCount -= (ulong)reader.SeekForward((long)_pendingDataByteCount);
				reader.Pin();
				if (_pendingDataByteCount != 0 && !isLast)
				{
					needMoreData = true;
					return;
				}
			}
			needMoreData = false;
			if (_pendingDataByteCount != 0)
			{
				_pendingUOCData.Location = Range.CreateFromFirstAndSize(_pendingUOCData.Location.First, _pendingUOCData.Location.Length - _pendingDataByteCount);
			}
			Range location = _pendingUOCHeader.Location;
			Range rangeData = _pendingUOCData.Location;
			if (location.Length + rangeData.Length > 4096)
			{
				_results.Enqueue(new FoundChunkResult
				{
					Location = location,
					Signature = _pendingUOCHeader.Signature,
					DiagnosticId = _pendingUOCHeader.Filename + " header"
				});
				_graphNodeCountRunningTotal += NodeEstimateForZipChunk(location.Length, _config);
				if (!rangeData.IsNil)
				{
					_results.Enqueue(new FoundChunkResult
					{
						Location = rangeData,
						Signature = _pendingUOCData.Signature,
						DiagnosticId = _pendingUOCData.Filename + " payload",
						CreateAnalyzer = () => (rangeData.Length <= _config.SimpleChunkSize) ? null : new FixedChunkAnalyzer(new UnitOfChangeAnalysis.Config())
					});
					_graphNodeCountRunningTotal += NodeEstimateForZipChunk(rangeData.Length, _config);
				}
			}
			else
			{
				byte[] signature = _pendingUOCData.Signature;
				byte[] signature2 = _pendingUOCHeader.Signature;
				if (signature.Length > signature2.Length)
				{
					signature = _pendingUOCHeader.Signature;
					signature2 = _pendingUOCData.Signature;
				}
				byte[] array = new byte[signature2.Length];
				Buffer.BlockCopy(signature2, 0, array, 0, signature2.Length);
				for (int num = 0; num < signature.Length; num++)
				{
					array[num] = (byte)(signature[num] ^ signature2[num]);
				}
				Range location2 = Range.CreateFromFirstAndSize(location.First, location.Length + rangeData.Length);
				_results.Enqueue(new FoundChunkResult
				{
					Location = location2,
					Signature = array,
					DiagnosticId = _pendingUOCHeader.Filename + " combined"
				});
				_graphNodeCountRunningTotal += NodeEstimateForZipChunk(location2.Length, _config);
			}
			_state = AnalysisState.ZipHeaderExpected;
			_pendingUOCHeader = null;
			_pendingUOCData = null;
			_pendingDataByteCount = 0uL;
		}
	}

	private void AdjustPositionForLastBlockAfterPrematureEof(CobaltBinaryReader reader, ulong streamLength)
	{
		long logicalPosition = reader.LogicalPosition;
		checked
		{
			Range rangeRestOfStream = Range.CreateFromFirstAndSize(reader.LogicalPosition + _chunkLocationStartAdjusting, streamLength);
			byte[] array = CalculateSignature(_sha, reader, streamLength, _config);
			if (Log.IsEnabled(ComponentId.GenericFda, Log.Level.VerboseEx))
			{
				Log.WriteTag(36975327u, ComponentId.GenericFda, Log.Level.VerboseEx, "Generic FDA Zip Analysis Final Binary Chunk: Range = {0}, Len = {1} Signature Len = {2}", rangeRestOfStream.ToString(), rangeRestOfStream.Length.ToString(CultureInfo.InvariantCulture), array.Length.ToString(CultureInfo.InvariantCulture));
			}
			_results.Enqueue(new FoundChunkResult
			{
				Location = rangeRestOfStream,
				Signature = array,
				DiagnosticId = "zipcentraldirectory",
				IsLastChunk = true,
				CreateAnalyzer = () => (rangeRestOfStream.Length <= _config.SimpleChunkSize) ? null : new FixedChunkAnalyzer(new UnitOfChangeAnalysis.Config())
			});
			_graphNodeCountRunningTotal += NodeEstimateForZipChunk(rangeRestOfStream.Length, _config);
			reader.SeekForward((long)rangeRestOfStream.Length - (reader.LogicalPosition - logicalPosition));
			reader.Pin();
		}
	}

	private static ulong NodeEstimateWithDumbChunker(ulong sizeInBytes, UnitOfChangeAnalysis.Config config)
	{
		checked
		{
			return (unchecked(checked(sizeInBytes - 1) / config.SimpleChunkSize) + 1) * 2;
		}
	}

	private static ulong NodeEstimateForZipChunk(ulong sizeInBytes, UnitOfChangeAnalysis.Config config)
	{
		if (sizeInBytes <= config.SimpleChunkSize)
		{
			return 2uL;
		}
		checked
		{
			return 1 + (unchecked(checked(sizeInBytes - 1) / config.SimpleChunkSize) + 1) * 2;
		}
	}

	private static byte[] CalculateSignature(SHA1 sha, byte[] bytes, ulong length, UnitOfChangeAnalysis.Config config)
	{
		if (length > config.MaxChunkSizeToCheckSum)
		{
			Log.WriteTag(36975328u, ComponentId.GenericFda, Log.Level.Warning, "Generic FDA Zip Analysis: chunk > MaxChunkSize. Skipping SHA1 using GUID for signature.");
			return new Guid(new byte[16]).ToByteArray();
		}
		return sha.ComputeHash(bytes);
	}

	private static byte[] CalculateSignature(SHA1 sha, CobaltBinaryReader reader, ulong length, UnitOfChangeAnalysis.Config config)
	{
		if (length > config.MaxChunkSizeToCheckSum)
		{
			Log.WriteTag(36975329u, ComponentId.GenericFda, Log.Level.Warning, "Generic FDA Zip Analysis: chunk > MaxChunkSize. Skipping SHA1 using GUID for signature.");
			return new Guid(new byte[16]).ToByteArray();
		}
		byte[] buffer = new byte[length];
		reader.ReadBytes(buffer);
		return sha.ComputeHash(buffer);
	}

	public override FindNextChunkResult FindNextChunk(CobaltRandomAccessBinaryReader reader, bool endOfReaderIsEndOfStream)
	{
		throw new NotImplementedException();
	}
}
